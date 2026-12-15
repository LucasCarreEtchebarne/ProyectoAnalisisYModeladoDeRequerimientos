using SistemaHotelColibri.Abstract.Interfaces.DataAccess.TareasHousekeeping;
using SistemaHotelColibri.DataAccess.TareasHousekeeping;
using Anthropic;
using Microsoft.AspNetCore.Identity;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.DataAccess.ConsultasIa;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Clientes;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Correo;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Eventos;
using SistemaHotelColibri.DataAccess.Eventos;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Habitaciones;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Inventarios;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Mesas;
using SistemaHotelColibri.DataAccess.Mesas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Usuarios;
using SistemaHotelColibri.DataAccess.Reservas;
using SistemaHotelColibri.DataAccess.Clientes;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Correo;
using SistemaHotelColibri.DataAccess.Habitaciones;
using SistemaHotelColibri.DataAccess.Identidad;
using SistemaHotelColibri.DataAccess.Inventarios;
using SistemaHotelColibri.DataAccess.Menus;
using SistemaHotelColibri.DataAccess.Usuarios;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Pedidos;
using SistemaHotelColibri.DataAccess.Pedidos;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Facturas;
using SistemaHotelColibri.DataAccess.Facturas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reportes;
using SistemaHotelColibri.DataAccess.Reportes;

