using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;

public interface IRegistrarConsultaIaDA
{
    Task<int> RegistrarAsync(ConsultaIaDto consulta);
}
