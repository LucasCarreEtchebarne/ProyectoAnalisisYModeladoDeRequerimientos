namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

public interface ICheckOutAutomaticoReservaDA
{
    Task<int> CheckOutVencidasAsync(DateOnly hoy);
}
