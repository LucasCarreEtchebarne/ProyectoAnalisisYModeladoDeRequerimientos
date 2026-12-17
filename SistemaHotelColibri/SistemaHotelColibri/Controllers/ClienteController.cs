using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Clientes;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.ViewModels.Clientes;
using SistemaHotelColibri.ViewModels.Comun;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.AccesoHospedaje)]
public class ClienteController : ControladorBase
{
    private const string TodosLosEstados = "Todos";

    private readonly IAgregarClienteBL _agregarBL;
    private readonly IObtenerClienteBL _obtenerBL;
    private readonly IObtenerClientePorIdBL _obtenerPorIdBL;
    private readonly IEditarClienteBL _editarBL;
    private readonly IEliminarClienteBL _eliminarBL;
    private readonly IBuscarClienteBL _buscarBL;
    private readonly IObtenerHistorialClienteBL _historialBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public ClienteController(
        IAgregarClienteBL agregarBL,
        IObtenerClienteBL obtenerBL,
        IObtenerClientePorIdBL obtenerPorIdBL,
        IEditarClienteBL editarBL,
        IEliminarClienteBL eliminarBL,
        IBuscarClienteBL buscarBL,
        IObtenerHistorialClienteBL historialBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _eliminarBL = eliminarBL;
        _buscarBL = buscarBL;
        _historialBL = historialBL;
    }

    public async Task<IActionResult> Index(string? estado, string? busqueda)
    {
        var estadoSeleccionado = estado ?? Estados.Cliente.Activo;
        var filtro = estadoSeleccionado == TodosLosEstados ? null : estadoSeleccionado;

        ViewBag.EstadoSeleccionado = estadoSeleccionado;
        ViewBag.TextoBusqueda = busqueda?.Trim();
        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Identificación, nombre, apellido, teléfono o correo",
            Filtros =
            [
                FiltroSeleccion.Crear("estado", "Estado",
                    Estados.Cliente.Todos.Append(TodosLosEstados),
                    estadoSeleccionado)
            ]
        };

        var clientes = string.IsNullOrWhiteSpace(busqueda)
            ? await _obtenerBL.ObtenerAsync(filtro)
            : await _buscarBL.BuscarAsync(busqueda, filtro);

        var activos = (await _obtenerBL.ObtenerAsync(Estados.Cliente.Activo)).Count;
        var inactivos = (await _obtenerBL.ObtenerAsync(Estados.Cliente.Inactivo)).Count;
        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Clientes activos", activos, "bi-person-check", "verde", Estados.Cliente.Activo, estadoSeleccionado, "registrados"),
            TarjetaEstado("Inactivos", inactivos, "bi-person-dash", "gris", Estados.Cliente.Inactivo, estadoSeleccionado, "clientes"),
            TarjetaEstado("Total", activos + inactivos, "bi-people", "cielo", TodosLosEstados, estadoSeleccionado, "clientes en el sistema")
        };

        return View(clientes);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var cliente = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (cliente == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(cliente);
    }

    public async Task<IActionResult> Historial(int id)
    {
        var historial = await _historialBL.ObtenerAsync(id);
        if (historial == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(historial);
    }

    public IActionResult Crear()
    {
        return View(new ClienteFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ClienteFormViewModel modelo)
    {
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
            Dato("Identificación", nuevo.Identificacion),
            Dato("Nombre", nuevo.Nombre),
            Dato("Primer apellido", nuevo.PrimerApellido),
            Dato("Segundo apellido", nuevo.SegundoApellido),
            Dato("Teléfono", nuevo.Telefono),
            Dato("Correo", nuevo.CorreoElectronico),
            Dato("Dirección", nuevo.Direccion),
            Dato("Estado", nuevo.EstadoCliente));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Clientes, AccionesBitacora.Crear,
            resultado.IdGenerado, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var cliente = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (cliente == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.EstadosCliente = Estados.Cliente.Todos;
        return View(ClienteFormViewModel.DesdeDto(cliente));
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, ClienteFormViewModel modelo)
    {
        modelo.IdCliente = id;

        if (!ModelState.IsValid)
        {
            ViewBag.EstadosCliente = Estados.Cliente.Todos;
            return View(modelo);
        }

        var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        var nuevo = modelo.ADto();
        var resultado = await _editarBL.EditarAsync(nuevo);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            ViewBag.EstadosCliente = Estados.Cliente.Todos;
            return View(modelo);
        }

        var detalle = anterior == null ? null : UnirCambios(
            Cambio("Identificación", anterior.Identificacion, nuevo.Identificacion),
            Cambio("Nombre", anterior.Nombre, nuevo.Nombre),
            Cambio("Primer apellido", anterior.PrimerApellido, nuevo.PrimerApellido),
            Cambio("Segundo apellido", anterior.SegundoApellido, nuevo.SegundoApellido),
            Cambio("Teléfono", anterior.Telefono, nuevo.Telefono),
            Cambio("Correo", anterior.CorreoElectronico, nuevo.CorreoElectronico),
            Cambio("Dirección", anterior.Direccion, nuevo.Direccion),
            Cambio("Estado", anterior.EstadoCliente, nuevo.EstadoCliente));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Clientes, AccionesBitacora.Editar,
            id, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await _eliminarBL.EliminarAsync(id);
        if (resultado.Exito)
        {
            await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Clientes, AccionesBitacora.Inactivar,
                id, resultado.Mensaje);
        }

        MostrarResultado(resultado);
        return RedirectToAction(nameof(Index));
    }
}