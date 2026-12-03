using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Identidad;

namespace SistemaHotelColibri.DataAccess.Bitacoras;

public class ObtenerBitacoraPorIdDA : IObtenerBitacoraPorIdDA
{
    private readonly HotelColibriContext _contexto;
    private readonly IdentidadContext _identidad;

    public ObtenerBitacoraPorIdDA(HotelColibriContext contexto, IdentidadContext identidad)
    {
        _contexto = contexto;
        _identidad = identidad;
    }

    public async Task<BitacoraDto?> ObtenerPorIdAsync(long idBitacora)
    {
        var bitacora = await _contexto.Bitacora
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.IdBitacora == idBitacora);

        if (bitacora == null)
        {
            return null;
        }

        var nombre = await _identidad.Users.AsNoTracking()
            .Where(u => u.Id == bitacora.IdUsuario)
            .Select(u => u.NombreCompleto)
            .FirstOrDefaultAsync();

        return bitacora.ADto(nombre ?? string.Empty);
    }
}
