using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;

public interface IResponderConsultaIaBL
{
    Task<ConsultaLibreIaDto> ResponderAsync(string pregunta, FiltroReporte filtro, int idUsuario);
}
