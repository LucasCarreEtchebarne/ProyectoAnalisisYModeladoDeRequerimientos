using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;

public interface IGenerarRespuestaIaDA
{
    Task<RespuestaIaDto> GenerarAsync(string instrucciones, string consulta);
}
