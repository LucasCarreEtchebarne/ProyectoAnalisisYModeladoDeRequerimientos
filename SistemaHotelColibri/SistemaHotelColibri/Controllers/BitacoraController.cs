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
    private readonly IObtenerBitacoraPorIdBL _obtenerPorIdBL;

    public BitacoraController(IObtenerBitacoraBL obtenerBL, IObtenerBitacoraPorIdBL obtenerPorIdBL)
    {
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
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

    public async Task<IActionResult> Detalle(long id)
    {
        var registro = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (registro == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        return View(registro);
    }
}
