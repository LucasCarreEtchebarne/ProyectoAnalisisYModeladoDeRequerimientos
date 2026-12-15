using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Entidades;

namespace SistemaHotelColibri.DataAccess.Inventarios;

public static class ConsumoInventario
{
    private const string Salida = "Salida";
    private const string Entrada = "Entrada";

    public static async Task DescontarAsync(
        HotelColibriContext contexto, int idPedido, int idUsuario,
        IEnumerable<(int IdProductoMenu, decimal Cantidad)> lineas)
    {
        var porPlato = lineas
            .GroupBy(l => l.IdProductoMenu)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Cantidad));
        var idsPlatos = porPlato.Keys.ToList();

        var recetas = await contexto.RecetaProducto
            .Where(r => idsPlatos.Contains(r.IdProductoMenu))
            .ToListAsync();
        if (recetas.Count == 0)
        {
            return;
        }

        var necesario = recetas
            .GroupBy(r => r.IdProducto)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.CantidadUtilizada * porPlato[r.IdProductoMenu]));
        var idsProductos = necesario.Keys.ToList();

        var productos = await contexto.Inventario
            .Where(i => idsProductos.Contains(i.IdProducto))
            .ToListAsync();

        foreach (var producto in productos)
        {
            var cantidad = necesario[producto.IdProducto];
            if (producto.Stock < cantidad)
            {
                throw new StockInsuficienteException(string.Format(Mensajes.StockInsuficienteIngrediente,
                    producto.NombreProducto, Formato.Cantidad(cantidad), producto.UnidadMedida,
                    Formato.Cantidad(producto.Stock)));
            }
        }

        foreach (var producto in productos)
        {
            var cantidad = necesario[producto.IdProducto];
            producto.Stock -= cantidad;
            contexto.MovimientoInventario.Add(Movimiento(producto, idUsuario, idPedido, Salida, cantidad,
                string.Format(Mensajes.MotivoConsumoPedido, idPedido)));
        }

        await contexto.SaveChangesAsync();
        await MarcarAgotadosAsync(contexto, idsProductos);
    }

    public static async Task AjustarAsync(
        HotelColibriContext contexto, int idPedido, int idUsuario,
        IEnumerable<(int IdProductoMenu, decimal Cantidad)> lineas)
    {
        var porPlato = lineas
            .GroupBy(l => l.IdProductoMenu)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Cantidad));
        var idsPlatos = porPlato.Keys.ToList();

        var recetas = await contexto.RecetaProducto
            .Where(r => idsPlatos.Contains(r.IdProductoMenu))
            .ToListAsync();
        var necesario = recetas
            .GroupBy(r => r.IdProducto)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.CantidadUtilizada * porPlato[r.IdProductoMenu]));

        var movimientos = await contexto.MovimientoInventario
            .Where(m => m.IdPedido == idPedido)
            .ToListAsync();
        var consumido = movimientos
            .GroupBy(m => m.IdProducto)
            .ToDictionary(g => g.Key, g => g.Sum(m => m.TipoMovimiento == Salida ? m.Cantidad
                : m.TipoMovimiento == Entrada ? -m.Cantidad : 0));

        var diferencias = necesario.Keys.Union(consumido.Keys)
            .ToDictionary(
                id => id,
                id => necesario.GetValueOrDefault(id) - consumido.GetValueOrDefault(id))
            .Where(d => d.Value != 0)
            .ToDictionary(d => d.Key, d => d.Value);
        if (diferencias.Count == 0)
        {
            return;
        }

        var idsProductos = diferencias.Keys.ToList();
        var productos = await contexto.Inventario
            .Where(i => idsProductos.Contains(i.IdProducto))
            .ToListAsync();

        foreach (var producto in productos)
        {
            var diferencia = diferencias[producto.IdProducto];
            if (diferencia > 0 && producto.Stock < diferencia)
            {
                throw new StockInsuficienteException(string.Format(Mensajes.StockInsuficienteIngrediente,
                    producto.NombreProducto, Formato.Cantidad(diferencia), producto.UnidadMedida,
                    Formato.Cantidad(producto.Stock)));
            }
        }

        foreach (var producto in productos)
        {
            var diferencia = diferencias[producto.IdProducto];
            producto.Stock -= diferencia;
            contexto.MovimientoInventario.Add(diferencia > 0
                ? Movimiento(producto, idUsuario, idPedido, Salida, diferencia,
                    string.Format(Mensajes.MotivoConsumoPedido, idPedido))
                : Movimiento(producto, idUsuario, idPedido, Entrada, -diferencia,
                    string.Format(Mensajes.MotivoDevolucionPedido, idPedido)));
        }

        await contexto.SaveChangesAsync();
        await MarcarAgotadosAsync(contexto, idsProductos);
    }

    public static async Task DevolverAsync(HotelColibriContext contexto, int idPedido, int idUsuario)
    {
        var movimientos = await contexto.MovimientoInventario
            .Where(m => m.IdPedido == idPedido)
            .ToListAsync();

        var devolver = movimientos
            .GroupBy(m => m.IdProducto)
            .Select(g => new
            {
                IdProducto = g.Key,
                Cantidad = g.Sum(m => m.TipoMovimiento == Salida ? m.Cantidad
                    : m.TipoMovimiento == Entrada ? -m.Cantidad : 0)
            })
            .Where(x => x.Cantidad > 0)
            .ToDictionary(x => x.IdProducto, x => x.Cantidad);
        if (devolver.Count == 0)
        {
            return;
        }

        var idsProductos = devolver.Keys.ToList();
        var productos = await contexto.Inventario
            .Where(i => idsProductos.Contains(i.IdProducto))
            .ToListAsync();

        foreach (var producto in productos)
        {
            var cantidad = devolver[producto.IdProducto];
            producto.Stock += cantidad;
            contexto.MovimientoInventario.Add(Movimiento(producto, idUsuario, idPedido, Entrada, cantidad,
                string.Format(Mensajes.MotivoDevolucionPedido, idPedido)));
        }

        await contexto.SaveChangesAsync();
    }

    public static async Task MarcarAgotadosAsync(HotelColibriContext contexto, IEnumerable<int> idsProductos)
    {
        var ids = idsProductos.ToList();
        var platos = await contexto.Menu
            .Where(m => m.EstadoProductoMenu == Estados.ProductoMenu.Disponible
                     && m.RecetaProducto.Any(r => ids.Contains(r.IdProducto)))
            .Include(m => m.RecetaProducto).ThenInclude(r => r.IdProductoNavigation)
            .ToListAsync();

        foreach (var plato in platos)
        {
            if (plato.RecetaProducto.Any(r => r.IdProductoNavigation.Stock < r.CantidadUtilizada))
            {
                plato.EstadoProductoMenu = Estados.ProductoMenu.Agotado;
            }
        }

        await contexto.SaveChangesAsync();
    }

    public static async Task RehabilitarPlatosAsync(HotelColibriContext contexto)
    {
        var platos = await contexto.Menu
            .Where(m => m.EstadoProductoMenu == Estados.ProductoMenu.Agotado && m.RecetaProducto.Any())
            .Include(m => m.RecetaProducto).ThenInclude(r => r.IdProductoNavigation)
            .ToListAsync();

        foreach (var plato in platos)
        {
            if (plato.RecetaProducto.All(r => r.IdProductoNavigation.Stock >= r.CantidadUtilizada))
            {
                plato.EstadoProductoMenu = Estados.ProductoMenu.Disponible;
            }
        }

        await contexto.SaveChangesAsync();
    }

    private static MovimientoInventario Movimiento(
        Inventario producto, int idUsuario, int idPedido, string tipo, decimal cantidad, string motivo) => new()
    {
        IdProducto = producto.IdProducto,
        IdUsuario = idUsuario,
        IdPedido = idPedido,
        TipoMovimiento = tipo,
        Cantidad = cantidad,
        StockResultante = producto.Stock,
        FechaHora = HoraCostaRica.Ahora,
        Motivo = motivo
    };
}
