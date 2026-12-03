namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class AnalisisComprasIaDto : AnalisisIaDto
{
    public RecomendacionesCompraDto Recomendaciones { get; set; } = new();
}
