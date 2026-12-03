namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class ConsultaLibreIaDto : AnalisisIaDto
{
    public const int LargoMaximoPregunta = 500;

    public DateOnly Desde { get; set; }
    public DateOnly Hasta { get; set; }
}
