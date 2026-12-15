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

    // El estado "Ocupada" de una habitación sale de su reserva activa (en check-in).
    // 1) Una estadía cuya fecha de salida ya pasó sin check-out se cierra sola y la habitación pasa a "En limpieza".
    //    El día de la salida la reserva sigue abierta: aparece en "Salidas" del inicio hasta que hagan el check-out.
    // 2) Una habitación marcada "Ocupada" que ya no tiene ninguna reserva en check-in también pasa a "En limpieza".
    public async Task<int> CheckOutVencidasAsync(DateOnly hoy)
    {
        var vencidas = await _contexto.Reserva
            .Where(r => r.EstadoReserva == Estados.Reserva.CheckIn && r.FechaSalida < hoy)
            .ToListAsync();

        foreach (var entidad in vencidas)
        {
            entidad.EstadoReserva = Estados.Reserva.CheckOut;
            await SincronizadorHabitacionReserva.AplicarAsync(_contexto, entidad.IdHabitacion, entidad.EstadoReserva);
        }

        await _contexto.SaveChangesAsync();

        var sinHuesped = await _contexto.Habitacion
            .Where(h => h.EstadoHabitacion == Estados.Habitacion.Ocupada
                     && !_contexto.Reserva.Any(r => r.IdHabitacion == h.IdHabitacion && r.EstadoReserva == Estados.Reserva.CheckIn))
            .ExecuteUpdateAsync(cambios => cambios.SetProperty(h => h.EstadoHabitacion, Estados.Habitacion.Limpieza));

        return vencidas.Count + sinHuesped;
    }
}
