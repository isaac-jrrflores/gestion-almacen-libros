using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Experiencias.Migrations
{
    /// <inheritdoc />
    public partial class InicialAlmacen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categoria",
                columns: table => new
                {
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__A3C02A10D6EF1817", x => x.IdCategoria);
                });

            migrationBuilder.CreateTable(
                name: "MensajeInterno",
                columns: table => new
                {
                    IdMensaje = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeCorreo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParaCorreo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Asunto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contenido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Leido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensajeInterno", x => x.IdMensaje);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Rol__2A49584C021CDB81", x => x.IdRol);
                });

            migrationBuilder.CreateTable(
                name: "Ubicacion",
                columns: table => new
                {
                    IdUbicacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pasillo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Estante = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Nivel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ubicacio__778CAB1DF0B0CE4D", x => x.IdUbicacion);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCompleto = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    ClaveHash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IntentosFallidos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Usuario__5B65BF9741FEB1D6", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK__Usuario__IdRol__286302EC",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "IdRol");
                });

            migrationBuilder.CreateTable(
                name: "Libro",
                columns: table => new
                {
                    IdLibro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Titulo = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    Autor = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    IdCategoria = table.Column<int>(type: "int", nullable: false),
                    IdUbicacion = table.Column<int>(type: "int", nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "Disponible")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Libro__3E0B49ADC709D979", x => x.IdLibro);
                    table.ForeignKey(
                        name: "FK__Libro__IdCategor__33D4B598",
                        column: x => x.IdCategoria,
                        principalTable: "Categoria",
                        principalColumn: "IdCategoria");
                    table.ForeignKey(
                        name: "FK__Libro__IdUbicaci__34C8D9D1",
                        column: x => x.IdUbicacion,
                        principalTable: "Ubicacion",
                        principalColumn: "IdUbicacion");
                });

            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    IdAuditoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: true),
                    UsuarioCorreo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Accion = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Detalle = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Auditori__7FD13FA0D6146715", x => x.IdAuditoria);
                    table.ForeignKey(
                        name: "FK__Auditoria__IdUsu__412EB0B6",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Mensaje",
                columns: table => new
                {
                    IdMensaje = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEmisor = table.Column<int>(type: "int", nullable: false),
                    IdReceptor = table.Column<int>(type: "int", nullable: false),
                    Contenido = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    Leido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Mensaje__E4D2A47FA8810809", x => x.IdMensaje);
                    table.ForeignKey(
                        name: "FK__Mensaje__IdEmiso__44FF419A",
                        column: x => x.IdEmisor,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                    table.ForeignKey(
                        name: "FK__Mensaje__IdRecep__45F365D3",
                        column: x => x.IdReceptor,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Movimiento",
                columns: table => new
                {
                    IdMovimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdLibro = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: true),
                    UsuarioCorreo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UbicacionOrigen = table.Column<int>(type: "int", nullable: true),
                    UbicacionDestino = table.Column<int>(type: "int", nullable: true),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    Observacion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Movimien__881A6AE0947786A8", x => x.IdMovimiento);
                    table.ForeignKey(
                        name: "FK__Movimient__IdLib__398D8EEE",
                        column: x => x.IdLibro,
                        principalTable: "Libro",
                        principalColumn: "IdLibro");
                    table.ForeignKey(
                        name: "FK__Movimient__IdUsu__3A81B327",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                    table.ForeignKey(
                        name: "FK__Movimient__Ubica__3B75D760",
                        column: x => x.UbicacionOrigen,
                        principalTable: "Ubicacion",
                        principalColumn: "IdUbicacion");
                    table.ForeignKey(
                        name: "FK__Movimient__Ubica__3C69FB99",
                        column: x => x.UbicacionDestino,
                        principalTable: "Ubicacion",
                        principalColumn: "IdUbicacion");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_IdUsuario",
                table: "Auditoria",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "UQ__Categori__75E3EFCFE20E6C70",
                table: "Categoria",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Libro_IdCategoria",
                table: "Libro",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Libro_IdUbicacion",
                table: "Libro",
                column: "IdUbicacion");

            migrationBuilder.CreateIndex(
                name: "UQ__Libro__06370DACE31622A3",
                table: "Libro",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mensaje_IdEmisor",
                table: "Mensaje",
                column: "IdEmisor");

            migrationBuilder.CreateIndex(
                name: "IX_Mensaje_IdReceptor",
                table: "Mensaje",
                column: "IdReceptor");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_IdLibro",
                table: "Movimiento",
                column: "IdLibro");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_IdUsuario",
                table: "Movimiento",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_UbicacionDestino",
                table: "Movimiento",
                column: "UbicacionDestino");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_UbicacionOrigen",
                table: "Movimiento",
                column: "UbicacionOrigen");

            migrationBuilder.CreateIndex(
                name: "UQ__Rol__75E3EFCFECF6A201",
                table: "Rol",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Ubicacion",
                table: "Ubicacion",
                columns: new[] { "Pasillo", "Estante", "Nivel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_IdRol",
                table: "Usuario",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "UQ__Usuario__60695A19BCFB2DA5",
                table: "Usuario",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DropTable(
                name: "Mensaje");

            migrationBuilder.DropTable(
                name: "MensajeInterno");

            migrationBuilder.DropTable(
                name: "Movimiento");

            migrationBuilder.DropTable(
                name: "Libro");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Categoria");

            migrationBuilder.DropTable(
                name: "Ubicacion");

            migrationBuilder.DropTable(
                name: "Rol");
        }
    }
}
