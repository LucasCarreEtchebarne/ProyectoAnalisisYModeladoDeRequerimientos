using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public class ObtenerUsoRecetasDA : IObtenerUsoRecetasDA
{
    private readonly HotelColibriContext _contexto;

    public ObtenerUsoRecetasDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<UsoRecetaDto>> ObtenerAsync()
    {
        return await _contexto.RecetaProducto.AsNoTracking()
            .Where(r => r.IdProductoMenuNavigation.EstadoProductoMenu != Estados.ProductoMenu.Inactivo)
            .OrderBy(r => r.IdProductoMenuNavigation.NombreProducto)
            .Select(r => new UsoRecetaDto
            {
                IdProducto = r.IdProducto,
                Plato = r.IdProductoMenuNavigation.NombreProducto,
                CantidadUtilizada = r.CantidadUtilizada
            })
            .ToListAsync();
    }
}
