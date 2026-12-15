using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Modelos.Menus;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Menus;

public class ObtenerRecetaDA : IObtenerRecetaDA
{
    private readonly HotelColibriContext _contexto;

    public ObtenerRecetaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<RecetaDto> ObtenerAsync(int idProductoMenu)
    {
        var ingredientes = await _contexto.RecetaProducto.AsNoTracking()
            .Where(r => r.IdProductoMenu == idProductoMenu)
            .OrderBy(r => r.IdProductoNavigation.NombreProducto)
            .Select(r => new IngredienteRecetaDto
            {
                IdProducto = r.IdProducto,
                NombreProducto = r.IdProductoNavigation.NombreProducto,
                UnidadMedida = r.IdProductoNavigation.UnidadMedida,
                CantidadUtilizada = r.CantidadUtilizada
            })
            .ToListAsync();

        return new RecetaDto { IdProductoMenu = idProductoMenu, Ingredientes = ingredientes };
    }
}
