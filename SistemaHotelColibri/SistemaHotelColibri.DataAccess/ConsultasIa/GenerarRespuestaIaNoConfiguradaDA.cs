using Microsoft.Extensions.Logging;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public class GenerarRespuestaIaNoConfiguradaDA : IGenerarRespuestaIaDA
{
    private readonly ILogger<GenerarRespuestaIaNoConfiguradaDA> _registro;

    public GenerarRespuestaIaNoConfiguradaDA(ILogger<GenerarRespuestaIaNoConfiguradaDA> registro)
    {
        _registro = registro;
    }

    public Task<RespuestaIaDto> GenerarAsync(string instrucciones, string consulta)
    {
        _registro.LogWarning("Asistente de IA sin configurar: falta {Variable}.", ConfiguracionIa.VariableClave);
        return Task.FromResult(RespuestaIaDto.Error(Mensajes.IaNoConfigurada));
    }
}
