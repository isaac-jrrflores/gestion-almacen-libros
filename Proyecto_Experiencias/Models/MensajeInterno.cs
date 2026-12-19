using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Experiencias.Models
{
    [Table("MensajeInterno")]
    public class MensajeInterno
    {
        [Key]
        public int IdMensaje { get; set; }
        public string DeCorreo { get; set; } = "";
        public string ParaCorreo { get; set; } = "";
        public string Asunto { get; set; } = "";
        public string Contenido { get; set; } = "";
        public DateTime Fecha { get; set; } = DateTime.Now;
        public bool Leido { get; set; }

        // Control de SLA (Anexo 04)
        public string EstadoOrden { get; set; } = "Pendiente"; // Pendiente, EnProceso, Derivada, Completada, Vencida
        public DateTime? FechaLimiteSLA { get; set; }
        public bool AlertaPreventivaEnviada { get; set; }
        public bool AlertaCriticaEnviada { get; set; }
    }
}