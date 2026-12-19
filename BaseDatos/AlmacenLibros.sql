/* ============================================================================
   GESTIÓN ADMINISTRATIVA DE ALMACÉN DE LIBROS
   Script único completo para SQL Server (todo en uno)

   - Crea y actualiza [AlmacenLibros]: tablas del negocio, control de alertas
     SLA en MensajeInterno, catálogos, 12 libros, traslados, auditoría y mensajes.
   - Crea y puebla [SUITECI-ST22]: tablas de ASP.NET Core Identity, 4 roles y
     5 usuarios de prueba (contraseña para todos: Admin123*).
   - Es 100 % idempotente: puedes ejecutarlo varias veces sin errores ni duplicados.
   ============================================================================ */

/* ============================================================================
   PARTE 1: BASE DEL ALMACÉN, INVENTARIO Y CONTROL SLA [AlmacenLibros]
   ============================================================================ */
IF DB_ID(N'AlmacenLibros') IS NULL
    CREATE DATABASE [AlmacenLibros];
GO

USE [AlmacenLibros];
GO

/* ---------- Tablas base del modelo ---------- */

IF OBJECT_ID(N'dbo.Rol', N'U') IS NULL
CREATE TABLE dbo.Rol (
    IdRol  INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(30) NOT NULL UNIQUE
);
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
CREATE TABLE dbo.Usuario (
    IdUsuario        INT IDENTITY PRIMARY KEY,
    NombreCompleto   VARCHAR(100) NOT NULL,
    Correo           VARCHAR(100) NOT NULL UNIQUE,
    ClaveHash        VARCHAR(255) NOT NULL,
    IdRol            INT NOT NULL REFERENCES dbo.Rol(IdRol),
    Activo           BIT NOT NULL DEFAULT 1,
    IntentosFallidos INT NOT NULL DEFAULT 0
);
GO

IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
CREATE TABLE dbo.Categoria (
    IdCategoria INT IDENTITY PRIMARY KEY,
    Nombre      VARCHAR(60) NOT NULL UNIQUE
);
GO

IF OBJECT_ID(N'dbo.Ubicacion', N'U') IS NULL
CREATE TABLE dbo.Ubicacion (
    IdUbicacion INT IDENTITY PRIMARY KEY,
    Pasillo     VARCHAR(10) NOT NULL,
    Estante     VARCHAR(10) NOT NULL,
    Nivel       INT NOT NULL,
    CONSTRAINT UQ_Ubicacion UNIQUE (Pasillo, Estante, Nivel)
);
GO

IF OBJECT_ID(N'dbo.Libro', N'U') IS NULL
CREATE TABLE dbo.Libro (
    IdLibro     INT IDENTITY PRIMARY KEY,
    Codigo      VARCHAR(20)  NOT NULL UNIQUE,
    Titulo      VARCHAR(150) NOT NULL,
    Autor       VARCHAR(100) NOT NULL,
    IdCategoria INT NOT NULL REFERENCES dbo.Categoria(IdCategoria),
    IdUbicacion INT NULL     REFERENCES dbo.Ubicacion(IdUbicacion),
    Stock       INT NOT NULL CHECK (Stock >= 0),
    Estado      VARCHAR(20)  NOT NULL DEFAULT 'Disponible'
);
GO

IF OBJECT_ID(N'dbo.Movimiento', N'U') IS NULL
CREATE TABLE dbo.Movimiento (
    IdMovimiento     INT IDENTITY PRIMARY KEY,
    IdLibro          INT NOT NULL REFERENCES dbo.Libro(IdLibro),
    IdUsuario        INT NULL     REFERENCES dbo.Usuario(IdUsuario),
    UbicacionOrigen  INT NULL     REFERENCES dbo.Ubicacion(IdUbicacion),
    UbicacionDestino INT NULL     REFERENCES dbo.Ubicacion(IdUbicacion),
    Cantidad         INT NOT NULL CHECK (Cantidad > 0),
    Fecha            DATETIME NOT NULL DEFAULT GETDATE(),
    Observacion      VARCHAR(200) NULL,
    UsuarioCorreo    VARCHAR(256) NULL
);
GO

