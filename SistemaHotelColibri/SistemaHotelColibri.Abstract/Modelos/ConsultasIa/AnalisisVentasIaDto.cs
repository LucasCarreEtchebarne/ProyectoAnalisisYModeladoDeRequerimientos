using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class AnalisisVentasIaDto : AnalisisIaDto
{
    public ReporteVentasDto Actual { get; set; } = new();
    public ReporteVentasDto Anterior { get; set; } = new();
}
