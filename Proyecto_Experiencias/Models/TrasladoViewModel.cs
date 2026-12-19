using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Proyecto_Experiencias.Models
{
    public class TrasladoViewModel
{
    [Required(ErrorMessage = "Elige un libro.")]
    public int? IdLibro { get; set; }

    [Required(ErrorMessage = "Elige la ubicación de destino.")]
    public int? IdUbicacionDestino { get; set; }

    [StringLength(200)]
    public string? Observacion { get; set; }
}
}