IF COL_LENGTH('dbo.Movimiento', 'UsuarioCorreo') IS NULL
    ALTER TABLE dbo.Movimiento ADD UsuarioCorreo VARCHAR(256) NULL;
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.Movimiento')
      AND name = N'IdUsuario'
      AND is_nullable = 0
)
    ALTER TABLE dbo.Movimiento ALTER COLUMN IdUsuario INT NULL;
GO

IF OBJECT_ID(N'dbo.Auditoria', N'U') IS NULL
CREATE TABLE dbo.Auditoria (
    IdAuditoria   INT IDENTITY PRIMARY KEY,
    IdUsuario     INT NULL REFERENCES dbo.Usuario(IdUsuario),
    Accion        VARCHAR(100) NOT NULL,
    Detalle       VARCHAR(300) NULL,
    Fecha         DATETIME NOT NULL DEFAULT GETDATE(),
    UsuarioCorreo VARCHAR(256) NULL
);
GO

IF COL_LENGTH('dbo.Auditoria', 'UsuarioCorreo') IS NULL
    ALTER TABLE dbo.Auditoria ADD UsuarioCorreo VARCHAR(256) NULL;
GO

IF OBJECT_ID(N'dbo.Mensaje', N'U') IS NULL
CREATE TABLE dbo.Mensaje (
    IdMensaje  INT IDENTITY PRIMARY KEY,
    IdEmisor   INT NOT NULL REFERENCES dbo.Usuario(IdUsuario),
    IdReceptor INT NOT NULL REFERENCES dbo.Usuario(IdUsuario),
    Contenido  VARCHAR(500) NOT NULL,
    Fecha      DATETIME NOT NULL DEFAULT GETDATE(),
    Leido      BIT NOT NULL DEFAULT 0
);
GO

/* ---------- Mensajería interna + Control de tiempos límite (SLA) ---------- */

IF OBJECT_ID(N'dbo.MensajeInterno', N'U') IS NULL
CREATE TABLE dbo.MensajeInterno (
    IdMensaje               INT IDENTITY PRIMARY KEY,
    DeCorreo                VARCHAR(256)  NOT NULL,
    ParaCorreo              VARCHAR(256)  NOT NULL,
    Asunto                  VARCHAR(100)  NOT NULL,
    Contenido               VARCHAR(1000) NOT NULL,
    Fecha                   DATETIME      NOT NULL DEFAULT GETDATE(),
    Leido                   BIT           NOT NULL DEFAULT 0,
    EstadoOrden             VARCHAR(20)   NOT NULL CONSTRAINT DF_MensajeInterno_EstadoOrden DEFAULT 'Pendiente',
    FechaLimiteSLA          DATETIME      NULL,
    AlertaPreventivaEnviada BIT           NOT NULL CONSTRAINT DF_MensajeInterno_AlertaPrev  DEFAULT 0,
    AlertaCriticaEnviada    BIT           NOT NULL CONSTRAINT DF_MensajeInterno_AlertaCrit  DEFAULT 0
);
GO

IF COL_LENGTH('dbo.MensajeInterno', 'EstadoOrden') IS NULL
BEGIN
    ALTER TABLE dbo.MensajeInterno
    ADD
        EstadoOrden             VARCHAR(20) NOT NULL CONSTRAINT DF_MensajeInterno_EstadoOrden DEFAULT 'Pendiente',
        FechaLimiteSLA          DATETIME    NULL,
        AlertaPreventivaEnviada BIT         NOT NULL CONSTRAINT DF_MensajeInterno_AlertaPrev  DEFAULT 0,
        AlertaCriticaEnviada    BIT         NOT NULL CONSTRAINT DF_MensajeInterno_AlertaCrit  DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_MensajeInterno_Para'
                 AND object_id = OBJECT_ID(N'dbo.MensajeInterno'))
    CREATE INDEX IX_MensajeInterno_Para ON dbo.MensajeInterno (ParaCorreo, Leido);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_MensajeInterno_MonitorSLA'
                 AND object_id = OBJECT_ID(N'dbo.MensajeInterno'))
    CREATE INDEX IX_MensajeInterno_MonitorSLA
    ON dbo.MensajeInterno (EstadoOrden, FechaLimiteSLA)
    INCLUDE (ParaCorreo, Asunto, AlertaPreventivaEnviada, AlertaCriticaEnviada);
