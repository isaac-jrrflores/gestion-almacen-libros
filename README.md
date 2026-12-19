# Gestión administrativa de Almacén de Libros

Aplicación web para supervisar cada actividad que realizan los usuarios dentro del almacén de libros universitarios. Se centra en la organización de los libros y en la gestión responsable de sus traslados, con comunicación interna entre usuarios y un asistente virtual de ayuda, disponible las 24 horas.

## Tecnologías

- ASP.NET Core MVC (C#), Visual Studio 2022
- Entity Framework Core
- SQL Server (LocalDB o Express)
- ASP.NET Core Identity (login y roles)
- IBM watsonx Assistant (antes Watson Assistant): chat de ayuda en la web
- Bootstrap 5 y Bootstrap Icons

## Funcionalidades

- **Libros:** registro, edición y consulta con código, autor, categoría, ubicación, stock y estado.
- **Categorías y ubicaciones:** el almacén se organiza por pasillo, estante y nivel (por ejemplo `A-1-2`).
- **Traslados:** cada traslado guarda qué libro se movió, de dónde a dónde, quién lo hizo y cuándo.
- **Auditoría:** bitácora de las acciones de los usuarios (altas, ediciones, traslados, mensajes y cambios de rol).
- **Mensajes:** comunicación interna entre usuarios, con contador de mensajes sin leer.
- **Panel de inicio:** resumen del almacén, unidades por categoría, últimos traslados y alertas de stock bajo.
- **Asistente virtual:** chat de ayuda con Watson Assistant en todas las páginas.

## Roles

Los roles reflejan el proceso de gestión administrativa del almacén (diagrama AS-IS).

| Módulo | Gerente | Gestor | Organizador | Empaquetador |
|---|---|---|---|---|
| Libros: ver | Sí | Sí | Sí | Sí |
| Libros: registrar y editar | Sí | Sí | Sí | No |
| Libros: eliminar | Sí | No | No | No |
| Categorías y ubicaciones | Sí | Sí | No | No |
| Traslados | Sí | Sí | No | Sí |
| Auditoría | Sí | Sí | No | No |
| Usuarios y roles | Sí | No | No | No |
| Mensajes | Sí | Sí | Sí | Sí |

Una cuenta recién registrada no tiene rol y solo ve Inicio y Mensajes hasta que el Gerente le asigna uno.

## Seguridad básica

- Login con contraseñas almacenadas con hash (ASP.NET Core Identity) y bloqueo temporal tras intentos fallidos.
- Autorización por roles en controladores y menús.
- Integridad de datos en SQL Server: claves foráneas, restricciones `UNIQUE` y `CHECK` (stock no negativo, cantidad mayor que 0) y campos obligatorios.
- Consultas parametrizadas con Entity Framework (protección contra inyección SQL).
- Validación en servidor y token antifalsificación en los formularios.
- Los traslados se guardan en una sola transacción (movimiento, libro y auditoría juntos).
- El contenido de los mensajes se codifica al mostrarse (protección contra scripts inyectados).

## Requisitos

- Visual Studio 2022 con la carga de trabajo "ASP.NET y desarrollo web".
- SQL Server Express o LocalDB, y SQL Server Management Studio (SSMS).
- El SDK de .NET que indique el archivo `.csproj` del proyecto.

## Instalación

1. **Clonar** el repositorio y abrir la solución (`.sln`) en Visual Studio.
2. **Crear la base de datos del almacén:** abrir `BaseDatos/AlmacenLibros.sql` en SSMS, conectarse a `(localdb)\MSSQLLocalDB` (o a tu instancia) y ejecutarlo. Puede ejecutarse varias veces sin borrar datos.
3. **Revisar las cadenas de conexión** en `appsettings.json`:
   - `AlmacenConnection`: la base `AlmacenLibros`.
   - `DefaultConnection`: la base de Identity (cuentas y roles).
   Si no usas LocalDB, cambia el nombre del servidor en ambas.
4. **Crear la base de Identity:** al ejecutar por primera vez, si aparece la pantalla de migraciones pendientes, pulsa **Apply Migrations**. También puede hacerse desde la Consola del Administrador de paquetes con `Update-Database -Context ApplicationDbContext`.
5. **Indicar quién será el Gerente:** guardar el correo en los secretos de usuario (clic derecho en el proyecto, "Administrar secretos de usuario") con este contenido:
   ```json
   {
     "AdminInicial": {
       "Correo": "tu_correo@ejemplo.com"
     }
   }
   ```
6. **Ejecutar** con F5, registrar una cuenta con ese mismo correo y **reiniciar** la aplicación. Esa cuenta pasa a ser Gerente. Desde **Usuarios** puedes asignar el rol a las demás cuentas.
7. **Asistente virtual (opcional):** crear tu propio asistente en IBM watsonx Assistant, copiar el fragmento del web chat y reemplazar el que está en `Views/Shared/_Layout.cshtml`.

## Estructura del proyecto

```
Controllers/     Controladores MVC (Libros, Categorias, Ubicaciones, Movimientos, Auditoria, Mensajes, Usuarios, Home)
Models/          Entidades de la base, modelos de vista y constantes de roles
Services/        Servicio de auditoría
Views/           Vistas Razor y el diseño general (_Layout)
wwwroot/         Estilos (site.css) y archivos estáticos
BaseDatos/       Script SQL de la base AlmacenLibros
```

## Notas

- Las tablas `Rol`, `Usuario` y `Mensaje` de la base `AlmacenLibros` son de la primera versión del diseño y ya no se usan: las cuentas y roles los administra Identity, y los mensajes se guardan en `MensajeInterno`. Se conservan porque el modelo de Entity Framework las incluye.
- El correo del usuario que realiza cada acción se guarda en las tablas `Movimiento`, `Auditoria` y `MensajeInterno`.

## Mejoras futuras

- Etapas del proceso de cada libro (recibido, organizado, clasificado, forrado, empaquetado y en biblioteca) con permisos por rol.
- Traslados parciales de un libro.
- Recuperación de contraseña y confirmación de cuenta por correo.
- Chat en tiempo real con SignalR.
- Seguridad del chat de Watson con JWT y consulta de libros reales desde el asistente.

## Autores

Proyecto académico: *[nombre del autor o del equipo]*.
