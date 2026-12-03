using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Mesas;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.ViewModels.Comun;
using SistemaHotelColibri.ViewModels.Mesas;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.AccesoMesas)]
public class MesaController : ControladorBase
{
    private readonly IAgregarMesaBL _agregarBL;
    private readonly IObtenerMesaBL _obtenerBL;
    private readonly IObtenerMesaPorIdBL _obtenerPorIdBL;
    private readonly IEditarMesaBL _editarBL;
    private readonly IEliminarMesaBL _eliminarBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public MesaController(
        IAgregarMesaBL agregarBL,
        IObtenerMesaBL obtenerBL,
        IObtenerMesaPorIdBL obtenerPorIdBL,
        IEditarMesaBL editarBL,
        IEliminarMesaBL eliminarBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _eliminarBL = eliminarBL;
    }

    public async Task<IActionResult> Index(string? busqueda, string? estado, int pagina = 1)
    {
        var estadoSeleccionado = estado ?? Estados.Mesa.Activas;

        var filtro = new FiltroListado
        {
            Busqueda = busqueda,
            Estado = estadoSeleccionado == FiltroListado.TodosLosEstados ? null : estadoSeleccionado,
            Pagina = pagina
        };

        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Número, estado o descripción",
            Filtros =
            [
                FiltroSeleccion.Crear("estado", "Estado",
                    Estados.Mesa.Todos.Prepend(Estados.Mesa.Activas).Append(FiltroListado.TodosLosEstados),
                    estadoSeleccionado)
            ]
        };
        async Task<int> Contar(string estadoContar) =>
            (await _obtenerBL.ObtenerAsync(new FiltroListado { Estado = estadoContar, TamanoPagina = 1 })).TotalRegistros;

        var detalle = $"de {await Contar(Estados.Mesa.Activas)} mesas";
        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Disponibles", await Contar(Estados.Mesa.Disponible), "bi-check2-circle", "verde", Estados.Mesa.Disponible, estadoSeleccionado, detalle),
            TarjetaEstado("Ocupadas", await Contar(Estados.Mesa.Ocupada), "bi-people-fill", "coral", Estados.Mesa.Ocupada, estadoSeleccionado, detalle),
            TarjetaEstado("Reservadas", await Contar(Estados.Mesa.Reservada), "bi-bookmark-fill", "cielo", Estados.Mesa.Reservada, estadoSeleccionado, detalle)
        };

        return View(await _obtenerBL.ObtenerAsync(filtro));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var mesa = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (mesa == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(mesa);
    }

    public IActionResult Crear()
    {
        ViewBag.EstadosMesa = Estados.Mesa.Editables;
        return View(new MesaFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(MesaFormViewModel modelo)
    {
        ViewBag.EstadosMesa = Estados.Mesa.Editables;
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var nuevo = modelo.ADto();
        var resultado = await _agregarBL.AgregarAsync(nuevo);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(modelo);
        }

        var detalle = UnirCambios(
            Dato("Número", nuevo.NumeroMesa),
            Dato("Capacidad", nuevo.Capacidad),
            Dato("Estado", nuevo.EstadoMesa),
            Dato("Descripción", nuevo.Descripcion));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Mesas, AccionesBitacora.Crear,
            resultado.IdGenerado, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var mesa = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (mesa == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.EstadosMesa = Estados.Mesa.Todos;
        return View(MesaFormViewModel.DesdeDto(mesa));
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, MesaFormViewModel modelo)
    {
        modelo.IdMesa = id;
        ViewBag.EstadosMesa = Estados.Mesa.Todos;

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        var nuevo = modelo.ADto();
        var resultado = await _editarBL.EditarAsync(nuevo);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(modelo);
        }

        var detalle = anterior == null ? null : UnirCambios(
            Cambio("Número", anterior.NumeroMesa, nuevo.NumeroMesa),
            Cambio("Capacidad", anterior.Capacidad, nuevo.Capacidad),
            Cambio("Estado", anterior.EstadoMesa, nuevo.EstadoMesa),
            Cambio("Descripción", anterior.Descripcion, nuevo.Descripcion));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Mesas, AccionesBitacora.Editar,
            id, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        await MostrarResultadoAsync(await _eliminarBL.EliminarAsync(id), _bitacoraBL,
            ModulosBitacora.Mesas, AccionesBitacora.Inactivar, id);
        return RedirectToAction(nameof(Index));
    }
}