GO

/* ---------- Datos iniciales de ejemplo en [AlmacenLibros] ---------- */

INSERT INTO dbo.Categoria (Nombre)
SELECT v.Nombre
FROM (VALUES
    (N'Ingeniería'),
    (N'Medicina'),
    (N'Derecho'),
    (N'Literatura'),
    (N'Ciencias de la Computación'),
    (N'Administración')
) AS v(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categoria c WHERE c.Nombre = v.Nombre);
GO

INSERT INTO dbo.Ubicacion (Pasillo, Estante, Nivel)
SELECT v.Pasillo, v.Estante, v.Nivel
FROM (VALUES
    ('A', '1', 1),
    ('A', '1', 2),
    ('A', '2', 1),
    ('B', '1', 1),
    ('B', '2', 1),
    ('C', '1', 2)
) AS v(Pasillo, Estante, Nivel)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Ubicacion u
    WHERE u.Pasillo = v.Pasillo AND u.Estante = v.Estante AND u.Nivel = v.Nivel
);
GO

DECLARE @CatIng  INT = (SELECT TOP 1 IdCategoria FROM dbo.Categoria WHERE Nombre = N'Ingeniería');
DECLARE @CatMed  INT = (SELECT TOP 1 IdCategoria FROM dbo.Categoria WHERE Nombre = N'Medicina');
DECLARE @CatDer  INT = (SELECT TOP 1 IdCategoria FROM dbo.Categoria WHERE Nombre = N'Derecho');
DECLARE @CatLit  INT = (SELECT TOP 1 IdCategoria FROM dbo.Categoria WHERE Nombre = N'Literatura');
DECLARE @CatComp INT = (SELECT TOP 1 IdCategoria FROM dbo.Categoria WHERE Nombre = N'Ciencias de la Computación');
DECLARE @CatAdm  INT = (SELECT TOP 1 IdCategoria FROM dbo.Categoria WHERE Nombre = N'Administración');

DECLARE @UbA11 INT = (SELECT TOP 1 IdUbicacion FROM dbo.Ubicacion WHERE Pasillo='A' AND Estante='1' AND Nivel=1);
DECLARE @UbA12 INT = (SELECT TOP 1 IdUbicacion FROM dbo.Ubicacion WHERE Pasillo='A' AND Estante='1' AND Nivel=2);
DECLARE @UbA21 INT = (SELECT TOP 1 IdUbicacion FROM dbo.Ubicacion WHERE Pasillo='A' AND Estante='2' AND Nivel=1);
DECLARE @UbB11 INT = (SELECT TOP 1 IdUbicacion FROM dbo.Ubicacion WHERE Pasillo='B' AND Estante='1' AND Nivel=1);
DECLARE @UbB21 INT = (SELECT TOP 1 IdUbicacion FROM dbo.Ubicacion WHERE Pasillo='B' AND Estante='2' AND Nivel=1);
DECLARE @UbC12 INT = (SELECT TOP 1 IdUbicacion FROM dbo.Ubicacion WHERE Pasillo='C' AND Estante='1' AND Nivel=2);

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-001')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-001', N'Código Limpio (Clean Code)', N'Robert C. Martin', @CatComp, @UbA11, 18, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-002')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-002', N'Patrones de Diseño', N'Erich Gamma', @CatComp, @UbA12, 12, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-003')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-003', N'Cálculo de una Variable', N'James Stewart', @CatIng, @UbA21, 25, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-004')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-004', N'Física Universitaria Vol. 1', N'Sears & Zemansky', @CatIng, @UbA21, 14, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-005')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-005', N'Anatomía con Orientación Clínica', N'Keith L. Moore', @CatMed, @UbB11, 9, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-006')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-006', N'Fisiología Médica', N'Guyton y Hall', @CatMed, @UbB11, 2, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-007')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-007', N'Introducción al Derecho', N'Aníbal Torres Vásquez', @CatDer, @UbB21, 16, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-008')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-008', N'Derecho Constitucional General', N'Víctor García Toma', @CatDer, @UbB21, 3, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-009')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-009', N'Cien Años de Soledad', N'Gabriel García Márquez', @CatLit, @UbC12, 20, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-010')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-010', N'La Ciudad y los Perros', N'Mario Vargas Llosa', @CatLit, @UbC12, 11, 'En traslado');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-011')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-011', N'Administración Estratégica', N'Fred R. David', @CatAdm, @UbA12, 1, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Libro WHERE Codigo = 'LIB-012')
    INSERT INTO dbo.Libro (Codigo, Titulo, Autor, IdCategoria, IdUbicacion, Stock, Estado)
    VALUES ('LIB-012', N'Arquitectura Limpia', N'Robert C. Martin', @CatComp, NULL, 7, 'Disponible');

