using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Models;
using Proyecto_Experiencias.Services;

namespace Proyecto_Experiencias.Controllers
{
    [Authorize(Roles = RolesApp.Traslada)]
    public class MovimientosController : Controller
{
    private readonly AlmacenLibrosContext _context;
    private readonly IAuditoriaService _auditoria;

    public MovimientosController(AlmacenLibrosContext context, IAuditoriaService auditoria)
    {
        _context = context;
        _auditoria = auditoria;
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _context.Set<Movimiento>()
            .Include(m => m.IdLibroNavigation)
            .Include(m => m.UbicacionOrigenNavigation)
            .Include(m => m.UbicacionDestinoNavigation)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
        return View(lista);
    }

    public async Task<IActionResult> Create()
    {
        await CargarListas();
        return View(new TrasladoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TrasladoViewModel model)
    {
        Libro? libro = null;
        Ubicacion? destino = null;

        if (ModelState.IsValid)
        {
            libro = await _context.Set<Libro>().FindAsync(model.IdLibro);
            destino = await _context.Set<Ubicacion>().FindAsync(model.IdUbicacionDestino);

            if (libro == null)
                ModelState.AddModelError("IdLibro", "El libro no existe.");
            else if (libro.Stock <= 0)
                ModelState.AddModelError("IdLibro", "El libro no tiene stock para trasladar.");
            else if (libro.IdUbicacion == model.IdUbicacionDestino)
                ModelState.AddModelError("IdUbicacionDestino", "El libro ya está en esa ubicación.");

            if (destino == null)
                ModelState.AddModelError("IdUbicacionDestino", "La ubicación no existe.");
        }

        if (!ModelState.IsValid || libro == null || destino == null)
        {
            await CargarListas();
            return View(model);
        }

        var origenId = libro.IdUbicacion;

        _context.Set<Movimiento>().Add(new Movimiento
        {
            IdLibro = libro.IdLibro,
            UbicacionOrigen = origenId,
            UbicacionDestino = destino.IdUbicacion,
            Cantidad = libro.Stock,
            Fecha = DateTime.Now,
            Observacion = model.Observacion,
            UsuarioCorreo = User.Identity?.Name
        });

        libro.IdUbicacion = destino.IdUbicacion;

        _auditoria.Registrar("Traslado de libro",
            $"Libro {libro.Codigo}: de ubicación {(origenId?.ToString() ?? "sin asignar")} a {destino.Pasillo}-{destino.Estante}-{destino.Nivel}");

        await _context.SaveChangesAsync();   // movimiento + libro + auditoría en una sola transacción

        TempData["Ok"] = "Traslado registrado.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListas()
    {
        var libros = await _context.Set<Libro>()
            .Where(l => l.Stock > 0)
            .OrderBy(l => l.Titulo)
            .Select(l => new { l.IdLibro, Texto = l.Codigo + " - " + l.Titulo })
            .ToListAsync();

        var ubicaciones = await _context.Set<Ubicacion>()
            .OrderBy(u => u.Pasillo).ThenBy(u => u.Estante).ThenBy(u => u.Nivel)
            .Select(u => new { u.IdUbicacion, Texto = u.Pasillo + "-" + u.Estante + "-" + u.Nivel })
            .ToListAsync();

        ViewBag.Libros = new SelectList(libros, "IdLibro", "Texto");
        ViewBag.Ubicaciones = new SelectList(ubicaciones, "IdUbicacion", "Texto");
    }
}
}