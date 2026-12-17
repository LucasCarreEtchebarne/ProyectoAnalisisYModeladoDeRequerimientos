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
        var anterior = modelo.IdProductoMenu > 0 ? await _obtenerRecetaBL.ObtenerAsync(modelo.IdProductoMenu) : null;
        var resultado = await _guardarRecetaBL.GuardarAsync(modelo.ADto());
        if (resultado.Exito)
        {
            var nueva = await _obtenerRecetaBL.ObtenerAsync(modelo.IdProductoMenu);
            var anteriores = anterior?.Ingredientes ?? [];
            var lineas = new List<string?>();
            foreach (var i in nueva.Ingredientes)
            {
                var previo = anteriores.FirstOrDefault(a => a.IdProducto == i.IdProducto);
                lineas.Add(previo == null
                    ? $"Ingrediente agregado: {i.NombreProducto} {Formato.Cantidad(i.CantidadUtilizada)} {i.UnidadMedida}"
                    : Cambio($"Cantidad de {i.NombreProducto} ({i.UnidadMedida})",
                        Formato.Cantidad(previo.CantidadUtilizada), Formato.Cantidad(i.CantidadUtilizada)));
            }
            foreach (var a in anteriores.Where(a => nueva.Ingredientes.All(i => i.IdProducto != a.IdProducto)))
            {
                lineas.Add($"Ingrediente quitado: {a.NombreProducto}");
            }

            var accion = anteriores.Count == 0 ? AccionesBitacora.Crear : AccionesBitacora.Editar;
            var plato = await _obtenerPorIdBL.ObtenerPorIdAsync(modelo.IdProductoMenu);
            var nombrePlato = plato?.NombreProducto ?? Codigos.Menu(modelo.IdProductoMenu);
            var descripcion = anteriores.Count == 0
                ? $"La receta de «{nombrePlato}» se creó correctamente."
                : $"La receta de «{nombrePlato}» se modificó correctamente.";
            await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Menu, accion,
                modelo.IdProductoMenu, descripcion, UnirCambios(lineas.ToArray()));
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

        var nuevo = modelo.ADto();
        var resultado = await _agregarBL.AgregarAsync(nuevo);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            CargarCatalogos();
            return View(modelo);
        }

        var detalle = UnirCambios(
            Dato("Nombre", nuevo.NombreProducto),
            Dato("Categoría", nuevo.CategoriaMenu),
            Dato("Precio", nuevo.Precio),
            Dato("Estado", nuevo.EstadoProductoMenu),
            Dato("Descripción", nuevo.Descripcion));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Menu, AccionesBitacora.Crear,
            resultado.IdGenerado, resultado.Mensaje, detalle);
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

        var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        var nuevo = modelo.ADto();
        var resultado = await _editarBL.EditarAsync(nuevo);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            CargarCatalogos();
            return View(modelo);
        }

        var detalle = anterior == null ? null : UnirCambios(
            Cambio("Nombre", anterior.NombreProducto, nuevo.NombreProducto),
            Cambio("Categoría", anterior.CategoriaMenu, nuevo.CategoriaMenu),
            Cambio("Precio", anterior.Precio, nuevo.Precio),
            Cambio("Estado", anterior.EstadoProductoMenu, nuevo.EstadoProductoMenu),
            Cambio("Descripción", anterior.Descripcion, nuevo.Descripcion));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Menu, AccionesBitacora.Editar,
            id, resultado.Mensaje, detalle);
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
