using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Reservas;
using SistemaHotelColibri.ViewModels.Comun;
using SistemaHotelColibri.ViewModels.Reservas;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.AccesoHospedaje)]
public class ReservaController : ControladorBase
{
    private readonly IAgregarReservaBL _agregarBL;
    private readonly IObtenerReservaBL _obtenerBL;
    private readonly IObtenerReservaPorIdBL _obtenerPorIdBL;
    private readonly IEditarReservaBL _editarBL;
    private readonly IEliminarReservaBL _eliminarBL;
    private readonly ICheckInReservaBL _checkInBL;
    private readonly ICheckOutReservaBL _checkOutBL;
    private readonly ICheckOutAutomaticoReservaBL _checkOutAutomaticoBL;
    private readonly IObtenerOpcionesReservaBL _opcionesBL;
    private readonly IClienteReservaBL _clienteReservaBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public ReservaController(
        IAgregarReservaBL agregarBL,
        IObtenerReservaBL obtenerBL,
        IObtenerReservaPorIdBL obtenerPorIdBL,
        IEditarReservaBL editarBL,
        IEliminarReservaBL eliminarBL,
        ICheckInReservaBL checkInBL,
        ICheckOutReservaBL checkOutBL,
        ICheckOutAutomaticoReservaBL checkOutAutomaticoBL,
        IObtenerOpcionesReservaBL opcionesBL,
        IClienteReservaBL clienteReservaBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _clienteReservaBL = clienteReservaBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _eliminarBL = eliminarBL;
        _checkInBL = checkInBL;
        _checkOutBL = checkOutBL;
        _checkOutAutomaticoBL = checkOutAutomaticoBL;
        _opcionesBL = opcionesBL;
    }

