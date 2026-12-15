using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;

public interface IAnalizarPromocionesIaBL
{
    Task<AnalisisPromocionesIaDto> AnalizarAsync(FiltroReporte filtro, int idUsuario);
}
