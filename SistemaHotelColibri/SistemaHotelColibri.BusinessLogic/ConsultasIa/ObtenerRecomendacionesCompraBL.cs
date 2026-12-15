using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class ObtenerRecomendacionesCompraBL : IObtenerRecomendacionesCompraBL
{
    private readonly IObtenerReporteInventarioBL _inventarioBL;
    private readonly IObtenerUsoRecetasDA _recetasDA;

    public ObtenerRecomendacionesCompraBL(IObtenerReporteInventarioBL inventarioBL, IObtenerUsoRecetasDA recetasDA)
    {
        _inventarioBL = inventarioBL;
        _recetasDA = recetasDA;
    }

    public async Task<RecomendacionesCompraDto> ObtenerAsync(FiltroReporte filtro)
    {
        var hoy = HoraCostaRica.Hoy;
        if (filtro.Hasta > hoy)
        {
            filtro.Hasta = hoy;
        }

        if (filtro.Desde > filtro.Hasta)
        {
            filtro.Desde = filtro.Hasta;
        }

        filtro.Busqueda = null;
        filtro.SoloStockBajo = false;

        var inventario = await _inventarioBL.ObtenerAsync(filtro);
        var recetas = await _recetasDA.ObtenerAsync();
        var dias = inventario.Hasta.DayNumber - inventario.Desde.DayNumber + 1;

        var productos = inventario.Productos
            .Select(p => Recomendacion(p, dias, recetas.Where(r => r.IdProducto == p.IdProducto)))
            .OrderBy(p => Gravedad(p.Prioridad))
            .ThenBy(p => p.DiasHastaMinimo ?? decimal.MaxValue)
            .ThenBy(p => p.Producto)
            .ToList();

        return new RecomendacionesCompraDto
        {
            Desde = inventario.Desde,
            Hasta = inventario.Hasta,
            Dias = dias,
            Area = filtro.Area,
            TotalProductos = inventario.TotalProductos,
            TotalSalidas = inventario.TotalSalidas,
            Productos = productos
        };
    }

    private static RecomendacionCompraDto Recomendacion(InventarioReporteFilaDto fila, int dias, IEnumerable<UsoRecetaDto> recetas)
    {
        var consumo = Math.Round(fila.Salidas / dias, 3);
        decimal? diasHastaMinimo = consumo > 0 ? Math.Round(Math.Max(0, fila.Stock - fila.StockMinimo) / consumo, 1) : null;

        var prioridad = fila.Stock <= fila.StockMinimo ? RecomendacionCompraDto.PrioridadUrgente
            : diasHastaMinimo <= RecomendacionesCompraDto.DiasAviso ? RecomendacionCompraDto.PrioridadPronto
            : RecomendacionCompraDto.PrioridadSuficiente;

        var objetivo = consumo > 0
            ? fila.StockMinimo + consumo * RecomendacionesCompraDto.DiasReposicion
            : fila.StockMinimo * 2;

        return new RecomendacionCompraDto
        {
            Producto = fila.Producto,
            Categoria = fila.Categoria,
            Area = fila.Area,
            Proveedor = fila.Proveedor,
            UnidadMedida = fila.UnidadMedida,
            Stock = fila.Stock,
            StockMinimo = fila.StockMinimo,
            Entradas = fila.Entradas,
            Salidas = fila.Salidas,
            ConsumoDiario = consumo,
            DiasCobertura = consumo > 0 ? Math.Round(fila.Stock / consumo, 1) : null,
            DiasHastaMinimo = diasHastaMinimo,
            CompraSugerida = prioridad == RecomendacionCompraDto.PrioridadSuficiente ? 0 : Math.Ceiling(Math.Max(0, objetivo - fila.Stock)),
            Prioridad = prioridad,
            Platos = recetas.Select(r => $"{r.Plato} ({r.CantidadUtilizada:0.###} por plato)").ToList()
        };
    }

    private static int Gravedad(string prioridad) => prioridad switch
    {
        RecomendacionCompraDto.PrioridadUrgente => 0,
        RecomendacionCompraDto.PrioridadPronto => 1,
        _ => 2
    };
}