IF NOT EXISTS (SELECT 1 FROM dbo.Movimiento)
BEGIN
    DECLARE @Lib1  INT = (SELECT TOP 1 IdLibro FROM dbo.Libro WHERE Codigo = 'LIB-001');
    DECLARE @Lib5  INT = (SELECT TOP 1 IdLibro FROM dbo.Libro WHERE Codigo = 'LIB-005');
    DECLARE @Lib10 INT = (SELECT TOP 1 IdLibro FROM dbo.Libro WHERE Codigo = 'LIB-010');

    INSERT INTO dbo.Movimiento (IdLibro, UbicacionOrigen, UbicacionDestino, Cantidad, Fecha, Observacion, UsuarioCorreo)
    VALUES
        (@Lib1,  @UbA12, @UbA11, 18, DATEADD(HOUR, -3, GETDATE()), N'Reubicación por alta demanda de sistemas', N'empaquetador@almacen.edu.pe'),
        (@Lib5,  @UbB21, @UbB11,  9, DATEADD(HOUR, -1, GETDATE()), N'Agrupación en sección Ciencias de la Salud', N'gestor@almacen.edu.pe'),
        (@Lib10, @UbA11, @UbC12, 11, GETDATE(),                    N'Traslado a estantería de Literatura Latinoamericana', N'hola@gmail.com');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Auditoria)
BEGIN
    INSERT INTO dbo.Auditoria (Accion, Detalle, Fecha, UsuarioCorreo)
    VALUES
        (N'Libro creado',      N'Código LIB-001 - Código Limpio (Clean Code)', DATEADD(DAY, -2, GETDATE()), N'organizador@almacen.edu.pe'),
        (N'Libro creado',      N'Código LIB-006 - Fisiología Médica',          DATEADD(DAY, -1, GETDATE()), N'organizador@almacen.edu.pe'),
        (N'Traslado de libro', N'Libro LIB-001: de ubicación A-1-2 a A-1-1',   DATEADD(HOUR, -3, GETDATE()), N'empaquetador@almacen.edu.pe'),
        (N'Traslado de libro', N'Libro LIB-005: de ubicación B-2-1 a B-1-1',   DATEADD(HOUR, -1, GETDATE()), N'gestor@almacen.edu.pe'),
        (N'Rol cambiado',      N'empaquetador@almacen.edu.pe ahora es Empaquetador', DATEADD(MINUTE, -30, GETDATE()), N'hola@gmail.com');
END

