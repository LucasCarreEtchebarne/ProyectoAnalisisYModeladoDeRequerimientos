using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;

public interface IObtenerConsultaIaBL
{
    Task<ResultadoPaginado<ConsultaIaDto>> ObtenerAsync(int idUsuario, FiltroListado filtro);
}
