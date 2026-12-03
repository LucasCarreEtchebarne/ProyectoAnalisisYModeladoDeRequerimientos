using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Clientes;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Eventos;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.ViewModels.Comun;
using SistemaHotelColibri.ViewModels.Eventos;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.AccesoHospedaje)]
public class EventoController : ControladorBase
{
    private readonly IAgregarEventoBL _agregarBL;
    private readonly IObtenerEventoBL _obtenerBL;
    private readonly IObtenerEventoPorIdBL _obtenerPorIdBL;
    private readonly IEditarEventoBL _editarBL;
    private readonly IEliminarEventoBL _eliminarBL;
    private readonly IObtenerClienteBL _obtenerClientesBL;
    private readonly IObtenerEspacioEventoBL _obtenerEspaciosBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public EventoController(
        IAgregarEventoBL agregarBL,
        IObtenerEventoBL obtenerBL,
        IObtenerEventoPorIdBL obtenerPorIdBL,
        IEditarEventoBL editarBL,
        IEliminarEventoBL eliminarBL,
        IObtenerClienteBL obtenerClientesBL,
        IObtenerEspacioEventoBL obtenerEspaciosBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _eliminarBL = eliminarBL;
        _obtenerClientesBL = obtenerClientesBL;
        _obtenerEspaciosBL = obtenerEspaciosBL;
    }

    public async Task<IActionResult> Index(string? busqueda, string? estado, int pagina = 1)
    {
        var estadoSeleccionado = estado ?? FiltroListado.TodosLosEstados;

        var filtro = new FiltroListado
        {
            Busqueda = busqueda,
            Estado = estadoSeleccionado == FiltroListado.TodosLosEstados ? null : estadoSeleccionado,
            Pagina = pagina
        };

        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Evento, cliente, identificación o espacio",
            Filtros =
            [
                FiltroSeleccion.Crear("estado", "Estado",
                    Estados.Evento.Todos.Append(FiltroListado.TodosLosEstados),
                    estadoSeleccionado)
            ]
        };
        async Task<int> Contar(string estadoContar) =>
            (await _obtenerBL.ObtenerAsync(new FiltroListado { Estado = estadoContar, TamanoPagina = 1 })).TotalRegistros;

        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Programados", await Contar(Estados.Evento.Programado), "bi-calendar-event", "cielo", Estados.Evento.Programado, estadoSeleccionado, "próximos eventos"),
            TarjetaEstado("Realizados", await Contar(Estados.Evento.Realizado), "bi-check2-circle", "verde", Estados.Evento.Realizado, estadoSeleccionado, "eventos"),
            TarjetaEstado("Cancelados", await Contar(Estados.Evento.Cancelado), "bi-x-circle", "coral", Estados.Evento.Cancelado, estadoSeleccionado, "eventos")
        };

        return View(await _obtenerBL.ObtenerAsync(filtro));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var evento = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (evento == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(evento);
    }

    public async Task<IActionResult> Crear()
    {
        await CargarCatalogosAsync();
        return View(new EventoFormViewModel { FechaEvento = HoraCostaRica.Hoy });
    }

    [HttpPost]
    public async Task<IActionResult> Crear(EventoFormViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            var nuevo = modelo.ADto();
            var resultado = await _agregarBL.AgregarAsync(nuevo);
            if (resultado.Exito)
            {
                var detalle = UnirCambios(
                    Dato("Nombre", nuevo.NombreEvento),
                    Dato("Fecha", nuevo.FechaEvento),
                    Dato("Hora de inicio", nuevo.HoraInicio),
                    Dato("Hora de fin", nuevo.HoraFin),
                    Dato("Participantes", nuevo.Participantes),
                    Dato("Monto acordado", nuevo.MontoAcordado),
                    Dato("Descripción", nuevo.Descripcion));
                await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Eventos, AccionesBitacora.Crear,
                    resultado.IdGenerado, resultado.Mensaje, detalle);
                MensajeExito(resultado.Mensaje);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje);
        }

        await CargarCatalogosAsync();
        return View(modelo);
    }

    public async Task<IActionResult> Editar(int id)
    {
        var evento = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (evento == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        await CargarCatalogosAsync();
        return View(EventoFormViewModel.DesdeDto(evento));
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, EventoFormViewModel modelo)
    {
        modelo.IdEvento = id;

        if (ModelState.IsValid)
        {
            var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
            var nuevo = modelo.ADto();
            var resultado = await _editarBL.EditarAsync(nuevo);
            if (resultado.Exito)
            {
                var detalle = anterior == null ? null : UnirCambios(
                    Cambio("Nombre", anterior.NombreEvento, nuevo.NombreEvento),
                    Cambio("Fecha", anterior.FechaEvento, nuevo.FechaEvento),
                    Cambio("Hora de inicio", anterior.HoraInicio, nuevo.HoraInicio),
                    Cambio("Hora de fin", anterior.HoraFin, nuevo.HoraFin),
                    Cambio("Participantes", anterior.Participantes, nuevo.Participantes),
                    Cambio("Monto acordado", anterior.MontoAcordado, nuevo.MontoAcordado),
                    Cambio("Estado", anterior.EstadoEvento, nuevo.EstadoEvento),
                    Cambio("Descripción", anterior.Descripcion, nuevo.Descripcion));
                await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Eventos, AccionesBitacora.Editar,
                    id, resultado.Mensaje, detalle);
                MensajeExito(resultado.Mensaje);
                return RedirectToAction(nameof(Detalle), new { id });
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje);
        }

        await CargarCatalogosAsync();
        return View(modelo);
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        await MostrarResultadoAsync(await _eliminarBL.EliminarAsync(id), _bitacoraBL,
            ModulosBitacora.Eventos, AccionesBitacora.Cancelar, id);
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCatalogosAsync()
    {
        ViewBag.Clientes = await _obtenerClientesBL.ObtenerAsync(null);
        ViewBag.Espacios = await _obtenerEspaciosBL.ObtenerAsync(null);
        ViewBag.EstadosEvento = Estados.Evento.Todos;
    }
}
