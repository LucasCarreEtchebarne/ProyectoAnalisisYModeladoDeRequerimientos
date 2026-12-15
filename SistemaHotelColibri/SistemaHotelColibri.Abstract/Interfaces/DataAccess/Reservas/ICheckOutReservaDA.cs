namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

public interface ICheckOutReservaDA
{
    Task<bool> CheckOutAsync(int idReserva);
}
