using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Modelos.Reportes;
using SistemaHotelColibri.ViewModels.AsistenteIa;

namespace SistemaHotelColibri.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class AsistenteIaController : ControladorBase
{
    private readonly IObtenerReporteOcupacionBL _ocupacionBL;
    private readonly IAnalizarOcupacionIaBL _analizarOcupacionBL;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public AsistenteIaController(
        IObtenerReporteOcupacionBL ocupacionBL,
        IAnalizarOcupacionIaBL analizarOcupacionBL,
        IRegistrarBitacoraBL bitacoraBL)
    {
        _ocupacionBL = ocupacionBL;
        _analizarOcupacionBL = analizarOcupacionBL;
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
        return View(new AnalisisOcupacionViewModel { Filtro = filtro, Actual = actual });
    }

    [HttpPost]
    [ActionName(nameof(Ocupacion))]
    public async Task<IActionResult> AnalizarOcupacion(DateOnly? desde, DateOnly? hasta, string? tipoHabitacion)
    {
        var filtro = Filtro(desde, hasta, tipoHabitacion);
        var resultado = await _analizarOcupacionBL.AnalizarAsync(filtro, IdUsuarioActual);

        if (resultado.Exito)
        {
            await _bitacoraBL.RegistrarAsync(IdUsuarioActual, ModulosBitacora.AsistenteIa, AccionesBitacora.AnalizarIa,
                resultado.IdConsultaIa, resultado.Descripcion);
        }
        else
        {
            MensajeError(resultado.Mensaje);
        }

        return View(nameof(Ocupacion), AnalisisOcupacionViewModel.DesdeDto(filtro, resultado));
    }

    private static FiltroReporte Filtro(DateOnly? desde, DateOnly? hasta, string? tipoHabitacion)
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
}
