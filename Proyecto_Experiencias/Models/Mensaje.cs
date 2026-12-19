using System;
using System.Collections.Generic;

namespace Proyecto_Experiencias.Models;

public partial class Mensaje
{
    public int IdMensaje { get; set; }

    public int IdEmisor { get; set; }

    public int IdReceptor { get; set; }

    public string Contenido { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public bool Leido { get; set; }

    public virtual Usuario? IdEmisorNavigation { get; set; } = null!;

    public virtual Usuario? IdReceptorNavigation { get; set; } = null!;
}
