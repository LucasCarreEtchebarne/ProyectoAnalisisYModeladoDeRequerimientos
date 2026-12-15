using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;

public interface IObtenerBitacoraBL
{
    Task<ResultadoPaginado<BitacoraDto>> ObtenerAsync(FiltroListado filtro);
}
