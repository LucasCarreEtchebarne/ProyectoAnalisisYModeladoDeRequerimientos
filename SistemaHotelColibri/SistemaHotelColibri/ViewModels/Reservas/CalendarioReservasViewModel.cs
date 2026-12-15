using SistemaHotelColibri.Abstract.Modelos.Reservas;

namespace SistemaHotelColibri.ViewModels.Reservas;

public class CalendarioReservasViewModel
{
    public DateOnly Mes { get; init; }
    public DateOnly? DiaSeleccionado { get; init; }
    public List<ReservaDto> Reservas { get; init; } = [];

    public DateOnly MesAnterior => Mes.AddMonths(-1);
    public DateOnly MesSiguiente => Mes.AddMonths(1);

    public int DiasEnElMes => DateTime.DaysInMonth(Mes.Year, Mes.Month);
    public int HuecosIniciales => (int)Mes.DayOfWeek;

    public List<ReservaDto> ReservasDelDia(DateOnly dia) =>
        Reservas.Where(r => r.FechaEntrada <= dia && dia < r.FechaSalida)
                .OrderBy(r => r.NumeroHabitacion)
                .ToList();
}
