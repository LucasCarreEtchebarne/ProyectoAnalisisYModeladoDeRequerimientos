using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;
using SistemaHotelColibri.ViewModels.AsistenteIa;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class AsistenteIaController : ControladorBase
{
    private readonly IObtenerReporteOcupacionBL _ocupacionBL;
    private readonly IObtenerReporteVentasBL _ventasBL;
    private readonly IObtenerReporteIngresosBL _ingresosBL;
    private readonly IAnalizarOcupacionIaBL _analizarOcupacionBL;
    private readonly IAnalizarVentasIaBL _analizarVentasBL;
    private readonly IObtenerRecomendacionesCompraBL _recomendacionesCompraBL;
    private readonly IAnalizarComprasIaBL _analizarComprasBL;
    private readonly IAnalizarFinancieroIaBL _analizarFinancieroBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public AsistenteIaController(
        IObtenerReporteOcupacionBL ocupacionBL,
        IObtenerReporteVentasBL ventasBL,
        IObtenerReporteIngresosBL ingresosBL,
        IAnalizarOcupacionIaBL analizarOcupacionBL,
        IAnalizarVentasIaBL analizarVentasBL,
        IObtenerRecomendacionesCompraBL recomendacionesCompraBL,
        IAnalizarComprasIaBL analizarComprasBL,
        IAnalizarFinancieroIaBL analizarFinancieroBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _ocupacionBL = ocupacionBL;
        _ventasBL = ventasBL;
        _ingresosBL = ingresosBL;
        _analizarOcupacionBL = analizarOcupacionBL;
        _analizarVentasBL = analizarVentasBL;
        _recomendacionesCompraBL = recomendacionesCompraBL;
        _analizarComprasBL = analizarComprasBL;
        _analizarFinancieroBL = analizarFinancieroBL;
        _bitacoraBL = bitacoraBL;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Ocupacion(DateOnly? desde, DateOnly? hasta, string? tipoHabitacion)
    {
        var filtro = Filtro(desde, hasta, tipoHabitacion);
        var actual = await _ocupacionBL.ObtenerAsync(filtro);
        return View(new AnalisisIaViewModel<ReporteOcupacionDto> { Filtro = filtro, Actual = actual });
    }

    [HttpPost]
    [ActionName(nameof(Ocupacion))]
    public async Task<IActionResult> AnalizarOcupacion(DateOnly? desde, DateOnly? hasta, string? tipoHabitacion)
    {
        var filtro = Filtro(desde, hasta, tipoHabitacion);
        var resultado = await _analizarOcupacionBL.AnalizarAsync(filtro, IdUsuarioActual);
        await RegistrarResultadoAsync(resultado);
        return View(nameof(Ocupacion), AnalisisIaViewModel<ReporteOcupacionDto>.DesdeDto(filtro, resultado, resultado.Actual, resultado.Anterior));
    }

    [HttpGet]
    public async Task<IActionResult> Ventas(DateOnly? desde, DateOnly? hasta)
    {
        var filtro = Filtro(desde, hasta);
        var actual = await _ventasBL.ObtenerAsync(filtro);
        return View(new AnalisisIaViewModel<ReporteVentasDto> { Filtro = filtro, Actual = actual });
    }

    [HttpPost]
    [ActionName(nameof(Ventas))]
    public async Task<IActionResult> AnalizarVentas(DateOnly? desde, DateOnly? hasta)
    {
        var filtro = Filtro(desde, hasta);
        var resultado = await _analizarVentasBL.AnalizarAsync(filtro, IdUsuarioActual);
        await RegistrarResultadoAsync(resultado);
        return View(nameof(Ventas), AnalisisIaViewModel<ReporteVentasDto>.DesdeDto(filtro, resultado, resultado.Actual, resultado.Anterior));
    }

    [HttpGet]
    public async Task<IActionResult> Compras(DateOnly? desde, DateOnly? hasta, string? area)
    {
        var filtro = FiltroCompras(desde, hasta, area);
        var actual = await _recomendacionesCompraBL.ObtenerAsync(filtro);
        return View(new AnalisisIaViewModel<RecomendacionesCompraDto> { Filtro = filtro, Actual = actual });
    }

    [HttpPost]
    [ActionName(nameof(Compras))]
    public async Task<IActionResult> AnalizarCompras(DateOnly? desde, DateOnly? hasta, string? area)
    {
        var filtro = FiltroCompras(desde, hasta, area);
        var resultado = await _analizarComprasBL.AnalizarAsync(filtro, IdUsuarioActual);
        await RegistrarResultadoAsync(resultado);
        return View(nameof(Compras), AnalisisIaViewModel<RecomendacionesCompraDto>.DesdeDto(filtro, resultado, resultado.Recomendaciones));
    }

    [HttpGet]
    public async Task<IActionResult> Financiero(DateOnly? desde, DateOnly? hasta)
    {
        var filtro = Filtro(desde, hasta);
        var actual = await _ingresosBL.ObtenerAsync(filtro);
        return View(new AnalisisIaViewModel<ReporteIngresosDto> { Filtro = filtro, Actual = actual });
    }

    [HttpPost]
    [ActionName(nameof(Financiero))]
    public async Task<IActionResult> AnalizarFinanciero(DateOnly? desde, DateOnly? hasta)
    {
        var filtro = Filtro(desde, hasta);
        var resultado = await _analizarFinancieroBL.AnalizarAsync(filtro, IdUsuarioActual);
        await RegistrarResultadoAsync(resultado);
        return View(nameof(Financiero), AnalisisIaViewModel<ReporteIngresosDto>.DesdeDto(filtro, resultado, resultado.Actual, resultado.Anterior));
    }

    private async Task RegistrarResultadoAsync(AnalisisIaDto resultado)
    {
        if (resultado.Exito)
        {
            await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.AsistenteIa, AccionesBitacora.AnalizarIa,
                resultado.IdConsultaIa, resultado.Descripcion);
        }
        else
        {
            MensajeError(resultado.Mensaje);
        }
    }

    private static FiltroReporte Filtro(DateOnly? desde, DateOnly? hasta, string? tipoHabitacion = null)
    {
        var hoy = HoraCostaRica.Hoy;
        var inicioMes = new DateOnly(hoy.Year, hoy.Month, 1);
        return new FiltroReporte
        {
            Desde = desde ?? inicioMes,
            Hasta = hasta ?? inicioMes.AddMonths(1).AddDays(-1),
            TipoHabitacion = tipoHabitacion
        };
    }

    private static FiltroReporte FiltroCompras(DateOnly? desde, DateOnly? hasta, string? area)
    {
        var hoy = HoraCostaRica.Hoy;
        return new FiltroReporte
        {
            Desde = desde ?? hoy.AddDays(-29),
            Hasta = hasta ?? hoy,
            Area = area
        };
    }
}
