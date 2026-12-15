using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;

public interface IObtenerBitacoraPorIdBL
{
    Task<BitacoraDto?> ObtenerPorIdAsync(long idBitacora);
}
