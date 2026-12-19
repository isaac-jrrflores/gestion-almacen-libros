using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Models;
using Proyecto_Experiencias.Services;

namespace Proyecto_Experiencias.Controllers
{
    [Authorize]
    public class MensajesController : Controller
    {
        private readonly AlmacenLibrosContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuditoriaService _auditoria;

        public MensajesController(AlmacenLibrosContext context,
                                  UserManager<IdentityUser> userManager,
                                  IAuditoriaService auditoria)
        {
            _context = context;
            _userManager = userManager;
            _auditoria = auditoria;
        }

        public async Task<IActionResult> Index(string bandeja = "recibidos")
        {
            var yo = User.Identity?.Name;
            var enviados = bandeja == "enviados";

            var consulta = enviados
                ? _context.MensajesInternos.Where(m => m.DeCorreo == yo)
                : _context.MensajesInternos.Where(m => m.ParaCorreo == yo);

            ViewBag.Bandeja = enviados ? "enviados" : "recibidos";
            return View(await consulta.OrderByDescending(m => m.Fecha).Take(100).ToListAsync());
        }

        public async Task<IActionResult> Leer(int id)
        {
            var yo = User.Identity?.Name;
            var mensaje = await _context.MensajesInternos
                .FirstOrDefaultAsync(m => m.IdMensaje == id && (m.DeCorreo == yo || m.ParaCorreo == yo));

            if (mensaje == null) return NotFound();

            bool huboCambios = false;
            if (mensaje.ParaCorreo == yo && !mensaje.Leido)
            {
                mensaje.Leido = true;
                huboCambios = true;
            }

            if (mensaje.ParaCorreo == yo && mensaje.EstadoOrden == "Pendiente")
            {
                mensaje.EstadoOrden = "EnProceso";
                huboCambios = true;
            }

            if (huboCambios)
            {
                await _context.SaveChangesAsync();
            }

            return View(mensaje);
        }

        public async Task<IActionResult> Nuevo(string? para = null)
        {
            await CargarDestinatarios();
            return View(new NuevoMensajeViewModel { ParaCorreo = para ?? "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nuevo(NuevoMensajeViewModel model)
        {
            var yo = User.Identity?.Name;
            IdentityUser? destinatario = null;

            if (ModelState.IsValid)
            {
                if (model.ParaCorreo == yo)
                    ModelState.AddModelError("ParaCorreo", "No puedes enviarte un mensaje a ti mismo.");
                else
                {
                    destinatario = await _userManager.FindByNameAsync(model.ParaCorreo);
                    if (destinatario == null)
                        ModelState.AddModelError("ParaCorreo", "El destinatario no existe.");
                }
            }

            if (!ModelState.IsValid || destinatario == null)
            {
                await CargarDestinatarios();
                return View(model);
            }

            var rolesDestino = await _userManager.GetRolesAsync(destinatario);
            var rolPrincipal = rolesDestino.FirstOrDefault() ?? "";
            var fechaLimite = CalcularFechaLimitePorRol(rolPrincipal);

            // Si el remitente tenía una orden activa con el mismo asunto, marcarla como Derivada (o Completada si vuelve al Gerente)
            var ordenPrevia = await _context.MensajesInternos
                .Where(m => m.ParaCorreo == yo
                         && m.Asunto == model.Asunto
                         && (m.EstadoOrden == "Pendiente" || m.EstadoOrden == "EnProceso" || m.EstadoOrden == "Vencida"))
                .OrderByDescending(m => m.Fecha)
                .FirstOrDefaultAsync();

            if (ordenPrevia != null)
            {
                ordenPrevia.EstadoOrden = rolesDestino.Contains(RolesApp.Gerente) ? "Completada" : "Derivada";
            }

            _context.MensajesInternos.Add(new MensajeInterno
            {
                DeCorreo = yo!,
                ParaCorreo = model.ParaCorreo,
                Asunto = model.Asunto,
                Contenido = model.Contenido,
                Fecha = DateTime.Now,
                EstadoOrden = rolesDestino.Contains(RolesApp.Gerente) ? "Completada" : "Pendiente",
                FechaLimiteSLA = rolesDestino.Contains(RolesApp.Gerente) ? null : fechaLimite
            });

            _auditoria.Registrar("Mensaje enviado", $"Para {model.ParaCorreo} ({rolPrincipal}) - Límite SLA: {fechaLimite:dd/MM/yyyy HH:mm}");
            await _context.SaveChangesAsync();

            TempData["Ok"] = $"Orden enviada. Tiempo límite SLA asignado: {fechaLimite:dd/MM/yyyy HH:mm}.";
            return RedirectToAction(nameof(Index), new { bandeja = "enviados" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Completar(int id)
        {
            var yo = User.Identity?.Name;
            var mensaje = await _context.MensajesInternos
                .FirstOrDefaultAsync(m => m.IdMensaje == id && m.ParaCorreo == yo);

            if (mensaje == null) return NotFound();

            mensaje.EstadoOrden = "Completada";
            _auditoria.Registrar("Orden completada", $"Orden '{mensaje.Asunto}' marcada como completada por {yo}.");
            await _context.SaveChangesAsync();

            TempData["Ok"] = "La orden fue marcada como Completada.";
            return RedirectToAction(nameof(Leer), new { id });
        }

        private DateTime CalcularFechaLimitePorRol(string nombreRolDestino)
        {
            int horasSla = nombreRolDestino switch
            {
                "Organizador" => 4,
                "Gestor" => 6,
                "Empaquetador" => 2,
                _ => 24
            };

            return DateTime.Now.AddHours(horasSla);
        }

        private async Task CargarDestinatarios()
        {
            var yo = User.Identity?.Name;
            var correos = await _userManager.Users
                .Where(u => u.UserName != yo)
                .OrderBy(u => u.UserName)
                .Select(u => u.UserName!)
                .ToListAsync();
            ViewBag.Destinatarios = new SelectList(correos);
        }
    }
}