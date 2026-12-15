using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Modelos.Menus;
using SistemaHotelColibri.DataAccess.Contexto;
using SistemaHotelColibri.DataAccess.Entidades;
using SistemaHotelColibri.DataAccess.Inventarios;

namespace SistemaHotelColibri.DataAccess.Menus;

public class GuardarRecetaDA : IGuardarRecetaDA
{
    private readonly HotelColibriContext _contexto;

    public GuardarRecetaDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task GuardarAsync(RecetaDto receta)
    {
        await using var transaccion = await _contexto.Database.BeginTransactionAsync();

        await _contexto.RecetaProducto
            .Where(r => r.IdProductoMenu == receta.IdProductoMenu)
            .ExecuteDeleteAsync();

        _contexto.RecetaProducto.AddRange(receta.Ingredientes.Select(i => new RecetaProducto
        {
            IdProductoMenu = receta.IdProductoMenu,
            IdProducto = i.IdProducto,
            CantidadUtilizada = i.CantidadUtilizada
        }));
        await _contexto.SaveChangesAsync();

        await ConsumoInventario.MarcarAgotadosAsync(_contexto, receta.Ingredientes.Select(i => i.IdProducto));
        await ConsumoInventario.RehabilitarPlatosAsync(_contexto);
        await transaccion.CommitAsync();
    }
}
