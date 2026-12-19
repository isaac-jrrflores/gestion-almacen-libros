using System;
using System.Collections.Generic;

namespace Proyecto_Experiencias.Models;

public partial class Movimiento
{
    public int IdMovimiento { get; set; }

    public int IdLibro { get; set; }

    public int? IdUsuario { get; set; }
    public string? UsuarioCorreo { get; set; }

    public int? UbicacionOrigen { get; set; }

    public int? UbicacionDestino { get; set; }

    public int Cantidad { get; set; }

    public DateTime Fecha { get; set; }

    public string? Observacion { get; set; }

    public virtual Libro? IdLibroNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioNavigation { get; set; } = null!;

    public virtual Ubicacion? UbicacionDestinoNavigation { get; set; }

    public virtual Ubicacion? UbicacionOrigenNavigation { get; set; }
}
