namespace SistemaHotelColibri.Abstract.Comun;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Recepcionista = "Recepcionista";
    public const string Mesero = "Mesero";
    public const string Housekeeping = "Housekeeping";

    public static readonly string[] Todos = [Administrador, Recepcionista, Mesero, Housekeeping];

    public const string AccesoHospedaje = Administrador + "," + Recepcionista;
    public const string AccesoInventario = Administrador + "," + Mesero;
    public const string EdicionInventario = Administrador;
    public const string AccesoMesas = Administrador + "," + Mesero;
    public const string AccesoMenu = Administrador + "," + Recepcionista + "," + Mesero;
    public const string AccesoHousekeeping = Administrador + "," + Recepcionista + "," + Housekeeping;
    public const string AccesoFacturacion = Administrador + "," + Recepcionista;

    // Reportes: recepción ve ocupación y reservas; los de dinero e inventario son solo del Administrador.
    public const string AccesoReportes = Administrador + "," + Recepcionista;
    public const string AccesoReportesFinancieros = Administrador;
}
