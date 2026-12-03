using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;

public interface IObtenerRecomendacionesCompraBL
{
    Task<RecomendacionesCompraDto> ObtenerAsync(FiltroReporte filtro);
}
