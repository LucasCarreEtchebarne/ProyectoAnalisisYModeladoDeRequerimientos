using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;
using SistemaHotelColibri.DataAccess.Comun;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Identidad;

namespace SistemaHotelColibri.DataAccess.Bitacoras;

public class ObtenerBitacoraDA : IObtenerBitacoraDA
{
    private readonly HotelColibriContext _contexto;
    private readonly IdentidadContext _identidad;

    public ObtenerBitacoraDA(HotelColibriContext contexto, IdentidadContext identidad)
    {
        _contexto = contexto;
        _identidad = identidad;
    }

    public async Task<ResultadoPaginado<BitacoraDto>> ObtenerAsync(FiltroListado filtro)
    {
        var consulta = _contexto.Bitacora.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Categoria))
        {
            consulta = consulta.Where(b => b.Modulo == filtro.Categoria);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda;
            consulta = consulta.Where(b => b.AccionRealizada.Contains(texto)
                                        || (b.Descripcion != null && b.Descripcion.Contains(texto)));
        }

        var pagina = await consulta
            .OrderByDescending(b => b.FechaHora)
            .ThenByDescending(b => b.IdBitacora)
            .PaginarAsync(filtro.Pagina, filtro.TamanoPagina);

        var idsUsuarios = pagina.Elementos.Select(b => b.IdUsuario).Distinct().ToList();
        var nombres = await _identidad.Users.AsNoTracking()
            .Where(u => idsUsuarios.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.NombreCompleto);

        return pagina.Mapear(b => b.ADto(nombres.GetValueOrDefault(b.IdUsuario, string.Empty)));
    }
}
