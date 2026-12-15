namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class AnalisisIaDto
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string? Consulta { get; set; }
    public string? Analisis { get; set; }
    public int IdConsultaIa { get; set; }
    public DateTime? FechaRealizada { get; set; }
}