IF NOT EXISTS (SELECT 1 FROM dbo.MensajeInterno)
BEGIN
    INSERT INTO dbo.MensajeInterno (DeCorreo, ParaCorreo, Asunto, Contenido, Fecha, Leido, EstadoOrden, FechaLimiteSLA, AlertaPreventivaEnviada, AlertaCriticaEnviada)
    VALUES
        (N'gestor@almacen.edu.pe', N'hola@gmail.com', N'Alerta de stock bajo en Medicina y Derecho',
         N'Buen día. Los títulos LIB-006 (Fisiología Médica) y LIB-008 (Derecho Constitucional) tienen menos de 3 unidades en estante.',
         DATEADD(HOUR, -2, GETDATE()), 0, 'Pendiente', DATEADD(HOUR, 22, GETDATE()), 0, 0),
        (N'organizador@almacen.edu.pe', N'hola@gmail.com', N'Libro nuevo pendiente de estante',
         N'Se registró el ingreso de LIB-012 (Arquitectura Limpia) con 7 unidades. Queda pendiente asignarle pasillo.',
         DATEADD(MINUTE, -45, GETDATE()), 0, 'Pendiente', DATEADD(HOUR, 23, GETDATE()), 0, 0),
        (N'hola@gmail.com', N'empaquetador@almacen.edu.pe', N'Confirmación de traslado en Pasillo C',
         N'Por favor completar la ubicación física de los ejemplares de La Ciudad y los Perros en C-1-2.',
         DATEADD(MINUTE, -20, GETDATE()), 1, 'EnProceso', DATEADD(MINUTE, 100, GETDATE()), 0, 0);
END
GO

PRINT '1/2 Base de datos AlmacenLibros lista.';
GO


/* ============================================================================
   PARTE 2: BASE DE SEGURIDAD Y ROLES [SUITECI-ST22] (ASP.NET Core Identity)
   Contraseña para todos los usuarios de prueba: Admin123*
   ============================================================================ */
IF DB_ID(N'SUITECI-ST22') IS NULL
    CREATE DATABASE [SUITECI-ST22];
GO

USE [SUITECI-ST22];
GO

IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
CREATE TABLE dbo.__EFMigrationsHistory (
    MigrationId    NVARCHAR(150) NOT NULL PRIMARY KEY,
    ProductVersion NVARCHAR(32)  NOT NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'00000000000000_CreateIdentitySchema')
    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
    VALUES (N'00000000000000_CreateIdentitySchema', N'8.0.16');
GO

IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
CREATE TABLE dbo.AspNetRoles (
    Id               NVARCHAR(450) NOT NULL PRIMARY KEY,
    Name             NVARCHAR(256) NULL,
    NormalizedName   NVARCHAR(256) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'RoleNameIndex' AND object_id = OBJECT_ID(N'dbo.AspNetRoles'))
    CREATE UNIQUE INDEX RoleNameIndex ON dbo.AspNetRoles (NormalizedName) WHERE [NormalizedName] IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
CREATE TABLE dbo.AspNetUsers (
    Id                   NVARCHAR(450)      NOT NULL PRIMARY KEY,
    UserName             NVARCHAR(256)      NULL,
    NormalizedUserName   NVARCHAR(256)      NULL,
    Email                NVARCHAR(256)      NULL,
    NormalizedEmail      NVARCHAR(256)      NULL,
    EmailConfirmed       BIT                NOT NULL,
    PasswordHash         NVARCHAR(MAX)      NULL,
    SecurityStamp        NVARCHAR(MAX)      NULL,
    ConcurrencyStamp     NVARCHAR(MAX)      NULL,
    PhoneNumber          NVARCHAR(MAX)      NULL,
    PhoneNumberConfirmed BIT                NOT NULL,
    TwoFactorEnabled     BIT                NOT NULL,
    LockoutEnd           DATETIMEOFFSET(7)  NULL,
    LockoutEnabled       BIT                NOT NULL,
    AccessFailedCount    INT                NOT NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'EmailIndex' AND object_id = OBJECT_ID(N'dbo.AspNetUsers'))
    CREATE INDEX EmailIndex ON dbo.AspNetUsers (NormalizedEmail);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UserNameIndex' AND object_id = OBJECT_ID(N'dbo.AspNetUsers'))
    CREATE UNIQUE INDEX UserNameIndex ON dbo.AspNetUsers (NormalizedUserName) WHERE [NormalizedUserName] IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.AspNetRoleClaims', N'U') IS NULL
