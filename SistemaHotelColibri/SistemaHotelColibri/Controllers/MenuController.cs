using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.ViewModels.Comun;
using SistemaHotelColibri.ViewModels.Menus;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.AccesoMenu)]
public class MenuController : ControladorBase
{
    private readonly IAgregarMenuBL _agregarBL;
    private readonly IObtenerMenuBL _obtenerBL;
    private readonly IObtenerMenuPorIdBL _obtenerPorIdBL;
    private readonly IEditarMenuBL _editarBL;
    private readonly IEliminarMenuBL _eliminarBL;
    private readonly IObtenerRecetaBL _obtenerRecetaBL;
    private readonly IObtenerOpcionesRecetaBL _opcionesRecetaBL;
    private readonly IGuardarRecetaBL _guardarRecetaBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public MenuController(
        IAgregarMenuBL agregarBL,
        IObtenerMenuBL obtenerBL,
        IObtenerMenuPorIdBL obtenerPorIdBL,
        IEditarMenuBL editarBL,
        IEliminarMenuBL eliminarBL,
        IObtenerRecetaBL obtenerRecetaBL,
        IObtenerOpcionesRecetaBL opcionesRecetaBL,
        IGuardarRecetaBL guardarRecetaBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _obtenerRecetaBL = obtenerRecetaBL;
        _opcionesRecetaBL = opcionesRecetaBL;
        _guardarRecetaBL = guardarRecetaBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _eliminarBL = eliminarBL;
    }

    private void CargarCatalogos()
    {
        ViewBag.Categorias = Catalogos.CategoriasMenu;
        ViewBag.Estados = Estados.ProductoMenu.Todos;
    }

    private bool EsAdministrador => User.IsInRole(Roles.Administrador);

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Receta(int? id)
    {
        var modelo = new RecetaFormViewModel { IdProductoMenu = id ?? 0 };
        if (id.HasValue)
        {
            var receta = await _obtenerRecetaBL.ObtenerAsync(id.Value);
            modelo.Ingredientes = receta.Ingredientes
                .Select(i => new IngredienteFormViewModel { IdProducto = i.IdProducto, CantidadUtilizada = i.CantidadUtilizada })
                .ToList();
        }

        await CargarRecetaAsync();
        return View(modelo);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Receta(RecetaFormViewModel modelo)
    {
        var resultado = await _guardarRecetaBL.GuardarAsync(modelo.ADto());
        if (resultado.Exito)
        {
            await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Menu, AccionesBitacora.Editar,
                modelo.IdProductoMenu, resultado.Mensaje);
            MensajeExito(resultado.Mensaje);
            return RedirectToAction(nameof(Detalle), new { id = modelo.IdProductoMenu });
        }

        ModelState.AddModelError(string.Empty, resultado.Mensaje);
        await CargarRecetaAsync();
        return View(modelo);
    }

    private async Task CargarRecetaAsync()
    {
        ViewBag.Platos = await _opcionesRecetaBL.ObtenerPlatosAsync();
        ViewBag.Ingredientes = await _opcionesRecetaBL.ObtenerIngredientesAsync();
    }

    public async Task<IActionResult> Index(string? busqueda, string? estado, string? categoria, int pagina = 1)
    {
        var estadoSeleccionado = estado ?? FiltroListado.TodosLosEstados;
        var categoriaSeleccionada = categoria ?? FiltroListado.TodosLosEstados;

        var filtro = new FiltroListado
        {
            Busqueda = busqueda,
            Estado = estadoSeleccionado == FiltroListado.TodosLosEstados ? null : estadoSeleccionado,
            Categoria = categoriaSeleccionada == FiltroListado.TodosLosEstados ? null : categoriaSeleccionada,
            Pagina = pagina
        };

        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Nombre, categoría o descripción",
            Filtros =
            [
                FiltroSeleccion.Crear("categoria", "Categoría",
                    Catalogos.CategoriasMenu.Append(FiltroListado.TodosLosEstados), categoriaSeleccionada),
                FiltroSeleccion.Crear("estado", "Estado",
                    Estados.ProductoMenu.Todos.Append(FiltroListado.TodosLosEstados), estadoSeleccionado)
            ]
        };
        ViewBag.EsAdministrador = EsAdministrador;
        async Task<int> Contar(string estadoContar) =>
            (await _obtenerBL.ObtenerAsync(new FiltroListado { Estado = estadoContar, TamanoPagina = 1 })).TotalRegistros;

        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Disponibles", await Contar(Estados.ProductoMenu.Disponible), "bi-check2-circle", "verde", Estados.ProductoMenu.Disponible, estadoSeleccionado, "productos a la venta"),
            TarjetaEstado("Agotados", await Contar(Estados.ProductoMenu.Agotado), "bi-x-octagon", "coral", Estados.ProductoMenu.Agotado, estadoSeleccionado, "sin existencias"),
            TarjetaEstado("Inactivos", await Contar(Estados.ProductoMenu.Inactivo), "bi-archive", "gris", Estados.ProductoMenu.Inactivo, estadoSeleccionado, "fuera del menú")
        };

        return View(await _obtenerBL.ObtenerAsync(filtro));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var producto = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (producto == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.EsAdministrador = EsAdministrador;
        return View(producto);
    }

    [Authorize(Roles = Roles.Administrador)]
    public IActionResult Crear()
    {
        CargarCatalogos();
        return View(new MenuFormViewModel());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Crear(MenuFormViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            CargarCatalogos();
            return View(modelo);
        }

        var resultado = await _agregarBL.AgregarAsync(modelo.ADto());
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            CargarCatalogos();
            return View(modelo);
        }

        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Menu, AccionesBitacora.Crear,
            resultado.IdGenerado, resultado.Mensaje);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Editar(int id)
    {
        var producto = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (producto == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        CargarCatalogos();
        return View(MenuFormViewModel.DesdeDto(producto));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Editar(int id, MenuFormViewModel modelo)
    {
        modelo.IdProductoMenu = id;

        if (!ModelState.IsValid)
        {
            CargarCatalogos();
            return View(modelo);
        }

        var resultado = await _editarBL.EditarAsync(modelo.ADto());
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            CargarCatalogos();
            return View(modelo);
        }

        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Menu, AccionesBitacora.Editar,
            id, resultado.Mensaje);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await MostrarResultadoAsync(await _eliminarBL.EliminarAsync(id), _bitacoraBL,
            ModulosBitacora.Menu, AccionesBitacora.Inactivar, id);
        return RedirectToAction(nameof(Index));
    }
}
