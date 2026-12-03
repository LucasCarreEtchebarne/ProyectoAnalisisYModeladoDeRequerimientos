using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;

public interface IObtenerUsoRecetasDA
{
    Task<List<UsoRecetaDto>> ObtenerAsync();
}
