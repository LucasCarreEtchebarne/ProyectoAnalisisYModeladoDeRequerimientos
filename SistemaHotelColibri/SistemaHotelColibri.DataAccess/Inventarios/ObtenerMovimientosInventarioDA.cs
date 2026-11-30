using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Inventarios;
using SistemaHotelColibri.Abstract.Modelos.Inventarios;
using SistemaHotelColibri.DataAccess.Comun;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Inventarios;

public class ObtenerMovimientosInventarioDA : IObtenerMovimientosInventarioDA
{
    private readonly HotelColibriContext _contexto;

    public ObtenerMovimientosInventarioDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ResultadoPaginado<MovimientoInventarioDto>> ObtenerAsync(FiltroListado filtro)
    {
        var consulta = _contexto.MovimientoInventario.AsNoTracking()
            .Include(m => m.IdProductoNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
        {
            consulta = consulta.Where(m => m.TipoMovimiento == filtro.Estado);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda;
            consulta = consulta.Where(m => m.IdProductoNavigation.NombreProducto.Contains(texto)
                                        || (m.Motivo != null && m.Motivo.Contains(texto)));
        }

        var pagina = await consulta
            .OrderByDescending(m => m.FechaHora)
            .ThenByDescending(m => m.IdMovimiento)
            .PaginarAsync(filtro.Pagina, filtro.TamanoPagina);

        return pagina.Mapear(m => new MovimientoInventarioDto
        {
            IdMovimiento = m.IdMovimiento,
            IdProducto = m.IdProducto,
            NombreProducto = m.IdProductoNavigation.NombreProducto,
            UnidadMedida = m.IdProductoNavigation.UnidadMedida,
            IdPedido = m.IdPedido,
            TipoMovimiento = m.TipoMovimiento,
            Cantidad = m.Cantidad,
            StockResultante = m.StockResultante,
            FechaHora = m.FechaHora,
            Motivo = m.Motivo
        });
    }
}
