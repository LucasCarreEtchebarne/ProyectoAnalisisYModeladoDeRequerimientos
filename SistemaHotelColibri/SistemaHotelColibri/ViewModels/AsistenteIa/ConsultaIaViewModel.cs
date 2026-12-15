using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;
using SistemaHotelColibri.ViewModels.Comun;

namespace SistemaHotelColibri.ViewModels.AsistenteIa;

public class ConsultaIaViewModel
{
    [Display(Name = "Pregunta")]
    [Required(ErrorMessage = Mensajes.IaPreguntaRequerida)]
    [StringLength(ConsultaLibreIaDto.LargoMaximoPregunta, ErrorMessage = Mensajes.IaPreguntaMuyLarga)]
    public string? Pregunta { get; set; }

    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }

    [BindNever]
    public FiltroReporte Filtro { get; set; } = new();

    [BindNever]
    public string? Respuesta { get; set; }

    [BindNever]
    public DateTime? FechaRespuesta { get; set; }

    [BindNever]
    public BarraBusquedaViewModel Busqueda { get; set; } = new();

    [BindNever]
    public ResultadoPaginado<ConsultaIaDto> Historial { get; set; } = new();
}
