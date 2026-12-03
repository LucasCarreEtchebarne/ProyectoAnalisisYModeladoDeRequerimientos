using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.ViewModels.AsistenteIa;

public class AnalisisOcupacionViewModel
{
    public FiltroReporte Filtro { get; set; } = new();
    public ReporteOcupacionDto Actual { get; set; } = new();
    public ReporteOcupacionDto? Anterior { get; set; }
    public string? Analisis { get; set; }
    public DateTime? FechaAnalisis { get; set; }

    public static AnalisisOcupacionViewModel DesdeDto(FiltroReporte filtro, AnalisisOcupacionIaDto dto) => new()
    {
        Filtro = filtro,
        Actual = dto.Actual,
        Anterior = dto.Anterior,
        Analisis = dto.Analisis,
        FechaAnalisis = dto.FechaRealizada
    };
}