namespace SistemaHotelColibri.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuracion)
    {
        var cadenaConexion = configuracion.GetConnectionString("HotelColibri")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:HotelColibri'.");

        services.AddDbContext<HotelColibriContext>(opciones => opciones.UseSqlServer(cadenaConexion));
        services.AddDbContext<IdentidadContext>(opciones => opciones.UseSqlServer(cadenaConexion));

        services.AddIdentity<Usuario, Rol>(opciones =>
        {
            opciones.User.RequireUniqueEmail = true;
            opciones.Password.RequiredLength = 8;
            opciones.Password.RequireDigit = true;
            opciones.Password.RequireUppercase = true;
            opciones.Password.RequireLowercase = true;
            opciones.Password.RequireNonAlphanumeric = false;
            opciones.Lockout.AllowedForNewUsers = true;
            opciones.Lockout.MaxFailedAccessAttempts = 5;
            opciones.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            opciones.SignIn.RequireConfirmedAccount = false;
        })
            .AddEntityFrameworkStores<IdentidadContext>()
            .AddDefaultTokenProviders()
            .AddErrorDescriber<ErroresIdentidadEspanol>()
            .AddClaimsPrincipalFactory<FabricaReclamosUsuario>();

        services.Configure<SecurityStampValidatorOptions>(opciones => opciones.ValidationInterval = TimeSpan.FromMinutes(1));
        services.Configure<DataProtectionTokenProviderOptions>(opciones => opciones.TokenLifespan = TimeSpan.FromHours(2));

        var seccionCorreo = configuracion.GetSection(ConfiguracionCorreo.Seccion);
        services.Configure<ConfiguracionCorreo>(seccionCorreo);
        if (seccionCorreo.Get<ConfiguracionCorreo>()?.EstaConfigurado == true)
        {
            services.AddScoped<IEnviarCorreoDA, EnviarCorreoSmtpDA>();
        }
        else
        {
            services.AddScoped<IEnviarCorreoDA, EnviarCorreoRegistroDA>();
        }

        services.Configure<ConfiguracionIa>(configuracion.GetSection(ConfiguracionIa.Seccion));
        var claveIa = configuracion[ConfiguracionIa.VariableClave];
        if (!string.IsNullOrWhiteSpace(claveIa))
        {
            services.AddSingleton(new AnthropicClient { ApiKey = claveIa });
            services.AddScoped<IGenerarRespuestaIaDA, GenerarRespuestaIaDA>();
        }
        else
        {
            services.AddScoped<IGenerarRespuestaIaDA, GenerarRespuestaIaNoConfiguradaDA>();
        }

        services.AddScoped<IRegistrarConsultaIaDA, RegistrarConsultaIaDA>();
        services.AddScoped<IObtenerConsultaIaDA, ObtenerConsultaIaDA>();
        services.AddScoped<IObtenerUsoRecetasDA, ObtenerUsoRecetasDA>();

        services.AddScoped<IAgregarInventarioDA, AgregarInventarioDA>();
        services.AddScoped<IExisteNombreInventarioDA, ExisteNombreInventarioDA>();
        services.AddScoped<IAgregarMenuDA, AgregarMenuDA>();
        services.AddScoped<IObtenerMenuDA, ObtenerMenuDA>();
        services.AddScoped<IObtenerMenuPorIdDA, ObtenerMenuPorIdDA>();
        services.AddScoped<IEditarMenuDA, EditarMenuDA>();
        services.AddScoped<IEliminarMenuDA, EliminarMenuDA>();
        services.AddScoped<IObtenerRecetaDA, ObtenerRecetaDA>();
                services.AddScoped<IObtenerOpcionesRecetaDA, ObtenerOpcionesRecetaDA>();
                services.AddScoped<IGuardarRecetaDA, GuardarRecetaDA>();
        services.AddScoped<IExisteNombreMenuDA, ExisteNombreMenuDA>();
        services.AddScoped<IObtenerInventarioDA, ObtenerInventarioDA>();
        services.AddScoped<IObtenerInventarioPorIdDA, ObtenerInventarioPorIdDA>();
        services.AddScoped<IEditarInventarioDA, EditarInventarioDA>();
        services.AddScoped<IEliminarInventarioDA, EliminarInventarioDA>();
        services.AddScoped<IObtenerAlertasInventarioDA, ObtenerAlertasInventarioDA>();
        services.AddScoped<IObtenerMovimientosInventarioDA, ObtenerMovimientosInventarioDA>();
        services.AddScoped<IRegistrarBitacoraDA, RegistrarBitacoraDA>();
        services.AddScoped<IObtenerBitacoraDA, ObtenerBitacoraDA>();
        services.AddScoped<IObtenerBitacoraPorIdDA, ObtenerBitacoraPorIdDA>();
        services.AddScoped<IObtenerCategoriaInventarioDA, ObtenerCategoriaInventarioDA>();

        services.AddScoped<IAgregarMesaDA, AgregarMesaDA>();
        services.AddScoped<IExisteNumeroMesaDA, ExisteNumeroMesaDA>();
        services.AddScoped<IObtenerMesaDA, ObtenerMesaDA>();
        services.AddScoped<IObtenerMesaPorIdDA, ObtenerMesaPorIdDA>();
        services.AddScoped<IEditarMesaDA, EditarMesaDA>();
        services.AddScoped<IEliminarMesaDA, EliminarMesaDA>();
        services.AddScoped<ITienePedidoActivoMesaDA, TienePedidoActivoMesaDA>();

        services.AddScoped<IAgregarPedidoDA, AgregarPedidoDA>();
        services.AddScoped<IObtenerPedidoDA, ObtenerPedidoDA>();
        services.AddScoped<IObtenerPedidoPorIdDA, ObtenerPedidoPorIdDA>();
        services.AddScoped<IEditarPedidoDA, EditarPedidoDA>();
        services.AddScoped<IObtenerPedidosAbiertosDA, ObtenerPedidosAbiertosDA>();
        services.AddScoped<IObtenerReservasVigentesDA, ObtenerReservasVigentesDA>();

        // Reportes (REP-001 a REP-005)
        services.AddScoped<IObtenerDatosOcupacionDA, ObtenerDatosOcupacionDA>();
        services.AddScoped<IObtenerDatosVentasDA, ObtenerDatosVentasDA>();
        services.AddScoped<IObtenerDatosIngresosDA, ObtenerDatosIngresosDA>();
        services.AddScoped<IObtenerDatosInventarioDA, ObtenerDatosInventarioDA>();
        services.AddScoped<IObtenerDatosReservasDA, ObtenerDatosReservasDA>();

        services.AddScoped<IAgregarHabitacionDA, AgregarHabitacionDA>();
        services.AddScoped<IExisteNumeroHabitacionDA, ExisteNumeroHabitacionDA>();
        services.AddScoped<IObtenerHabitacionDA, ObtenerHabitacionDA>();
        services.AddScoped<IObtenerHabitacionPorIdDA, ObtenerHabitacionPorIdDA>();
        services.AddScoped<IEditarHabitacionDA, EditarHabitacionDA>();
        services.AddScoped<IEliminarHabitacionDA, EliminarHabitacionDA>();

        services.AddScoped<IAgregarClienteDA, AgregarClienteDA>();
        services.AddScoped<IExisteIdentificacionClienteDA, ExisteIdentificacionClienteDA>();
        services.AddScoped<IExisteCorreoClienteDA, ExisteCorreoClienteDA>();
        services.AddScoped<IObtenerClienteDA, ObtenerClienteDA>();
        services.AddScoped<IObtenerClientePorIdDA, ObtenerClientePorIdDA>();
        services.AddScoped<IEditarClienteDA, EditarClienteDA>();
        services.AddScoped<IEliminarClienteDA, EliminarClienteDA>();
        services.AddScoped<IBuscarClienteDA, BuscarClienteDA>();
        services.AddScoped<IObtenerHistorialClienteDA, ObtenerHistorialClienteDA>();

        services.AddScoped<IAgregarReservaDA, AgregarReservaDA>();
        services.AddScoped<IObtenerReservaDA, ObtenerReservaDA>();
        services.AddScoped<IObtenerReservaPorIdDA, ObtenerReservaPorIdDA>();
        services.AddScoped<IEditarReservaDA, EditarReservaDA>();
        services.AddScoped<IEliminarReservaDA, EliminarReservaDA>();
        services.AddScoped<ICheckInReservaDA, CheckInReservaDA>();
        services.AddScoped<ICheckOutReservaDA, CheckOutReservaDA>();
        services.AddScoped<ICheckOutAutomaticoReservaDA, CheckOutAutomaticoReservaDA>();
        services.AddScoped<IHabitacionDisponibleReservaDA, HabitacionDisponibleReservaDA>();
        services.AddScoped<IObtenerOpcionesReservaDA, ObtenerOpcionesReservaDA>();

        services.AddScoped<IAgregarEventoDA, AgregarEventoDA>();
        services.AddScoped<IObtenerEventoDA, ObtenerEventoDA>();
        services.AddScoped<IObtenerEventoPorIdDA, ObtenerEventoPorIdDA>();
        services.AddScoped<IEditarEventoDA, EditarEventoDA>();
        services.AddScoped<IEliminarEventoDA, EliminarEventoDA>();
        services.AddScoped<IObtenerEspacioEventoDA, ObtenerEspacioEventoDA>();
        services.AddScoped<IObtenerEspacioEventoPorIdDA, ObtenerEspacioEventoPorIdDA>();
        services.AddScoped<IEspacioDisponibleEventoDA, EspacioDisponibleEventoDA>();

        services.AddScoped<IIniciarSesionDA, IniciarSesionDA>();
        services.AddScoped<ICerrarSesionDA, CerrarSesionDA>();
        services.AddScoped<IAgregarUsuarioDA, AgregarUsuarioDA>();
        services.AddScoped<IObtenerUsuarioDA, ObtenerUsuarioDA>();
        services.AddScoped<IObtenerUsuarioPorIdDA, ObtenerUsuarioPorIdDA>();
        services.AddScoped<IEditarUsuarioDA, EditarUsuarioDA>();
        services.AddScoped<IEliminarUsuarioDA, EliminarUsuarioDA>();
        services.AddScoped<IActivarUsuarioDA, ActivarUsuarioDA>();
        services.AddScoped<IBloquearUsuarioDA, BloquearUsuarioDA>();
        services.AddScoped<IRestablecerContrasenaUsuarioDA, RestablecerContrasenaUsuarioDA>();
        services.AddScoped<ICambiarContrasenaDA, CambiarContrasenaDA>();
        services.AddScoped<IRecuperarContrasenaDA, RecuperarContrasenaDA>();
        services.AddScoped<IObtenerRolDA, ObtenerRolDA>();
        services.AddScoped<IExisteNombreUsuarioDA, ExisteNombreUsuarioDA>();
        services.AddScoped<IExisteCorreoUsuarioDA, ExisteCorreoUsuarioDA>();

        services.AddScoped<IAgregarTareaDA, AgregarTareaDA>();
        services.AddScoped<IObtenerTareaDA, ObtenerTareaDA>();
        services.AddScoped<IObtenerTareaPorIdDA, ObtenerTareaPorIdDA>();
        services.AddScoped<IEditarTareaDA, EditarTareaDA>();
        services.AddScoped<ICambiarEstadoTareaDA, CambiarEstadoTareaDA>();
        services.AddScoped<ICancelarTareaDA, CancelarTareaDA>();
        services.AddScoped<IExisteTareaActivaDA, ExisteTareaActivaDA>();
        services.AddScoped<IObtenerPersonalHousekeepingDA, ObtenerPersonalHousekeepingDA>();
        services.AddScoped<IObtenerHabitacionesTareaDA, ObtenerHabitacionesTareaDA>();

        services.AddScoped<IObtenerFacturaDA, ObtenerFacturaDA>();
        services.AddScoped<IObtenerFacturaPorIdDA, ObtenerFacturaPorIdDA>();
        services.AddScoped<IObtenerReservaFacturableDA, ObtenerReservaFacturableDA>();
        services.AddScoped<IObtenerEventoFacturableDA, ObtenerEventoFacturableDA>();
        services.AddScoped<IObtenerPedidoFacturableDA, ObtenerPedidoFacturableDA>();
        services.AddScoped<IRegistrarFacturaDA, RegistrarFacturaDA>();
        services.AddScoped<IAnularFacturaDA, AnularFacturaDA>();
        services.AddScoped<IRegistrarPagoDA, RegistrarPagoDA>();

        return services;
    }
}