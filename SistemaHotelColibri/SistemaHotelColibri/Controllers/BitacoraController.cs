using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.ViewModels.Comun;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class BitacoraController : ControladorBase
{
    private readonly IObtenerBitacoraBL _obtenerBL;

    public BitacoraController(IObtenerBitacoraBL obtenerBL)
    {
        _obtenerBL = obtenerBL;
    }

    public async Task<IActionResult> Index(string? busqueda, string? modulo, int pagina = 1)
    {
        var moduloSeleccionado = modulo ?? FiltroListado.TodosLosEstados;

        var filtro = new FiltroListado
        {
            Busqueda = busqueda,
            Categoria = moduloSeleccionado == FiltroListado.TodosLosEstados ? null : moduloSeleccionado,
            Pagina = pagina
        };

        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Acción o descripción",
            Filtros =
            [
                FiltroSeleccion.Crear("modulo", "Módulo",
                    ModulosBitacora.Todos.Append(FiltroListado.TodosLosEstados), moduloSeleccionado)
            ]
        };

        return View(await _obtenerBL.ObtenerAsync(filtro));
    }
}
