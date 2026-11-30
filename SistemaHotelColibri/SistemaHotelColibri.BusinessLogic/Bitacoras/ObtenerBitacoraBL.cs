using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.BusinessLogic.Bitacoras;

public class ObtenerBitacoraBL : IObtenerBitacoraBL
{
    private readonly IObtenerBitacoraDA _obtenerDA;

    public ObtenerBitacoraBL(IObtenerBitacoraDA obtenerDA)
    {
        _obtenerDA = obtenerDA;
    }

    public Task<ResultadoPaginado<BitacoraDto>> ObtenerAsync(FiltroListado filtro)
    {
        filtro.Busqueda = string.IsNullOrWhiteSpace(filtro.Busqueda) ? null : filtro.Busqueda.Trim();
        return _obtenerDA.ObtenerAsync(filtro);
    }
}
