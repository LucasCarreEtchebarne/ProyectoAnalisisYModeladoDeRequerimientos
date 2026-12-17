using System.Globalization;

namespace SistemaHotelColibri.Abstract.Comun;

public static class Formato
{
    private static readonly CultureInfo Cultura = CulturaSistema.Crear();

    private static readonly CultureInfo CulturaMonto = CrearCulturaMonto();

    private static CultureInfo CrearCulturaMonto()
    {
        var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-CR").Clone();
        cultura.NumberFormat.NumberDecimalSeparator = ",";
        cultura.NumberFormat.NumberGroupSeparator = "\u00A0";
        return cultura;
    }

    public static string Colones(decimal monto) => "₡" + monto.ToString("#,##0.00", CulturaMonto);

    public static string Porcentaje(decimal valor) => valor.ToString("0.0", CulturaMonto) + " %";

    public static string Cantidad(decimal cantidad) => cantidad.ToString("#,##0.###", Cultura);

    public static string Fecha(DateOnly fecha) => fecha.ToString("dd/MM/yyyy", Cultura);

    public static string Fecha(DateTime fecha) => fecha.ToString("dd/MM/yyyy", Cultura);

    public static string Hora(TimeOnly hora) => hora.ToString("HH:mm", Cultura);

    public static string FechaHora(DateTime fecha) => fecha.ToString("dd/MM/yyyy hh:mm tt", Cultura);

    public static string EstadoTarea(string estado) =>
        estado == Estados.Tarea.EnProceso ? "En proceso" : estado;
}

public static class CulturaSistema
{
    public static CultureInfo Crear()
    {
        var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-CR").Clone();
        cultura.NumberFormat.NumberDecimalSeparator = ".";
        cultura.NumberFormat.NumberGroupSeparator = ",";
        cultura.NumberFormat.CurrencyDecimalSeparator = ".";
        cultura.NumberFormat.CurrencyGroupSeparator = ",";
        cultura.NumberFormat.CurrencySymbol = "₡";
        cultura.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
        return cultura;
    }
}
