using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Models;

namespace Proyecto_Experiencias.Controllers;

[Authorize(Roles = RolesApp.Supervision)]
public class AuditoriaController : Controller
{
    private readonly AlmacenLibrosContext _context;

    public AuditoriaController(AlmacenLibrosContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var registros = await _context.Set<Auditorium>()
            .OrderByDescending(a => a.Fecha)
            .Take(200)
            .ToListAsync();
        return View(registros);
    }
}