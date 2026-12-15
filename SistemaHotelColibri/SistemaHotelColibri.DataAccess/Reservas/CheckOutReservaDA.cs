using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Reservas;

public class CheckOutReservaDA : ICheckOutReservaDA
{
    private readonly HotelColibriContext _contexto;

    public CheckOutReservaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<bool> CheckOutAsync(int idReserva)
    {
        var entidad = await _contexto.Reserva.FindAsync(idReserva);
        if (entidad == null)
        {
            return false;
        }

        // Si el huésped sale antes de lo previsto, solo se factura lo hospedado (mínimo una noche).
        var hoy = HoraCostaRica.Hoy;
        if (hoy < entidad.FechaSalida)
        {
            var minima = entidad.FechaEntrada.AddDays(1);
            entidad.FechaSalida = hoy > minima ? hoy : minima;
        }

        entidad.EstadoReserva = Estados.Reserva.CheckOut;
        await SincronizadorHabitacionReserva.AplicarAsync(_contexto, entidad.IdHabitacion, entidad.EstadoReserva);
        await _contexto.SaveChangesAsync();
        return true;
    }
}
