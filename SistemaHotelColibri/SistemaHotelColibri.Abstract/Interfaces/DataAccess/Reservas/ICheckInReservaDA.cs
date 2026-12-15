namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

public interface ICheckInReservaDA
{
    Task<bool> CheckInAsync(int idReserva);
}
