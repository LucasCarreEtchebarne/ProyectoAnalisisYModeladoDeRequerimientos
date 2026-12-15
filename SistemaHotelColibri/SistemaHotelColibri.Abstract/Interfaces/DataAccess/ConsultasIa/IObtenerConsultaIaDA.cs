using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;

public interface IObtenerConsultaIaDA
{
    Task<ResultadoPaginado<ConsultaIaDto>> ObtenerAsync(int idUsuario, FiltroListado filtro);
}