CREATE TABLE dbo.AspNetRoleClaims (
    Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RoleId     NVARCHAR(450)     NOT NULL CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE,
    ClaimType  NVARCHAR(MAX)     NULL,
    ClaimValue NVARCHAR(MAX)     NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetRoleClaims_RoleId' AND object_id = OBJECT_ID(N'dbo.AspNetRoleClaims'))
    CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims (RoleId);
GO

IF OBJECT_ID(N'dbo.AspNetUserClaims', N'U') IS NULL
CREATE TABLE dbo.AspNetUserClaims (
    Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId     NVARCHAR(450)     NOT NULL CONSTRAINT FK_AspNetUserClaims_AspNetUsers_UserId REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    ClaimType  NVARCHAR(MAX)     NULL,
    ClaimValue NVARCHAR(MAX)     NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetUserClaims_UserId' AND object_id = OBJECT_ID(N'dbo.AspNetUserClaims'))
    CREATE INDEX IX_AspNetUserClaims_UserId ON dbo.AspNetUserClaims (UserId);
GO

IF OBJECT_ID(N'dbo.AspNetUserLogins', N'U') IS NULL
CREATE TABLE dbo.AspNetUserLogins (
    LoginProvider       NVARCHAR(128) NOT NULL,
    ProviderKey         NVARCHAR(128) NOT NULL,
    ProviderDisplayName NVARCHAR(MAX) NULL,
    UserId              NVARCHAR(450) NOT NULL CONSTRAINT FK_AspNetUserLogins_AspNetUsers_UserId REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetUserLogins_UserId' AND object_id = OBJECT_ID(N'dbo.AspNetUserLogins'))
    CREATE INDEX IX_AspNetUserLogins_UserId ON dbo.AspNetUserLogins (UserId);
GO

IF OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NULL
CREATE TABLE dbo.AspNetUserRoles (
    UserId NVARCHAR(450) NOT NULL CONSTRAINT FK_AspNetUserRoles_AspNetUsers_UserId REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    RoleId NVARCHAR(450) NOT NULL CONSTRAINT FK_AspNetUserRoles_AspNetRoles_RoleId REFERENCES dbo.AspNetRoles(Id) ON DELETE CASCADE,
    CONSTRAINT PK_AspNetUserRoles PRIMARY KEY (UserId, RoleId)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetUserRoles_RoleId' AND object_id = OBJECT_ID(N'dbo.AspNetUserRoles'))
    CREATE INDEX IX_AspNetUserRoles_RoleId ON dbo.AspNetUserRoles (RoleId);
GO

IF OBJECT_ID(N'dbo.AspNetUserTokens', N'U') IS NULL
CREATE TABLE dbo.AspNetUserTokens (
    UserId        NVARCHAR(450) NOT NULL CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
    LoginProvider NVARCHAR(128) NOT NULL,
    Name          NVARCHAR(128) NOT NULL,
    Value         NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'GERENTE')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Gerente', N'GERENTE', NEWID());

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'GESTOR')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Gestor', N'GESTOR', NEWID());

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'ORGANIZADOR')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Organizador', N'ORGANIZADOR', NEWID());

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'EMPAQUETADOR')
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Empaquetador', N'EMPAQUETADOR', NEWID());
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = N'HOLA@GMAIL.COM')
    INSERT INTO dbo.AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES (N'3bbdad17-b6d1-4b4d-833e-6ca1e3acf1a9', N'hola@gmail.com', N'HOLA@GMAIL.COM', N'hola@gmail.com', N'HOLA@GMAIL.COM', 1,
            N'AQAAAAEAAYagAAAAEDha+ZkznDUtoNKm1+xVPjzltbmOfALbE+fmH1fRt3MVZjYrbiSe+b/7Gw0Ic6cjbA==',
            N'2dcc8299-bec2-4003-874d-1eb26d682ab1', N'05c51b6e-245a-45b2-994d-3b6b34561592', 0, 0, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = N'GESTOR@ALMACEN.EDU.PE')
    INSERT INTO dbo.AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES (N'578b0ac9-ec24-41a2-b252-fd8c6ad71893', N'gestor@almacen.edu.pe', N'GESTOR@ALMACEN.EDU.PE', N'gestor@almacen.edu.pe', N'GESTOR@ALMACEN.EDU.PE', 1,
            N'AQAAAAEAAYagAAAAEIcolXMslApPfYbfacfN/TpDigTR19PqnCE+M0lj0IsAEMgmR16JuB12hZ7wRIjITg==',
            N'fb09e531-84c0-4c8a-a963-b685915e61a8', N'132cde71-ef7e-4c76-8b32-1d1b1881073d', 0, 0, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = N'ORGANIZADOR@ALMACEN.EDU.PE')
    INSERT INTO dbo.AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES (N'befb9634-f342-4ae1-bf25-0ab806996b53', N'organizador@almacen.edu.pe', N'ORGANIZADOR@ALMACEN.EDU.PE', N'organizador@almacen.edu.pe', N'ORGANIZADOR@ALMACEN.EDU.PE', 1,
            N'AQAAAAEAAYagAAAAEHgtfTvhF0W40FLWnJRTWKvtJaUOkGr8DEBJdCg97zBx/TfO1TYj3ngUR0PmfN/jgA==',
            N'505ae9b6-d467-4d57-b2d7-0180cdc6fff9', N'ce09bbed-1ffc-4fc4-98e6-f7b09955b588', 0, 0, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = N'EMPAQUETADOR@ALMACEN.EDU.PE')
    INSERT INTO dbo.AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES (N'a09dc288-40f1-47ae-86fc-2eb5a31a434b', N'empaquetador@almacen.edu.pe', N'EMPAQUETADOR@ALMACEN.EDU.PE', N'empaquetador@almacen.edu.pe', N'EMPAQUETADOR@ALMACEN.EDU.PE', 1,
            N'AQAAAAEAAYagAAAAEGtoYzhN+rgozIGNOe/bjkiG47Ykpyhf2AVmDtHlNkyCS1n3eVLVb11e1rpnpfs3cQ==',
            N'847bc414-f1dd-4a70-bf11-f3fec45ad0fa', N'd258d446-d329-4095-9b94-e28fe2aabebd', 0, 0, 1, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = N'NUEVO@ALMACEN.EDU.PE')
    INSERT INTO dbo.AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES (N'100aa617-7944-434a-9f0e-e84dbef83c06', N'nuevo@almacen.edu.pe', N'NUEVO@ALMACEN.EDU.PE', N'nuevo@almacen.edu.pe', N'NUEVO@ALMACEN.EDU.PE', 1,
            N'AQAAAAEAAYagAAAAENGxq+SK3Slc2okeHsDaguVIsluNOVqrIlTKnQrwd9XlMsWtOm2ZPkXfKGw+e8Im3A==',
            N'562f5498-b839-4b4d-96cd-3226da18827b', N'7bca2058-7371-40be-84b1-084adfd65e02', 0, 0, 1, 0);
GO

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id FROM dbo.AspNetUsers u CROSS JOIN dbo.AspNetRoles r
WHERE u.NormalizedUserName = N'HOLA@GMAIL.COM' AND r.NormalizedName = N'GERENTE'
  AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id FROM dbo.AspNetUsers u CROSS JOIN dbo.AspNetRoles r
WHERE u.NormalizedUserName = N'GESTOR@ALMACEN.EDU.PE' AND r.NormalizedName = N'GESTOR'
  AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id FROM dbo.AspNetUsers u CROSS JOIN dbo.AspNetRoles r
WHERE u.NormalizedUserName = N'ORGANIZADOR@ALMACEN.EDU.PE' AND r.NormalizedName = N'ORGANIZADOR'
  AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id FROM dbo.AspNetUsers u CROSS JOIN dbo.AspNetRoles r
WHERE u.NormalizedUserName = N'EMPAQUETADOR@ALMACEN.EDU.PE' AND r.NormalizedName = N'EMPAQUETADOR'
  AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles ur WHERE ur.UserId = u.Id AND ur.RoleId = r.Id);
GO

PRINT '2/2 Base de datos SUITECI-ST22 (usuarios y roles) lista. Sistema listo para ejecutar.';
GO