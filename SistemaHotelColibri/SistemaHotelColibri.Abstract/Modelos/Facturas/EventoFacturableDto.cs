using SistemaHotelColibri.Abstract.Comun;

namespace SistemaHotelColibri.Abstract.Modelos.Facturas;

public class EventoFacturableDto
{
    public int IdEvento { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string IdentificacionCliente { get; set; } = string.Empty;
    public string NombreEvento { get; set; } = string.Empty;
    public string NombreEspacio { get; set; } = string.Empty;
    public DateOnly FechaEvento { get; set; }
    public string EstadoEvento { get; set; } = string.Empty;
    public decimal MontoAcordado { get; set; }
    public bool YaFacturado { get; set; }

    public decimal MontoEvento => Facturacion.Redondear(MontoAcordado);
}
