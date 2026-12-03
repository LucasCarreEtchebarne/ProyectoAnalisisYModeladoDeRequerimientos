using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.Inventarios;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Inventarios;

public interface IObtenerMovimientosInventarioBL
{
    Task<ResultadoPaginado<MovimientoInventarioDto>> ObtenerAsync(FiltroListado filtro);
}
