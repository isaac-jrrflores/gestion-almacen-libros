using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Experiencias.Models;
using Proyecto_Experiencias.Services;

namespace Proyecto_Experiencias.Controllers
{
    [Authorize(Roles = RolesApp.Gerente)]
    public class UsuariosController : Controller
    {
        private static readonly string[] Roles =
        {
            RolesApp.Gerente,
            RolesApp.Gestor,
            RolesApp.Organizador,
            RolesApp.Empaquetador
        };

        private readonly UserManager<IdentityUser> _userManager;
        private readonly AlmacenLibrosContext _context;
        private readonly IAuditoriaService _auditoria;

        public UsuariosController(UserManager<IdentityUser> userManager,
                                  AlmacenLibrosContext context,
                                  IAuditoriaService auditoria)
        {
            _userManager = userManager;
            _context = context;
            _auditoria = auditoria;
        }

        public async Task<IActionResult> Index()
        {
            var lista = new List<UsuarioRolViewModel>();
            foreach (var u in _userManager.Users.OrderBy(u => u.Email).ToList())
            {
                var roles = await _userManager.GetRolesAsync(u);
                lista.Add(new UsuarioRolViewModel
                {
                    Id = u.Id,
                    Correo = u.Email,
                    Rol = roles.FirstOrDefault() ?? "Sin rol"
                });
            }
            ViewBag.Roles = Roles;
            return View(lista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string id, string rol)
        {
            if (string.IsNullOrEmpty(rol) || !Roles.Contains(rol))
            {
                TempData["Error"] = "Elige un rol.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            if (usuario.UserName == User.Identity?.Name && rol != RolesApp.Gerente)
            {
                TempData["Error"] = "No puedes quitarte tu propio rol de Gerente.";
                return RedirectToAction(nameof(Index));
            }

            var actuales = await _userManager.GetRolesAsync(usuario);
            await _userManager.RemoveFromRolesAsync(usuario, actuales);
            await _userManager.AddToRoleAsync(usuario, rol);

            _auditoria.Registrar("Rol cambiado", $"{usuario.Email} ahora es {rol}");
            await _context.SaveChangesAsync();

            TempData["Ok"] = "Rol actualizado.";
            return RedirectToAction(nameof(Index));
        }
    }
}