using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Bitacoras;

public class RegistrarBitacoraDA : IRegistrarBitacoraDA
{
    private readonly HotelColibriContext _contexto;

    public RegistrarBitacoraDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task RegistrarAsync(BitacoraDto registro)
    {
        _contexto.Bitacora.Add(registro.AEntidad());
        await _contexto.SaveChangesAsync();
    }
}
