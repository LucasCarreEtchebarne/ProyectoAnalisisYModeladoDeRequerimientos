using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.BusinessLogic.Bitacoras;

public class ObtenerBitacoraPorIdBL : IObtenerBitacoraPorIdBL
{
    private readonly IObtenerBitacoraPorIdDA _obtenerPorIdDA;

    public ObtenerBitacoraPorIdBL(IObtenerBitacoraPorIdDA obtenerPorIdDA)
    {
        _obtenerPorIdDA = obtenerPorIdDA;
    }

    public Task<BitacoraDto?> ObtenerPorIdAsync(long idBitacora) => _obtenerPorIdDA.ObtenerPorIdAsync(idBitacora);
}
