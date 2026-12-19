using System;
using System.Collections.Generic;

namespace Proyecto_Experiencias.Models;

public partial class Auditorium
{
    public int IdAuditoria { get; set; }

    public int? IdUsuario { get; set; }

    public string? UsuarioCorreo { get; set; }

    public string Accion { get; set; } = null!;

    public string? Detalle { get; set; }

    public DateTime Fecha { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
