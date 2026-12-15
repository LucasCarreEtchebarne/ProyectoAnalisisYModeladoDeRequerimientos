using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class AnalisisPromocionesIaDto : AnalisisIaDto
{
    public DatosPromocionesDto Actual { get; set; } = new();
    public DatosPromocionesDto Anterior { get; set; } = new();
}

public class DatosPromocionesDto
{
    public ReporteOcupacionDto Ocupacion { get; set; } = new();
    public ReporteVentasDto Ventas { get; set; } = new();
}
