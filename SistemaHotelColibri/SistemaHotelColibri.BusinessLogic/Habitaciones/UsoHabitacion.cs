using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Pedidos;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

namespace SistemaHotelColibri.BusinessLogic.Habitaciones;

internal static class UsoHabitacion
{
    public static async Task<string?> MotivoParaNoInactivarAsync(
        int idHabitacion,
        IObtenerReservasVigentesDA reservasDA,
        IObtenerPedidosAbiertosDA pedidosDA)
    {
        var hoy = HoraCostaRica.Hoy;
        var reserva = (await reservasDA.ObtenerAsync(hoy)).FirstOrDefault(r => r.IdHabitacion == idHabitacion);
        if (reserva != null)
        {
            return $"No se puede inactivar: tiene la reserva {Codigos.Reserva(reserva.IdReserva)} de {reserva.NombreCliente} " +
                   $"({reserva.FechaEntrada:dd/MM} al {reserva.FechaSalida:dd/MM}). Cancélela o cámbiela de habitación primero.";
        }

        var cuenta = (await pedidosDA.ObtenerAsync()).FirstOrDefault(p => p.IdHabitacion == idHabitacion);
        if (cuenta != null)
        {
            return $"No se puede inactivar: tiene la cuenta abierta del pedido {Codigos.Pedido(cuenta.IdPedido)}. Cóbrela o ciérrela primero.";
        }

        return null;
    }
}
