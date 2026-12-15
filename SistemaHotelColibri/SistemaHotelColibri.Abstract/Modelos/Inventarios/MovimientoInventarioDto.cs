namespace SistemaHotelColibri.Abstract.Modelos.Inventarios;

public class MovimientoInventarioDto
{
    public long IdMovimiento { get; set; }
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public int? IdPedido { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal StockResultante { get; set; }
    public DateTime FechaHora { get; set; }
    public string? Motivo { get; set; }
}
