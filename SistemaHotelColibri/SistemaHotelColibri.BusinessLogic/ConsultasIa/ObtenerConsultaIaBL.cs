using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class ObtenerConsultaIaBL : IObtenerConsultaIaBL
{
    private readonly IObtenerConsultaIaDA _consultaDA;

    public ObtenerConsultaIaBL(IObtenerConsultaIaDA consultaDA)
    {
        _consultaDA = consultaDA;
    }

    public Task<ResultadoPaginado<ConsultaIaDto>> ObtenerAsync(int idUsuario, FiltroListado filtro) =>
        _consultaDA.ObtenerAsync(idUsuario, filtro);
}
