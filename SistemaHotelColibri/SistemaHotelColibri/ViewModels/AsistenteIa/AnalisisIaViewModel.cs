using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.ViewModels.AsistenteIa;

public class AnalisisIaViewModel<TReporte> where TReporte : class, new()
{
    public FiltroReporte Filtro { get; set; } = new();
    public TReporte Actual { get; set; } = new();
    public TReporte? Anterior { get; set; }
    public string? Analisis { get; set; }
    public DateTime? FechaAnalisis { get; set; }

    public static AnalisisIaViewModel<TReporte> DesdeDto(FiltroReporte filtro, AnalisisIaDto dto, TReporte actual, TReporte? anterior = null) => new()
    {
        Filtro = filtro,
        Actual = actual,
        Anterior = anterior,
        Analisis = dto.Analisis,
        FechaAnalisis = dto.FechaRealizada
    };
}

public record TarjetaAnalisisViewModel(
    string Accion,
    FiltroReporte Filtro,
    string? Analisis,
    DateTime? FechaAnalisis,
    DateOnly? AnteriorDesde,
    DateOnly? AnteriorHasta,
    bool Habilitado,
    string TextoAyuda,
    string TextoSinDatos);
