namespace SistemaHotelColibri.Abstract.Comun;

public static class ModulosBitacora
{
    public const string Habitaciones = "HRE";
    public const string Reservas = "HRE";
    public const string Eventos = "HRE";
    public const string Pedidos = "RPV";
    public const string Menu = "RPV";
    public const string Mesas = "RPV";
    public const string Inventario = "INV";
    public const string Clientes = "CLI";
    public const string Housekeeping = "HSK";
    public const string Facturacion = "FAC";
    public const string Usuarios = "USR";
    public const string Reportes = "REP";
    public const string AsistenteIa = "IA";

    public static readonly string[] Todos = [Habitaciones, Pedidos, Inventario, Clientes, Housekeeping, Facturacion, Usuarios, Reportes, AsistenteIa];

    public static string Nombre(string modulo) => modulo switch
    {
        Habitaciones => "Hospedaje y eventos",
        Pedidos => "Restaurante y ventas",
        Inventario => "Inventario",
        Clientes => "Clientes",
        Housekeeping => "Housekeeping",
        Facturacion => "Facturación",
        Usuarios => "Usuarios",
        Reportes => "Reportes",
        AsistenteIa => "Asistente IA",
        _ => modulo
    };
}

public static class AccionesBitacora
{
    public const string Crear = "Crear";
    public const string Editar = "Editar";
    public const string Inactivar = "Inactivar";
    public const string Activar = "Activar";
    public const string Bloquear = "Bloquear";
    public const string Desbloquear = "Desbloquear";
    public const string Restablecer = "Restablecer contraseña";
    public const string CheckIn = "Check-in";
    public const string CheckOut = "Check-out";
    public const string Anular = "Anular";
    public const string Pagar = "Registrar pago";
    public const string CambiarEstado = "Cambiar estado";
    public const string Cancelar = "Cancelar";
    public const string Generar = "Generar reporte";
    public const string Exportar = "Exportar reporte";
    public const string AnalizarIa = "Generar análisis IA";
    public const string IniciarSesion = "Iniciar sesión";
    public const string CerrarSesion = "Cerrar sesión";
    public const string InicioSesionFallido = "Inicio de sesión fallido";
}
