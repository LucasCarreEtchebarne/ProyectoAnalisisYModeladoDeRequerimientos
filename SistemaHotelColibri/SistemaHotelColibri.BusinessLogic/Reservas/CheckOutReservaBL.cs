using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

namespace SistemaHotelColibri.BusinessLogic.Reservas;

public class CheckOutReservaBL : ICheckOutReservaBL
{
    private readonly ICheckOutReservaDA _checkOutDA;
    private readonly IObtenerReservaPorIdDA _obtenerPorIdDA;

    public CheckOutReservaBL(ICheckOutReservaDA checkOutDA, IObtenerReservaPorIdDA obtenerPorIdDA)
    {
        _checkOutDA = checkOutDA;
        _obtenerPorIdDA = obtenerPorIdDA;
    }

    public async Task<ResultadoOperacion> CheckOutAsync(int idReserva)
    {
        var reserva = await _obtenerPorIdDA.ObtenerPorIdAsync(idReserva);
        if (reserva == null)
        {
            return ResultadoOperacion.Error(Mensajes.NoEncontrado);
        }

        var error = ReglasReserva.ValidarCheckOut(reserva);
        if (error != null)
        {
            return ResultadoOperacion.Error(error);
        }

        return await _checkOutDA.CheckOutAsync(idReserva)
            ? ResultadoOperacion.Ok(Mensajes.CheckOutRegistrado, idReserva)
            : ResultadoOperacion.Error(Mensajes.NoEncontrado);
    }
}
