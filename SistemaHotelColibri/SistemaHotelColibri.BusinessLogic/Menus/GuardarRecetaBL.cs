using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.BusinessLogic.Menus;

public class GuardarRecetaBL : IGuardarRecetaBL
{
    private readonly IGuardarRecetaDA _guardarDA;
    private readonly IObtenerOpcionesRecetaDA _opcionesDA;

    public GuardarRecetaBL(IGuardarRecetaDA guardarDA, IObtenerOpcionesRecetaDA opcionesDA)
    {
        _guardarDA = guardarDA;
        _opcionesDA = opcionesDA;
    }

    public async Task<ResultadoOperacion> GuardarAsync(RecetaDto receta)
    {
        var error = ReglasReceta.Validar(receta);
        if (error != null)
        {
            return ResultadoOperacion.Error(error);
        }

        var platos = await _opcionesDA.ObtenerPlatosAsync();
        if (!platos.Any(p => p.Id == receta.IdProductoMenu))
        {
            return ResultadoOperacion.Error(Mensajes.RecetaProductoInvalido);
        }

        var ingredientes = await _opcionesDA.ObtenerIngredientesAsync();
        var idsValidos = ingredientes.Select(i => i.Id).ToHashSet();
        if (receta.Ingredientes.Any(i => !idsValidos.Contains(i.IdProducto)))
        {
            return ResultadoOperacion.Error(Mensajes.RecetaIngredienteInvalido);
        }

        try
        {
            await _guardarDA.GuardarAsync(receta);
            return ResultadoOperacion.Ok(Mensajes.RecetaGuardada);
        }
        catch (Exception)
        {
            return ResultadoOperacion.Error(Mensajes.ErrorGuardarReceta);
        }
    }
}
