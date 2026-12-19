using System;
using System.Collections.Generic;

namespace Proyecto_Experiencias.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string ClaveHash { get; set; } = null!;

    public int IdRol { get; set; }

    public bool Activo { get; set; }

    public int IntentosFallidos { get; set; }

    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    public virtual Rol IdRolNavigation { get; set; } = null!;

    public virtual ICollection<Mensaje> MensajeIdEmisorNavigations { get; set; } = new List<Mensaje>();

    public virtual ICollection<Mensaje> MensajeIdReceptorNavigations { get; set; } = new List<Mensaje>();

    public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
