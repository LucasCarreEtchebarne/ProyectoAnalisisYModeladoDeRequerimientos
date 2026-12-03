using SistemaHotelColibri.Abstract.Comun;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;

public interface ICheckInReservaBL
{
    Task<ResultadoOperacion> CheckInAsync(int idReserva);
}
