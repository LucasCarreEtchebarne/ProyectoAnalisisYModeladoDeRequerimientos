using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Reservas;

public class CheckInReservaDA : ICheckInReservaDA
{
    private readonly HotelColibriContext _contexto;

    public CheckInReservaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<bool> CheckInAsync(int idReserva)
    {
        var entidad = await _contexto.Reserva.FindAsync(idReserva);
        if (entidad == null)
        {
            return false;
        }

        entidad.EstadoReserva = Estados.Reserva.CheckIn;
        await SincronizadorHabitacionReserva.AplicarAsync(_contexto, entidad.IdHabitacion, entidad.EstadoReserva);
        await _contexto.SaveChangesAsync();
        return true;
    }
}
