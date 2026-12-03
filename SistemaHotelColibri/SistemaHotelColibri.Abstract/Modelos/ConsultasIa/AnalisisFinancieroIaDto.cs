using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class AnalisisFinancieroIaDto : AnalisisIaDto
{
    public ReporteIngresosDto Actual { get; set; } = new();
    public ReporteIngresosDto Anterior { get; set; } = new();
}
