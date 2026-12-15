using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Usuarios;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Usuarios;
using SistemaHotelColibri.ViewModels.Comun;
using SistemaHotelColibri.ViewModels.Usuarios;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class UsuarioController : ControladorBase
{
    private const string TodosLosRoles = "Todos";

    private readonly IAgregarUsuarioBL _agregarBL;
    private readonly IObtenerUsuarioBL _obtenerBL;
    private readonly IObtenerUsuarioPorIdBL _obtenerPorIdBL;
    private readonly IEditarUsuarioBL _editarBL;
    private readonly IEliminarUsuarioBL _eliminarBL;
    private readonly IActivarUsuarioBL _activarBL;
    private readonly IBloquearUsuarioBL _bloquearBL;
    private readonly IRestablecerContrasenaUsuarioBL _restablecerBL;
    private readonly IObtenerRolBL _obtenerRolBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public UsuarioController(
        IAgregarUsuarioBL agregarBL,
        IObtenerUsuarioBL obtenerBL,
        IObtenerUsuarioPorIdBL obtenerPorIdBL,
        IEditarUsuarioBL editarBL,
        IEliminarUsuarioBL eliminarBL,
        IActivarUsuarioBL activarBL,
        IBloquearUsuarioBL bloquearBL,
        IRestablecerContrasenaUsuarioBL restablecerBL,
        IObtenerRolBL obtenerRolBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _bitacoraBL = bitacoraBL;
        _agregarBL = agregarBL;
        _obtenerBL = obtenerBL;
        _obtenerPorIdBL = obtenerPorIdBL;
        _editarBL = editarBL;
        _eliminarBL = eliminarBL;
        _activarBL = activarBL;
        _bloquearBL = bloquearBL;
        _restablecerBL = restablecerBL;
        _obtenerRolBL = obtenerRolBL;
    }

    private async Task CargarRolesAsync()
    {
        ViewBag.Roles = await _obtenerRolBL.ObtenerActivosAsync();
    }

    public async Task<IActionResult> Index(string? busqueda, string? estado, string? rol, int pagina = 1)
    {
        var estadoSeleccionado = estado ?? Estados.Usuario.Activo;
        var rolSeleccionado = rol ?? TodosLosRoles;

        var filtro = new FiltroUsuario
        {
            Busqueda = busqueda,
            Estado = estadoSeleccionado == FiltroListado.TodosLosEstados ? null : estadoSeleccionado,
            Rol = rolSeleccionado == TodosLosRoles ? null : rolSeleccionado,
            Pagina = pagina
        };

        var roles = (await _obtenerRolBL.ObtenerActivosAsync()).Select(r => r.Nombre);

        ViewBag.Busqueda = new BarraBusquedaViewModel
        {
            Busqueda = busqueda,
            Placeholder = "Nombre, usuario o correo",
            Filtros =
            [
                FiltroSeleccion.Crear("estado", "Estado",
                    Estados.Usuario.Filtro.Append(FiltroListado.TodosLosEstados), estadoSeleccionado),
                FiltroSeleccion.Crear("rol", "Rol", roles.Prepend(TodosLosRoles), rolSeleccionado)
            ]
        };

        async Task<int> Contar(string estadoContar) =>
            (await _obtenerBL.ObtenerAsync(new FiltroUsuario { Estado = estadoContar, TamanoPagina = 1 })).TotalRegistros;

        ViewBag.Resumen = new List<TarjetaResumenViewModel>
        {
            TarjetaEstado("Activos", await Contar(Estados.Usuario.Activo), "bi-person-check", "verde", Estados.Usuario.Activo, estadoSeleccionado, "pueden ingresar"),
            TarjetaEstado("Bloqueados", await Contar(Estados.Usuario.Bloqueado), "bi-lock-fill", "coral", Estados.Usuario.Bloqueado, estadoSeleccionado, "por intentos fallidos"),
            TarjetaEstado("Inactivos", await Contar(Estados.Usuario.Inactivo), "bi-person-dash", "gris", Estados.Usuario.Inactivo, estadoSeleccionado, "sin acceso")
        };

        ViewBag.IdUsuarioActual = IdUsuarioActual;
        return View(await _obtenerBL.ObtenerAsync(filtro));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var usuario = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (usuario == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.IdUsuarioActual = IdUsuarioActual;
        return View(usuario);
    }

    public async Task<IActionResult> Crear()
    {
        await CargarRolesAsync();
        return View(new UsuarioFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(UsuarioFormViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarRolesAsync();
            return View(modelo);
        }

        var nuevo = modelo.ADto();
        var resultado = await _agregarBL.AgregarAsync(nuevo, modelo.Contrasena!);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarRolesAsync();
            return View(modelo);
        }

        var detalle = UnirCambios(
            Dato("Nombre completo", nuevo.NombreCompleto),
            Dato("Usuario", nuevo.NombreUsuario),
            Dato("Correo", nuevo.CorreoElectronico),
            Dato("Rol", nuevo.Rol),
            Dato("Estado", nuevo.Estado));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Usuarios, AccionesBitacora.Crear,
            resultado.IdGenerado, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        if (usuario == null)
        {
            MensajeError(Mensajes.NoEncontrado);
            return RedirectToAction(nameof(Index));
        }

        if (usuario.Estado == Estados.Usuario.Inactivo)
        {
            MensajeError(Mensajes.UsuarioInactivoNoEditable);
            return RedirectToAction(nameof(Detalle), new { id });
        }

        await CargarRolesAsync();
        ViewBag.EsUsuarioActual = id == IdUsuarioActual;
        return View(UsuarioFormViewModel.DesdeDto(usuario));
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, UsuarioFormViewModel modelo)
    {
        modelo.IdUsuario = id;
        ModelState.Remove(nameof(UsuarioFormViewModel.Contrasena));
        ModelState.Remove(nameof(UsuarioFormViewModel.ConfirmarContrasena));

        if (!ModelState.IsValid)
        {
            await CargarRolesAsync();
            ViewBag.EsUsuarioActual = id == IdUsuarioActual;
            return View(modelo);
        }

        var anterior = await _obtenerPorIdBL.ObtenerPorIdAsync(id);
        var nuevo = modelo.ADto();
        var resultado = await _editarBL.EditarAsync(nuevo, IdUsuarioActual);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarRolesAsync();
            ViewBag.EsUsuarioActual = id == IdUsuarioActual;
            return View(modelo);
        }

        var detalle = anterior == null ? null : UnirCambios(
            Cambio("Nombre completo", anterior.NombreCompleto, nuevo.NombreCompleto),
            Cambio("Usuario", anterior.NombreUsuario, nuevo.NombreUsuario),
            Cambio("Correo", anterior.CorreoElectronico, nuevo.CorreoElectronico),
            Cambio("Rol", anterior.Rol, nuevo.Rol),
            Cambio("Estado", anterior.Estado, nuevo.Estado));
        await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.Usuarios, AccionesBitacora.Editar,
            id, resultado.Mensaje, detalle);
        MensajeExito(resultado.Mensaje);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        await MostrarResultadoAsync(await _eliminarBL.EliminarAsync(id, IdUsuarioActual), _bitacoraBL,
            ModulosBitacora.Usuarios, AccionesBitacora.Inactivar, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Activar(int id)
    {
        await MostrarResultadoAsync(await _activarBL.ActivarAsync(id), _bitacoraBL,
            ModulosBitacora.Usuarios, AccionesBitacora.Activar, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Bloquear(int id)
    {
        await MostrarResultadoAsync(await _bloquearBL.BloquearAsync(id, IdUsuarioActual), _bitacoraBL,
            ModulosBitacora.Usuarios, AccionesBitacora.Bloquear, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Desbloquear(int id)
    {
        await MostrarResultadoAsync(await _bloquearBL.DesbloquearAsync(id), _bitacoraBL,
            ModulosBitacora.Usuarios, AccionesBitacora.Desbloquear, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> RestablecerContrasena(int id)
    {
        await MostrarResultadoAsync(await _restablecerBL.RestablecerAsync(id), _bitacoraBL,
            ModulosBitacora.Usuarios, AccionesBitacora.Restablecer, id);
        return RedirectToAction(nameof(Detalle), new { id });
    }
}
