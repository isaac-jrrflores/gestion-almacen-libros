using System.ComponentModel.DataAnnotations;

namespace Proyecto_Experiencias.Models
{
    public class NuevoMensajeViewModel
    {
        [Required(ErrorMessage = "Elige un destinatario.")]
        public string ParaCorreo { get; set; } = "";

        [Required(ErrorMessage = "Escribe un asunto.")]
        [StringLength(100)]
        public string Asunto { get; set; } = "";

        [Required(ErrorMessage = "Escribe el mensaje.")]
        [StringLength(1000)]
        public string Contenido { get; set; } = "";
    }
}