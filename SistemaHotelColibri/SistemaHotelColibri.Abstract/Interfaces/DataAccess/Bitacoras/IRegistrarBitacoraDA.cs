using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;

public interface IRegistrarBitacoraDA
{
    Task RegistrarAsync(BitacoraDto registro);
}
