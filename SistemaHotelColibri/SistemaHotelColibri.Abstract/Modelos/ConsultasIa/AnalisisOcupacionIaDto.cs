using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class AnalisisOcupacionIaDto : AnalisisIaDto
{
    public ReporteOcupacionDto Actual { get; set; } = new();
    public ReporteOcupacionDto Anterior { get; set; } = new();
}
