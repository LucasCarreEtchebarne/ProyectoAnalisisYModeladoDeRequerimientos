using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public class RegistrarConsultaIaDA : IRegistrarConsultaIaDA
{
    private readonly HotelColibriContext _contexto;

    public RegistrarConsultaIaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<int> RegistrarAsync(ConsultaIaDto consulta)
    {
        var entidad = consulta.AEntidad();
        _contexto.ConsultaIa.Add(entidad);
        await _contexto.SaveChangesAsync();
        return entidad.IdConsultaIa;
    }
}
