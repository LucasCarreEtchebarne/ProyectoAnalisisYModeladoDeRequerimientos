namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public class ConfiguracionIa
{
    public const string Seccion = "IA";
    public const string VariableClave = "ANTHROPIC_API_KEY";

    public string Modelo { get; set; } = "claude-haiku-5-5";
    public int MaxTokens { get; set; } = 16000;
}
