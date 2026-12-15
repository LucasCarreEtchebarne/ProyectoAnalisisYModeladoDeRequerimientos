using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

namespace SistemaHotelColibri.BusinessLogic.Reservas;

public class CheckInReservaBL : ICheckInReservaBL
{
    private readonly ICheckInReservaDA _checkInDA;
    private readonly IObtenerReservaPorIdDA _obtenerPorIdDA;

    public CheckInReservaBL(ICheckInReservaDA checkInDA, IObtenerReservaPorIdDA obtenerPorIdDA)
    {
        _checkInDA = checkInDA;
        _obtenerPorIdDA = obtenerPorIdDA;
    }

    public async Task<ResultadoOperacion> CheckInAsync(int idReserva)
    {
        var reserva = await _obtenerPorIdDA.ObtenerPorIdAsync(idReserva);
        if (reserva == null)
        {
            return ResultadoOperacion.Error(Mensajes.NoEncontrado);
        }

        var error = ReglasReserva.ValidarCheckIn(reserva, HoraCostaRica.Hoy);
        if (error != null)
        {
            return ResultadoOperacion.Error(error);
        }

        return await _checkInDA.CheckInAsync(idReserva)
            ? ResultadoOperacion.Ok(Mensajes.CheckInRegistrado, idReserva)
            : ResultadoOperacion.Error(Mensajes.NoEncontrado);
    }
}
