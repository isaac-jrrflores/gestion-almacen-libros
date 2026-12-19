using System;
using System.Collections.Generic;

namespace Proyecto_Experiencias.Models;

public partial class Libro
{
    public int IdLibro { get; set; }

    public string Codigo { get; set; } = null!;

    public string Titulo { get; set; } = null!;

    public string Autor { get; set; } = null!;

    public int IdCategoria { get; set; }

    public int? IdUbicacion { get; set; }

    public int Stock { get; set; }

    public string Estado { get; set; } = "Disponible";

    public virtual Categorium? IdCategoriaNavigation { get; set; }
    public virtual Ubicacion? IdUbicacionNavigation { get; set; }
    public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
