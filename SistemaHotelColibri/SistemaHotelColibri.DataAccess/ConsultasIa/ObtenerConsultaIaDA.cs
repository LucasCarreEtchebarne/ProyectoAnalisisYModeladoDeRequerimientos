using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.DataAccess.Comun;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Identidad;

namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public class ObtenerConsultaIaDA : IObtenerConsultaIaDA
{
    private readonly HotelColibriContext _contexto;
    private readonly IdentidadContext _identidad;

    public ObtenerConsultaIaDA(HotelColibriContext contexto, IdentidadContext identidad)
    {
        _contexto = contexto;
        _identidad = identidad;
    }

    public async Task<ResultadoPaginado<ConsultaIaDto>> ObtenerAsync(int idUsuario, FiltroListado filtro)
    {
        var consulta = _contexto.ConsultaIa.AsNoTracking().Where(c => c.IdUsuario == idUsuario);

        if (!string.IsNullOrWhiteSpace(filtro.Busqueda))
        {
            var texto = filtro.Busqueda;
            consulta = consulta.Where(c => c.ConsultaIngresada.Contains(texto)
                                        || (c.RespuestaGenerada != null && c.RespuestaGenerada.Contains(texto)));
        }

        var pagina = await consulta
            .OrderByDescending(c => c.FechaRealizada)
            .ThenByDescending(c => c.IdConsultaIa)
            .PaginarAsync(filtro.Pagina, filtro.TamanoPagina);

        var nombreUsuario = await _identidad.Users.AsNoTracking()
            .Where(u => u.Id == idUsuario)
            .Select(u => u.NombreCompleto)
            .FirstOrDefaultAsync() ?? string.Empty;

        return pagina.Mapear(c => c.ADto(nombreUsuario));
    }
}
