namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class RecomendacionesCompraDto
{
    public const int DiasReposicion = 14;
    public const int DiasAviso = 7;

    public DateOnly Desde { get; set; }
    public DateOnly Hasta { get; set; }
    public int Dias { get; set; }
    public string? Area { get; set; }
    public int TotalProductos { get; set; }
    public int Urgentes => Productos.Count(p => p.Prioridad == RecomendacionCompraDto.PrioridadUrgente);
    public int Pronto => Productos.Count(p => p.Prioridad == RecomendacionCompraDto.PrioridadPronto);
    public int PorComprar => Productos.Count(p => p.CompraSugerida > 0);
    public decimal TotalSalidas { get; set; }

    public List<RecomendacionCompraDto> Productos { get; set; } = [];
}

public class RecomendacionCompraDto
{
    public const string PrioridadUrgente = "Urgente";
    public const string PrioridadPronto = "Pronto";
    public const string PrioridadSuficiente = "Suficiente";

    public string Producto { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string? Proveedor { get; set; }
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal Entradas { get; set; }
    public decimal Salidas { get; set; }
    public decimal ConsumoDiario { get; set; }
    public decimal? DiasCobertura { get; set; }
    public decimal? DiasHastaMinimo { get; set; }
    public decimal CompraSugerida { get; set; }
    public string Prioridad { get; set; } = string.Empty;
    public List<string> Platos { get; set; } = [];
}

public class UsoRecetaDto
{
    public int IdProducto { get; set; }
    public string Plato { get; set; } = string.Empty;
    public decimal CantidadUtilizada { get; set; }
}
