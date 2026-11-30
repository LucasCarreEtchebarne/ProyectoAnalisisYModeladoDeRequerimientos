using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Pedidos;
using SistemaHotelColibri.Abstract.Modelos.Pedidos;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Entidades;
using SistemaHotelColibri.DataAccess.Inventarios;

namespace SistemaHotelColibri.DataAccess.Pedidos;

public class EditarPedidoDA : IEditarPedidoDA
{
    private readonly HotelColibriContext _contexto;

    public EditarPedidoDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<bool> EditarAsync(PedidoDto pedido)
    {
        await using var transaccion = await _contexto.Database.BeginTransactionAsync();

        var mesaAnterior = await _contexto.Pedido
            .Where(p => p.IdPedido == pedido.IdPedido)
            .Select(p => p.IdMesa)
            .FirstOrDefaultAsync();

        var afectados = await PendienteSinFactura(pedido.IdPedido)
            .ExecuteUpdateAsync(cambios => cambios
                .SetProperty(p => p.TipoPedido, pedido.TipoPedido)
                .SetProperty(p => p.IdCliente, pedido.IdCliente)
                .SetProperty(p => p.IdMesa, pedido.IdMesa)
                .SetProperty(p => p.IdHabitacion, pedido.IdHabitacion)
                .SetProperty(p => p.IdReserva, pedido.IdReserva)
                .SetProperty(p => p.Observaciones, pedido.Observaciones));

        if (afectados == 0)
        {
            return false;
        }

        await _contexto.DetallePedido
            .Where(detalle => detalle.IdPedido == pedido.IdPedido)
            .ExecuteDeleteAsync();

        _contexto.DetallePedido.AddRange(pedido.Detalles.Select(detalle => new DetallePedido
        {
            IdPedido = pedido.IdPedido,
            IdProductoMenu = detalle.IdProductoMenu,
            Cantidad = detalle.Cantidad,
            PrecioUnitario = detalle.PrecioUnitario
        }));

        await _contexto.SaveChangesAsync();

        await ConsumoInventario.DevolverAsync(_contexto, pedido.IdPedido, pedido.IdUsuario);
        await ConsumoInventario.DescontarAsync(_contexto, pedido.IdPedido, pedido.IdUsuario,
            pedido.Detalles.Select(d => (d.IdProductoMenu, (decimal)d.Cantidad)));
        await ConsumoInventario.RehabilitarPlatosAsync(_contexto);

        // Si el pedido cambió
        if (mesaAnterior != pedido.IdMesa)
        {
            await SincronizadorMesaPedido.LiberarAsync(_contexto, mesaAnterior, pedido.IdPedido);
        }

        await SincronizadorMesaPedido.OcuparAsync(_contexto, pedido.IdMesa);
        await transaccion.CommitAsync();

        return true;
    }

    public async Task<bool> InactivarAsync(int idPedido)
    {
        var idMesa = await _contexto.Pedido
            .Where(p => p.IdPedido == idPedido)
            .Select(p => p.IdMesa)
            .FirstOrDefaultAsync();

        await using var transaccion = await _contexto.Database.BeginTransactionAsync();

        var idUsuario = await _contexto.Pedido
            .Where(p => p.IdPedido == idPedido)
            .Select(p => p.IdUsuario)
            .FirstOrDefaultAsync();

        var afectados = await PendienteSinFactura(idPedido)
            .ExecuteUpdateAsync(cambios => cambios
                .SetProperty(p => p.EstadoPedido, Estados.Pedido.Inactivo));

        if (afectados > 0)
        {
            await ConsumoInventario.DevolverAsync(_contexto, idPedido, idUsuario);
            await ConsumoInventario.RehabilitarPlatosAsync(_contexto);
            await SincronizadorMesaPedido.LiberarAsync(_contexto, idMesa, idPedido);
        }

        await transaccion.CommitAsync();
        return afectados > 0;
    }

    private IQueryable<Pedido> PendienteSinFactura(int idPedido)
    {
        return _contexto.Pedido.Where(pedido =>
            pedido.IdPedido == idPedido &&
            pedido.EstadoPedido == Estados.Pedido.Pendiente &&
            !pedido.DetalleFactura.Any(d => d.IdFacturaNavigation.EstadoFactura != Estados.Factura.Anulada));
    }
}