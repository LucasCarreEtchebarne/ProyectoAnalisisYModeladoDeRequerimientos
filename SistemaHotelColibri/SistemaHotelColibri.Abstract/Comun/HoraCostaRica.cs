namespace SistemaHotelColibri.Abstract.Comun;

public static class HoraCostaRica
{
    private static readonly TimeSpan Desfase = TimeSpan.FromHours(-6);

    public static DateTime Ahora => DateTime.UtcNow.Add(Desfase);

    public static DateOnly Hoy => DateOnly.FromDateTime(Ahora);
}
