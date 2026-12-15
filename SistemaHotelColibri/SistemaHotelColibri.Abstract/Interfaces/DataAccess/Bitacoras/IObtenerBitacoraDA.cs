using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;

public interface IObtenerBitacoraDA
{
    Task<ResultadoPaginado<BitacoraDto>> ObtenerAsync(FiltroListado filtro);
}
