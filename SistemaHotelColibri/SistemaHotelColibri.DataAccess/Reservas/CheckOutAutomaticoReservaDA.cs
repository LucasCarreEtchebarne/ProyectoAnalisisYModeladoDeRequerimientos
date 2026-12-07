using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Reservas;

public class CheckOutAutomaticoReservaDA : ICheckOutAutomaticoReservaDA
{
    private readonly HotelColibriContext _contexto;

    public CheckOutAutomaticoReservaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<int> CheckOutVencidasAsync(DateOnly hoy)
    {
        var vencidas = await _contexto.Reserva
            .Where(r => r.EstadoReserva == Estados.Reserva.CheckIn && r.FechaSalida <= hoy)
            .ToListAsync();

        foreach (var entidad in vencidas)
        {
            entidad.EstadoReserva = Estados.Reserva.CheckOut;
            await SincronizadorHabitacionReserva.AplicarAsync(_contexto, entidad.IdHabitacion, entidad.EstadoReserva);
            await _contexto.SaveChangesAsync();
        }

        return vencidas.Count;
    }
}
