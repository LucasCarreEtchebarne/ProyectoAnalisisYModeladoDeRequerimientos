using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.TareasHousekeeping;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.ViewModels.Comun;
using SistemaHotelColibri.ViewModels.TareasHousekeeping;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.AccesoHousekeeping)]
public class HousekeepingController : ControladorBase
{
    private const string TodosLosEstados = "Todos";

    private readonly IAgregarTareaBL _agregarBL;
    private readonly IObtenerTareaBL _obtenerBL;
    private readonly IObtenerTareaPorIdBL _obtenerPorIdBL;
    private readonly IEditarTareaBL _editarBL;
    private readonly ICambiarEstadoTareaBL _cambiarEstadoBL;
    private readonly ICancelarTareaBL _cancelarBL;
    private readonly IObtenerPersonalHousekeepingBL _obtenerPersonalBL;
    private readonly IObtenerHabitacionesTareaBL _obtenerHabitacionesBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public HousekeepingController(
        IAgregarTareaBL agregarBL,
        IObtenerTareaBL obtenerBL,
        IObtenerTareaPorIdBL obtenerPorIdBL,
        IEditarTareaBL editarBL,
        ICambiarEstadoTareaBL cambiarEstadoBL,
        ICancelarTareaBL cancelarBL,
        IObtenerPersonalHousekeepingBL obtenerPersonalBL,
        IObtenerHabitacionesTareaBL obtenerHabitacionesBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _cambiarEstadoBL = cambiarEstadoBL;
        _cancelarBL = cancelarBL;
        _obtenerPersonalBL = obtenerPersonalBL;
        _obtenerHabitacionesBL = obtenerHabitacionesBL;
    }

    // HSK-003: consulta de tareas
    public async Task<IActionResult> Index(string? estado)
    {
        var estadoSeleccionado = estado ?? TodosLosEstados;
        var filtro = estadoSeleccionado == TodosLosEstados ? null : estadoSeleccionado;

        ViewBag.EstadoSeleccionado = estadoSeleccionado;
        ViewBag.OpcionesEstado = Estados.Tarea.Todos.Append(TodosLosEstados).ToArray();

        var todas = await _obtenerBL.ObtenerAsync(null);
        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Pendientes", todas.Count(t => t.EstadoTarea == Estados.Tarea.Pendiente), "bi-hourglass-split", "ambar", Estados.Tarea.Pendiente, estadoSeleccionado, "por iniciar"),
            TarjetaEstado("En proceso", todas.Count(t => t.EstadoTarea == Estados.Tarea.EnProceso), "bi-arrow-repeat", "cielo", Estados.Tarea.EnProceso, estadoSeleccionado, "en este momento"),
            TarjetaResumenViewModel.Crear("Vencidas", todas.Count(t => t.EstaVencida), "bi-alarm", "coral", null, false, "pasaron la fecha límite"),
            TarjetaEstado("Completadas", todas.Count(t => t.EstadoTarea == Estados.Tarea.Completada), "bi-check2-circle", "verde", Estados.Tarea.Completada, estadoSeleccionado, "tareas")
        };

        var tareas = filtro == null ? todas : todas.Where(t => t.EstadoTarea == filtro).ToList();
        return View(tareas);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var tarea = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (tarea == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(tarea);
    }

    // HSK-001 y HSK-002: registro
    public async Task<IActionResult> Crear()
    {
        await CargarListasAsync();
        return View(new TareaFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(TareaFormViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarListasAsync();
            return View(modelo);
        }

        var resultado = await _agregarBL.AgregarAsync(modelo.ADto());
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarListasAsync();
            return View(modelo);
        }

        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Housekeeping, AccionesBitacora.Crear,
            resultado.IdGenerado, resultado.Mensaje);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Index));
    }

    // HSK-004: modificación
    public async Task<IActionResult> Editar(int id)
    {
        var tarea = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (tarea == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        if (!tarea.EstaActiva)
        {
            MensajeError(Mensajes.TareaNoModificable);
            return RedirectToAction(nameof(Detalle), new { id });
        }

        await CargarListasAsync();
        return View(TareaFormViewModel.DesdeDto(tarea));
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, TareaFormViewModel modelo)
    {
        modelo.IdTarea = id;

        if (!ModelState.IsValid)
        {
            await CargarListasAsync();
            return View(modelo);
        }

        var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        var nuevo = modelo.ADto();
        var resultado = await _editarBL.EditarAsync(nuevo);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarListasAsync();
            return View(modelo);
        }

        var detalle = anterior == null ? null : UnirCambios(
            Cambio("Tipo de tarea", anterior.TipoTarea, nuevo.TipoTarea),
            Cambio("Habitación", anterior.IdHabitacion, nuevo.IdHabitacion),
            Cambio("Responsable", anterior.IdUsuario, nuevo.IdUsuario),
            Cambio("Fecha límite", anterior.FechaLimite, nuevo.FechaLimite),
            Cambio("Observaciones", anterior.Observaciones, nuevo.Observaciones));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Housekeeping, AccionesBitacora.Editar,
            id, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    // HSK-005: cambio de estado
    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado, string? volverA)
    {
        await MostrarResultadoAsync(await _cambiarEstadoBL.CambiarEstadoAsync(id, nuevoEstado), _bitacoraBL,
            ModulosBitacora.Housekeeping, AccionesBitacora.CambiarEstado, id);

        return volverA == nameof(Detalle)
            ? RedirectToAction(nameof(Detalle), new { id })
            : RedirectToAction(nameof(Index));
    }

    // HSK-006: cancelación
    public async Task<IActionResult> Cancelar(int id)
    {
        var tarea = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (tarea == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        if (!tarea.EstaActiva)
        {
            MensajeError(Mensajes.TareaNoCancelable);
            return RedirectToAction(nameof(Detalle), new { id });
        }

        return View(tarea);
    }

    [HttpPost]
    public async Task<IActionResult> Cancelar(int id, string? motivo)
    {
        var resultado = await _cancelarBL.CancelarAsync(id, motivo);
        await MostrarResultadoAsync(resultado, _bitacoraBL,
            ModulosBitacora.Housekeeping, AccionesBitacora.Cancelar, id);

        return resultado.Exito
            ? RedirectToAction(nameof(Detalle), new { id })
            : RedirectToAction(nameof(Cancelar), new { id });
    }

    private async Task CargarListasAsync()
    {
        var habitaciones = await _obtenerHabitacionesBL.ObtenerAsync();
        var personal = await _obtenerPersonalBL.ObtenerAsync();

        ViewBag.Habitaciones = habitaciones.ToList();
        ViewBag.Personal = new SelectList(personal, "IdUsuario", "NombreCompleto");
        ViewBag.TiposTarea = Catalogos.TiposTareaHousekeeping;
    }
}