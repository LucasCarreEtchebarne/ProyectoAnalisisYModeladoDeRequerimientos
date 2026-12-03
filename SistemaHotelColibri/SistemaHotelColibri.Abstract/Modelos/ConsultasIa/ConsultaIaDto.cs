namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class ConsultaIaDto
{
    public int IdConsultaIa { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string ConsultaIngresada { get; set; } = string.Empty;
    public string? RespuestaGenerada { get; set; }
    public DateTime FechaRealizada { get; set; }
}
