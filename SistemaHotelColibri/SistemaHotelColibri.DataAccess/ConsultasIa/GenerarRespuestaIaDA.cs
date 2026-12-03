using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public class GenerarRespuestaIaDA : IGenerarRespuestaIaDA
{
    private readonly AnthropicClient _cliente;
    private readonly ConfiguracionIa _configuracion;
    private readonly ILogger<GenerarRespuestaIaDA> _registro;

    public GenerarRespuestaIaDA(AnthropicClient cliente, IOptions<ConfiguracionIa> configuracion,
        ILogger<GenerarRespuestaIaDA> registro)
    {
        _cliente = cliente;
        _configuracion = configuracion.Value;
        _registro = registro;
    }

    public async Task<RespuestaIaDto> GenerarAsync(string instrucciones, string consulta)
    {
        try
        {
            var respuesta = await _cliente.Messages.Create(new MessageCreateParams
            {
                Model = _configuracion.Modelo,
                MaxTokens = _configuracion.MaxTokens,
                System = instrucciones,
                Messages = [new UserMessageParam { Content = consulta }]
            });

            if (respuesta.StopReason == "refusal")
            {
                _registro.LogWarning("La IA rechazó la consulta. Categoría: {Categoria}.", respuesta.StopDetails?.Category);
                return RespuestaIaDto.Error(Mensajes.IaConsultaRechazada);
            }

            var texto = string.Join("\n\n", respuesta.Content
                .Select(b => b.Value)
                .OfType<TextBlock>()
                .Select(t => t.Text)).Trim();

            return texto.Length == 0
                ? RespuestaIaDto.Error(Mensajes.IaSinRespuesta)
                : RespuestaIaDto.Ok(texto);
        }
        catch (AnthropicUnauthorizedException ex)
        {
            _registro.LogError(ex, "La clave de la API de IA no es válida.");
            return RespuestaIaDto.Error(Mensajes.IaNoConfigurada);
        }
        catch (AnthropicRateLimitException ex)
        {
            _registro.LogWarning(ex, "Se alcanzó el límite de consultas a la API de IA.");
            return RespuestaIaDto.Error(Mensajes.IaLimiteAlcanzado);
        }
        catch (Anthropic5xxException ex)
        {
            _registro.LogError(ex, "La API de IA respondió con un error del servidor.");
            return RespuestaIaDto.Error(Mensajes.IaNoDisponible);
        }
        catch (AnthropicIOException ex)
        {
            _registro.LogError(ex, "No se pudo conectar con la API de IA.");
            return RespuestaIaDto.Error(Mensajes.IaNoDisponible);
        }
        catch (AnthropicApiException ex) when (SinCreditos(ex))
        {
            _registro.LogError(ex, "La cuenta de la API de IA no tiene créditos.");
            return RespuestaIaDto.Error(Mensajes.IaSinCreditos);
        }
        catch (AnthropicApiException ex)
        {
            _registro.LogError(ex, "Error al consultar la API de IA.");
            return RespuestaIaDto.Error(Mensajes.IaError);
        }
    }

    private static bool SinCreditos(AnthropicApiException ex) =>
        ex.Message.Contains("credit balance", StringComparison.OrdinalIgnoreCase)
        || ex.Message.Contains("billing_error", StringComparison.OrdinalIgnoreCase);
}
