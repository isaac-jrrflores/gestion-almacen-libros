using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Proyecto_Experiencias.Models;

public partial class AlmacenLibrosContext : DbContext
{
    public AlmacenLibrosContext()
    {
    }

    public AlmacenLibrosContext(DbContextOptions<AlmacenLibrosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auditorium> Auditoria { get; set; }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<Libro> Libros { get; set; }

    public virtual DbSet<Mensaje> Mensajes { get; set; }

    public virtual DbSet<Movimiento> Movimientos { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Ubicacion> Ubicacions { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }
    public virtual DbSet<MensajeInterno> MensajesInternos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasKey(e => e.IdAuditoria).HasName("PK__Auditori__7FD13FA0D6146715");

            entity.Property(e => e.Accion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Detalle)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Auditoria)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__Auditoria__IdUsu__412EB0B6");
        });

        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__A3C02A10D6EF1817");

            entity.HasIndex(e => e.Nombre, "UQ__Categori__75E3EFCFE20E6C70").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(e => e.IdLibro).HasName("PK__Libro__3E0B49ADC709D979");

            entity.ToTable("Libro");

            entity.HasIndex(e => e.Codigo, "UQ__Libro__06370DACE31622A3").IsUnique();

            entity.Property(e => e.Autor)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Disponible");
            entity.Property(e => e.Titulo)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Libros)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Libro__IdCategor__33D4B598");

            entity.HasOne(d => d.IdUbicacionNavigation).WithMany(p => p.Libros)
                .HasForeignKey(d => d.IdUbicacion)
                .HasConstraintName("FK__Libro__IdUbicaci__34C8D9D1");
        });

        modelBuilder.Entity<Mensaje>(entity =>
        {
            entity.HasKey(e => e.IdMensaje).HasName("PK__Mensaje__E4D2A47FA8810809");

            entity.ToTable("Mensaje");

            entity.Property(e => e.Contenido)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdEmisorNavigation).WithMany(p => p.MensajeIdEmisorNavigations)
                .HasForeignKey(d => d.IdEmisor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Mensaje__IdEmiso__44FF419A");

            entity.HasOne(d => d.IdReceptorNavigation).WithMany(p => p.MensajeIdReceptorNavigations)
                .HasForeignKey(d => d.IdReceptor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Mensaje__IdRecep__45F365D3");
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("PK__Movimien__881A6AE0947786A8");

            entity.ToTable("Movimiento");

            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Observacion)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdLibroNavigation).WithMany(p => p.Movimientos)
                .HasForeignKey(d => d.IdLibro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__IdLib__398D8EEE");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Movimientos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__IdUsu__3A81B327");

            entity.HasOne(d => d.UbicacionDestinoNavigation).WithMany(p => p.MovimientoUbicacionDestinoNavigations)
                .HasForeignKey(d => d.UbicacionDestino)
                .HasConstraintName("FK__Movimient__Ubica__3C69FB99");

            entity.HasOne(d => d.UbicacionOrigenNavigation).WithMany(p => p.MovimientoUbicacionOrigenNavigations)
                .HasForeignKey(d => d.UbicacionOrigen)
                .HasConstraintName("FK__Movimient__Ubica__3B75D760");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__2A49584C021CDB81");

            entity.ToTable("Rol");

            entity.HasIndex(e => e.Nombre, "UQ__Rol__75E3EFCFECF6A201").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Ubicacion>(entity =>
        {
            entity.HasKey(e => e.IdUbicacion).HasName("PK__Ubicacio__778CAB1DF0B0CE4D");

            entity.ToTable("Ubicacion");

            entity.HasIndex(e => new { e.Pasillo, e.Estante, e.Nivel }, "UQ_Ubicacion").IsUnique();

            entity.Property(e => e.Estante)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Pasillo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF9741FEB1D6");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Correo, "UQ__Usuario__60695A19BCFB2DA5").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.ClaveHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuario__IdRol__286302EC");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
