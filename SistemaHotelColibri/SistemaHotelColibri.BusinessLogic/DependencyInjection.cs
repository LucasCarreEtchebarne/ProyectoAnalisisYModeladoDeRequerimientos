using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.BusinessLogic.ConsultasIa;
using Microsoft.Extensions.DependencyInjection;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Clientes;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Eventos;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Habitaciones;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Inventarios;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Mesas;
using SistemaHotelColibri.BusinessLogic.Mesas;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.TareasHousekeeping;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Usuarios;
using SistemaHotelColibri.BusinessLogic.Clientes;
using SistemaHotelColibri.BusinessLogic.Eventos;
using SistemaHotelColibri.BusinessLogic.Habitaciones;
using SistemaHotelColibri.BusinessLogic.Inventarios;
using SistemaHotelColibri.BusinessLogic.Menus;
using SistemaHotelColibri.BusinessLogic.Reservas;
using SistemaHotelColibri.BusinessLogic.TareasHousekeeping;
using SistemaHotelColibri.BusinessLogic.Usuarios;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Pedidos;
using SistemaHotelColibri.BusinessLogic.Pedidos;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Facturas;
using SistemaHotelColibri.BusinessLogic.Facturas;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.BusinessLogic.Reportes;

namespace SistemaHotelColibri.BusinessLogic;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<IAgregarMenuBL, AgregarMenuBL>();
        services.AddScoped<IObtenerMenuBL, ObtenerMenuBL>();
        services.AddScoped<IObtenerMenuPorIdBL, ObtenerMenuPorIdBL>();
        services.AddScoped<IEditarMenuBL, EditarMenuBL>();
        services.AddScoped<IEliminarMenuBL, EliminarMenuBL>();
        services.AddScoped<IObtenerRecetaBL, ObtenerRecetaBL>();
                services.AddScoped<IObtenerOpcionesRecetaBL, ObtenerOpcionesRecetaBL>();
                services.AddScoped<IGuardarRecetaBL, GuardarRecetaBL>();
        services.AddScoped<IAgregarInventarioBL, AgregarInventarioBL>();
        services.AddScoped<IObtenerInventarioBL, ObtenerInventarioBL>();
        services.AddScoped<IObtenerInventarioPorIdBL, ObtenerInventarioPorIdBL>();
        services.AddScoped<IEditarInventarioBL, EditarInventarioBL>();
        services.AddScoped<IEliminarInventarioBL, EliminarInventarioBL>();
        services.AddScoped<IObtenerAlertasInventarioBL, ObtenerAlertasInventarioBL>();
        services.AddScoped<IObtenerMovimientosInventarioBL, ObtenerMovimientosInventarioBL>();
        services.AddScoped<IObtenerCategoriaInventarioBL, ObtenerCategoriaInventarioBL>();

        services.AddScoped<IAgregarMesaBL, AgregarMesaBL>();
        services.AddScoped<IObtenerMesaBL, ObtenerMesaBL>();
        services.AddScoped<IObtenerMesaPorIdBL, ObtenerMesaPorIdBL>();
        services.AddScoped<IEditarMesaBL, EditarMesaBL>();
        services.AddScoped<IEliminarMesaBL, EliminarMesaBL>();

        services.AddScoped<IAgregarPedidoBL, AgregarPedidoBL>();
        services.AddScoped<IObtenerPedidoBL, ObtenerPedidoBL>();
        services.AddScoped<IObtenerPedidoPorIdBL, ObtenerPedidoPorIdBL>();
        services.AddScoped<IValidadorPedidoBL, ValidadorPedidoBL>();
        services.AddScoped<IEditarPedidoBL, EditarPedidoBL>();
        services.AddScoped<ICuentaPedidoBL, CuentaPedidoBL>();
        services.AddScoped<IClienteReservaBL, ClienteReservaBL>();
        services.AddScoped<IObtenerOcupacionHabitacionBL, ObtenerOcupacionHabitacionBL>();

        // Reportes (REP-001 a REP-005)
        services.AddScoped<IObtenerReporteOcupacionBL, ObtenerReporteOcupacionBL>();
        services.AddScoped<IObtenerReporteVentasBL, ObtenerReporteVentasBL>();
        services.AddScoped<IObtenerReporteIngresosBL, ObtenerReporteIngresosBL>();
        services.AddScoped<IObtenerReporteInventarioBL, ObtenerReporteInventarioBL>();
        services.AddScoped<IObtenerReporteReservasBL, ObtenerReporteReservasBL>();

        services.AddScoped<IAgregarHabitacionBL, AgregarHabitacionBL>();
        services.AddScoped<IObtenerHabitacionBL, ObtenerHabitacionBL>();
        services.AddScoped<IObtenerHabitacionPorIdBL, ObtenerHabitacionPorIdBL>();
        services.AddScoped<IEditarHabitacionBL, EditarHabitacionBL>();
        services.AddScoped<IEliminarHabitacionBL, EliminarHabitacionBL>();

        services.AddScoped<IAgregarClienteBL, AgregarClienteBL>();
        services.AddScoped<IObtenerClienteBL, ObtenerClienteBL>();
        services.AddScoped<IObtenerClientePorIdBL, ObtenerClientePorIdBL>();
        services.AddScoped<IEditarClienteBL, EditarClienteBL>();
        services.AddScoped<IEliminarClienteBL, EliminarClienteBL>();
        services.AddScoped<IBuscarClienteBL, BuscarClienteBL>();
        services.AddScoped<IObtenerHistorialClienteBL, ObtenerHistorialClienteBL>();

        services.AddScoped<IAgregarReservaBL, AgregarReservaBL>();
        services.AddScoped<IObtenerReservaBL, ObtenerReservaBL>();
        services.AddScoped<IObtenerReservaPorIdBL, ObtenerReservaPorIdBL>();
        services.AddScoped<IEditarReservaBL, EditarReservaBL>();
        services.AddScoped<IEliminarReservaBL, EliminarReservaBL>();
        services.AddScoped<ICheckInReservaBL, CheckInReservaBL>();
        services.AddScoped<ICheckOutReservaBL, CheckOutReservaBL>();
        services.AddScoped<ICheckOutAutomaticoReservaBL, CheckOutAutomaticoReservaBL>();
        services.AddScoped<IObtenerOpcionesReservaBL, ObtenerOpcionesReservaBL>();

        services.AddScoped<IAgregarEventoBL, AgregarEventoBL>();
        services.AddScoped<IObtenerEventoBL, ObtenerEventoBL>();
        services.AddScoped<IObtenerEventoPorIdBL, ObtenerEventoPorIdBL>();
        services.AddScoped<IEditarEventoBL, EditarEventoBL>();
        services.AddScoped<IEliminarEventoBL, EliminarEventoBL>();
        services.AddScoped<IObtenerEspacioEventoBL, ObtenerEspacioEventoBL>();

        services.AddScoped<IIniciarSesionBL, IniciarSesionBL>();
        services.AddScoped<ICerrarSesionBL, CerrarSesionBL>();
        services.AddScoped<IAgregarUsuarioBL, AgregarUsuarioBL>();
        services.AddScoped<IObtenerUsuarioBL, ObtenerUsuarioBL>();
        services.AddScoped<IObtenerUsuarioPorIdBL, ObtenerUsuarioPorIdBL>();
        services.AddScoped<IEditarUsuarioBL, EditarUsuarioBL>();
        services.AddScoped<IEliminarUsuarioBL, EliminarUsuarioBL>();
        services.AddScoped<IActivarUsuarioBL, ActivarUsuarioBL>();
        services.AddScoped<IBloquearUsuarioBL, BloquearUsuarioBL>();
        services.AddScoped<IRestablecerContrasenaUsuarioBL, RestablecerContrasenaUsuarioBL>();
        services.AddScoped<ICambiarContrasenaBL, CambiarContrasenaBL>();
        services.AddScoped<IRecuperarContrasenaBL, RecuperarContrasenaBL>();
        services.AddScoped<IObtenerRolBL, ObtenerRolBL>();

        services.AddScoped<IValidadorTareaBL, ValidadorTareaBL>();
        services.AddScoped<IAgregarTareaBL, AgregarTareaBL>();
        services.AddScoped<IObtenerTareaBL, ObtenerTareaBL>();
        services.AddScoped<IObtenerTareaPorIdBL, ObtenerTareaPorIdBL>();
        services.AddScoped<IEditarTareaBL, EditarTareaBL>();
        services.AddScoped<ICambiarEstadoTareaBL, CambiarEstadoTareaBL>();
        services.AddScoped<ICancelarTareaBL, CancelarTareaBL>();
        services.AddScoped<IObtenerPersonalHousekeepingBL, ObtenerPersonalHousekeepingBL>();
        services.AddScoped<IObtenerHabitacionesTareaBL, ObtenerHabitacionesTareaBL>();

        services.AddScoped<IObtenerFacturaBL, ObtenerFacturaBL>();
        services.AddScoped<IObtenerFacturaPorIdBL, ObtenerFacturaPorIdBL>();
        services.AddScoped<IObtenerReservaFacturableBL, ObtenerReservaFacturableBL>();
        services.AddScoped<IObtenerPedidoFacturableBL, ObtenerPedidoFacturableBL>();
        services.AddScoped<IRegistrarFacturaHospedajeBL, RegistrarFacturaHospedajeBL>();
        services.AddScoped<IRegistrarFacturaEventoBL, RegistrarFacturaEventoBL>();
        services.AddScoped<IObtenerEventoFacturableBL, ObtenerEventoFacturableBL>();
        services.AddScoped<IRegistrarFacturaRestauranteBL, RegistrarFacturaRestauranteBL>();
        services.AddScoped<IRegistrarFacturaConsolidadaBL, RegistrarFacturaConsolidadaBL>();
        services.AddScoped<IAnularFacturaBL, AnularFacturaBL>();
        services.AddScoped<IRegistrarPagoBL, RegistrarPagoBL>();

        services.AddScoped<IRegistrarBitacoraBL, RegistrarBitacoraBL>();
        services.AddScoped<IObtenerBitacoraBL, ObtenerBitacoraBL>();
        services.AddScoped<IObtenerBitacoraPorIdBL, ObtenerBitacoraPorIdBL>();

        services.AddScoped<IAnalizarOcupacionIaBL, AnalizarOcupacionIaBL>();
        services.AddScoped<IAnalizarVentasIaBL, AnalizarVentasIaBL>();
        services.AddScoped<IObtenerRecomendacionesCompraBL, ObtenerRecomendacionesCompraBL>();
        services.AddScoped<IAnalizarComprasIaBL, AnalizarComprasIaBL>();
        services.AddScoped<IAnalizarFinancieroIaBL, AnalizarFinancieroIaBL>();
        services.AddScoped<IAnalizarPromocionesIaBL, AnalizarPromocionesIaBL>();
        services.AddScoped<IResponderConsultaIaBL, ResponderConsultaIaBL>();
        services.AddScoped<IObtenerConsultaIaBL, ObtenerConsultaIaBL>();

        return services;
    }
}