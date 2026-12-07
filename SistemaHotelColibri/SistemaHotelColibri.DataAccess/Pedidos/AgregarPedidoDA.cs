using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Pedidos;
using SistemaHotelColibri.Abstract.Modelos.Pedidos;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Entidades;
using SistemaHotelColibri.DataAccess.Inventarios;

namespace SistemaHotelColibri.DataAccess.Pedidos;

public class AgregarPedidoDA : IAgregarPedidoDA
{
    private readonly HotelColibriContext _contexto;

    public AgregarPedidoDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<int> AgregarAsync(PedidoDto pedido)
    {
        var entidad = new Pedido
        {
            IdCliente = pedido.IdCliente,
            IdUsuario = pedido.IdUsuario,
            IdMesa = pedido.IdMesa,
            IdHabitacion = pedido.IdHabitacion,
            IdReserva = pedido.IdReserva,
            TipoPedido = pedido.TipoPedido,
            EstadoPedido = Estados.Pedido.Pendiente,
            FechaHoraPedido = HoraCostaRica.Ahora,
            Observaciones = pedido.Observaciones,
            DetallePedido = pedido.Detalles
                .Select(detalle => new DetallePedido
                {
                    IdProductoMenu = detalle.IdProductoMenu,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = detalle.PrecioUnitario
                })
                .ToList()
        };

        await using var transaccion = await _contexto.Database.BeginTransactionAsync();

        _contexto.Pedido.Add(entidad);
        await _contexto.SaveChangesAsync();

        await ConsumoInventario.DescontarAsync(_contexto, entidad.IdPedido, pedido.IdUsuario,
            pedido.Detalles.Select(d => (d.IdProductoMenu, (decimal)d.Cantidad)));

        await SincronizadorMesaPedido.OcuparAsync(_contexto, entidad.IdMesa);
        await transaccion.CommitAsync();

        return entidad.IdPedido;
    }
}