using System;
using System.Collections.Generic;

namespace Proyecto_Experiencias.Models;

public partial class Ubicacion
{
    public int IdUbicacion { get; set; }

    public string Pasillo { get; set; } = null!;

    public string Estante { get; set; } = null!;

    public int Nivel { get; set; }

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();

    public virtual ICollection<Movimiento> MovimientoUbicacionDestinoNavigations { get; set; } = new List<Movimiento>();

    public virtual ICollection<Movimiento> MovimientoUbicacionOrigenNavigations { get; set; } = new List<Movimiento>();
}
