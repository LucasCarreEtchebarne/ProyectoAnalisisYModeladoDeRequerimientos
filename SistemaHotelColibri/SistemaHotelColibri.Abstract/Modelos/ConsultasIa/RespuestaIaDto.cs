namespace SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

public class RespuestaIaDto
{
    public bool Exito { get; private init; }
    public string Texto { get; private init; } = string.Empty;
    public string MensajeError { get; private init; } = string.Empty;

    public static RespuestaIaDto Ok(string texto) => new() { Exito = true, Texto = texto };

    public static RespuestaIaDto Error(string mensaje) => new() { Exito = false, MensajeError = mensaje };
}
