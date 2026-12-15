using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;

public interface IObtenerBitacoraPorIdDA
{
    Task<BitacoraDto?> ObtenerPorIdAsync(long idBitacora);
}