    public async Task<IActionResult> Index(string? busqueda, string? estado, string? mes, string? dia)
    {
        await _checkOutAutomaticoBL.EjecutarAsync();

        var estadoSeleccionado = estado ?? FiltroListado.TodosLosEstados;
        var primerDiaMes = DateOnly.TryParseExact(mes + "-01", "yyyy-MM-dd", out var mesElegido)
            ? mesElegido
            : new DateOnly(HoraCostaRica.Hoy.Year, HoraCostaRica.Hoy.Month, 1);
        DateOnly? diaSeleccionado = DateOnly.TryParseExact(dia, "yyyy-MM-dd", out var diaElegido) ? diaElegido : null;

        var filtro = new FiltroListado
        {
            Busqueda = busqueda,
            Estado = estadoSeleccionado == FiltroListado.TodosLosEstados ? null : estadoSeleccionado,
            FechaDesde = primerDiaMes,
            FechaHasta = primerDiaMes.AddMonths(1).AddDays(-1),
            TamanoPagina = FiltroListado.TamanoPaginaMaximo
        };

        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Cliente, identificación, habitación o código",
            Filtros =
            [
                FiltroSeleccion.Crear("estado", "Estado",
                    Estados.Reserva.Todos.Append(FiltroListado.TodosLosEstados),
                    estadoSeleccionado)
            ]
        };
        async Task<int> Contar(string estadoContar) =>
            (await _obtenerBL.ObtenerAsync(new FiltroListado { Estado = estadoContar, TamanoPagina = 1 })).TotalRegistros;

        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Pendientes", await Contar(Estados.Reserva.Pendiente), "bi-hourglass-split", "ambar", Estados.Reserva.Pendiente, estadoSeleccionado, "por confirmar"),
            TarjetaEstado("Confirmadas", await Contar(Estados.Reserva.Confirmada), "bi-calendar-check", "cielo", Estados.Reserva.Confirmada, estadoSeleccionado, "listas para llegar"),
            TarjetaEstado("En check-in", await Contar(Estados.Reserva.CheckIn), "bi-box-arrow-in-right", "verde", Estados.Reserva.CheckIn, estadoSeleccionado, "huéspedes en el hotel"),
            TarjetaEstado("Canceladas", await Contar(Estados.Reserva.Cancelada), "bi-x-circle", "coral", Estados.Reserva.Cancelada, estadoSeleccionado, "reservas")
        };

        var reservas = new List<ReservaDto>();
        ResultadoPaginado<ReservaDto> pagina;
        do
        {
            pagina = await _obtenerBL.ObtenerAsync(filtro);
            reservas.AddRange(pagina.Elementos);
            filtro.Pagina++;
        }
        while (pagina.TienePaginaSiguiente);

        return View(new CalendarioReservasViewModel
        {
            Mes = primerDiaMes,
            DiaSeleccionado = diaSeleccionado,
            Reservas = reservas
        });
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var reserva = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (reserva == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(reserva);
    }

    public async Task<IActionResult> Crear()
    {
        await CargarListasAsync(0, 0, true);
        return View(new ReservaFormViewModel
        {
            FechaEntrada = HoraCostaRica.Hoy,
            FechaSalida = HoraCostaRica.Hoy.AddDays(1)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ReservaFormViewModel modelo)
    {
        var opciones = await _opcionesBL.ObtenerAsync(0, 0);
        var habitacion = opciones.Habitaciones.FirstOrDefault(h => h.IdHabitacion == modelo.IdHabitacion);
        if (habitacion != null)
        {
            modelo.PrecioNoche = habitacion.Precio;
            ModelState.Remove(nameof(modelo.PrecioNoche));
        }
        modelo.EstadoReserva = Estados.Reserva.Pendiente;
        ModelState.Remove(nameof(modelo.EstadoReserva));

        if (ModelState.IsValid)
        {
            var clienteListo = true;

            // Cliente escrito en la reserva: se deja listo para poder reservar.
            if (modelo.ClienteNuevo)
            {
                var cliente = await _clienteReservaBL.PrepararAsync(modelo.ClienteADto());
                if (cliente.Exito)
                {
                    modelo.IdCliente = cliente.IdGenerado;
                }
                else
                {
                    clienteListo = false;
                    ModelState.AddModelError(string.Empty, cliente.Mensaje);
                }
            }

            if (clienteListo)
            {
                var nueva = modelo.ADto();
                                var resultado = await _agregarBL.AgregarAsync(nueva);

                // Si dijeron que no se guarde, el cliente se oculta de Clientes (salga bien o no la reserva).
                if (modelo.ClienteNuevo)
                {
                    await _clienteReservaBL.FinalizarAsync(modelo.IdCliente ?? 0, modelo.GuardarCliente);
                }

                if (resultado.Exito)
                {
                    var mensajeCliente = !modelo.ClienteNuevo ? string.Empty
                        : modelo.GuardarCliente ? " El cliente quedó guardado en Clientes."
                        : " El cliente no se guardó en Clientes.";
                    var detalle = UnirCambios(
                        Dato("Entrada", nueva.FechaEntrada),
                        Dato("Salida", nueva.FechaSalida),
                        Dato("Huéspedes", nueva.CantidadHuespedes),
                        Dato("Precio por noche", nueva.PrecioNoche),
                        Dato("Placa", nueva.PlacaVehiculo),
                        Dato("Observaciones", nueva.Observaciones));
                    await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Reservas, AccionesBitacora.Crear,
                        resultado.IdGenerado, resultado.Mensaje, detalle);
                    MensajeExito(resultado.Mensaje + mensajeCliente);
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultado.Mensaje);
            }
        }

        await CargarListasAsync(modelo.IdCliente ?? 0, modelo.IdHabitacion ?? 0, true);
        return View(modelo);
    }

    public async Task<IActionResult> Editar(int id)
    {
        var reserva = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (reserva == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        await CargarListasAsync(reserva.IdCliente, reserva.IdHabitacion, false, reserva.EstadoReserva);
        return View(ReservaFormViewModel.DesdeDto(reserva));
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, ReservaFormViewModel modelo)
    {
        modelo.IdReserva = id;

        if (ModelState.IsValid)
        {
            var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
            var nuevo = modelo.ADto();
            var resultado = await _editarBL.EditarAsync(nuevo);
            if (resultado.Exito)
            {
                var detalle = anterior == null ? null : UnirCambios(
                    Cambio("Cliente", anterior.NombreCliente, modelo.IdCliente == anterior.IdCliente ? anterior.NombreCliente : $"cliente {nuevo.IdCliente}"),
                    Cambio("Habitación", anterior.IdHabitacion, nuevo.IdHabitacion),
                    Cambio("Entrada", anterior.FechaEntrada, nuevo.FechaEntrada),
                    Cambio("Salida", anterior.FechaSalida, nuevo.FechaSalida),
                    Cambio("Huéspedes", anterior.CantidadHuespedes, nuevo.CantidadHuespedes),
                    Cambio("Estado", anterior.EstadoReserva, nuevo.EstadoReserva),
                    Cambio("Placa", anterior.PlacaVehiculo, nuevo.PlacaVehiculo),
                    Cambio("Observaciones", anterior.Observaciones, nuevo.Observaciones));
                await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Reservas, AccionesBitacora.Editar,
                    id, resultado.Mensaje, detalle);
                MensajeExito(resultado.Mensaje);
                return RedirectToAction(nameof(Detalle), new { id });
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje);
        }

        await CargarListasAsync(modelo.IdCliente ?? 0, modelo.IdHabitacion ?? 0, false, modelo.EstadoReserva);
        return View(modelo);
    }

    [HttpPost]
    public async Task<IActionResult> CheckIn(int id)
    {
        await MostrarResultadoAsync(await _checkInBL.CheckInAsync(id), _bitacoraBL,
            ModulosBitacora.Reservas, AccionesBitacora.CheckIn, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> CheckOut(int id)
    {
        await MostrarResultadoAsync(await _checkOutBL.CheckOutAsync(id), _bitacoraBL,
            ModulosBitacora.Reservas, AccionesBitacora.CheckOut, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        await MostrarResultadoAsync(await _eliminarBL.EliminarAsync(id), _bitacoraBL,
            ModulosBitacora.Reservas, AccionesBitacora.Cancelar, id);
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListasAsync(int idCliente, int idHabitacion, bool esNueva = false, string? estadoActual = null)
    {
        ViewBag.Opciones = await _opcionesBL.ObtenerAsync(idCliente, idHabitacion);
        ViewBag.EstadosReserva = esNueva
            ? new[] { Estados.Reserva.Pendiente, Estados.Reserva.Confirmada }
            : estadoActual is Estados.Reserva.CheckIn or Estados.Reserva.CheckOut
                ? new[] { estadoActual }
                : new[] { Estados.Reserva.Pendiente, Estados.Reserva.Confirmada, Estados.Reserva.Cancelada };
    }
}
