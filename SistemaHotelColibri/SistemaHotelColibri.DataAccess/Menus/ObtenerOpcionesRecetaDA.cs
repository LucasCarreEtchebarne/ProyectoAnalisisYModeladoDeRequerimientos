using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Modelos.Menus;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Menus;

public class ObtenerOpcionesRecetaDA : IObtenerOpcionesRecetaDA
{
    private readonly HotelColibriContext _contexto;

    public ObtenerOpcionesRecetaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public Task<List<OpcionRecetaDto>> ObtenerPlatosAsync() =>
        _contexto.Menu.AsNoTracking()
            .Where(m => m.EstadoProductoMenu != Estados.ProductoMenu.Inactivo)
            .OrderBy(m => m.NombreProducto)
            .Select(m => new OpcionRecetaDto { Id = m.IdProductoMenu, Texto = m.NombreProducto, Categoria = m.CategoriaMenu })
            .ToListAsync();

    public Task<List<OpcionRecetaDto>> ObtenerIngredientesAsync() =>
        _contexto.Inventario.AsNoTracking()
            .Where(i => i.EstadoProducto == Estados.ProductoInventario.Activo)
            .OrderBy(i => i.IdCategoriaNavigation.NombreCategoria)
            .ThenBy(i => i.NombreProducto)
            .Select(i => new OpcionRecetaDto
            {
                Id = i.IdProducto,
                Texto = i.NombreProducto,
                Unidad = i.UnidadMedida,
                Categoria = i.IdCategoriaNavigation.NombreCategoria
            })
            .ToListAsync();
}
