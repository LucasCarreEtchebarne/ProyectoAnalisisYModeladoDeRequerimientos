using SistemaHotelColibri.Abstract.Comun;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;

public interface ICheckOutReservaBL
{
    Task<ResultadoOperacion> CheckOutAsync(int idReserva);
}
