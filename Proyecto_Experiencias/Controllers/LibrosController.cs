using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Models;
using Proyecto_Experiencias.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto_Experiencias.Controllers
{
    [Authorize(Roles = RolesApp.TodosLosRoles)]
    public class LibrosController : Controller
    {
        private readonly AlmacenLibrosContext _context;
        private readonly IAuditoriaService _auditoria;
        public LibrosController(AlmacenLibrosContext context, IAuditoriaService auditoria)
        {
            _context = context;
            _auditoria = auditoria;
        }

        // GET: Libros
        public async Task<IActionResult> Index()
        {
            var almacenLibrosContext = _context.Libros.Include(l => l.IdCategoriaNavigation).Include(l => l.IdUbicacionNavigation);
            return View(await almacenLibrosContext.ToListAsync());
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros
                .Include(l => l.IdCategoriaNavigation)
                .Include(l => l.IdUbicacionNavigation)
                .FirstOrDefaultAsync(m => m.IdLibro == id);
            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }

        // GET: Libros/Create
        public IActionResult Create()
        {
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "IdCategoria");
            ViewData["IdUbicacion"] = new SelectList(_context.Ubicacions, "IdUbicacion", "IdUbicacion");
            return View();
        }

        // POST: Libros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesApp.EditanLibros)]
        public async Task<IActionResult> Create([Bind("IdLibro,Codigo,Titulo,Autor,IdCategoria,IdUbicacion,Stock,Estado")] Libro libro)
        {
            if (!string.IsNullOrWhiteSpace(libro.Codigo))
            {
                libro.Codigo = libro.Codigo.Trim();
                bool codigoExiste = await _context.Libros
                    .AnyAsync(l => l.Codigo.ToLower() == libro.Codigo.ToLower());

                if (codigoExiste)
                {
                    ModelState.AddModelError("Codigo", $"Código duplicado: '{libro.Codigo}' ya está registrado. Cámbielo por otro.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(libro);
                    _auditoria.Registrar("Libro creado", $"Código {libro.Codigo} - {libro.Titulo}");
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("Codigo", $"Código duplicado: '{libro.Codigo}' ya está registrado. Cámbielo por otro.");
                }
            }
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "IdCategoria", libro.IdCategoria);
            ViewData["IdUbicacion"] = new SelectList(_context.Ubicacions, "IdUbicacion", "IdUbicacion", libro.IdUbicacion);
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros.FindAsync(id);
            if (libro == null)
            {
                return NotFound();
            }
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "IdCategoria", libro.IdCategoria);
            ViewData["IdUbicacion"] = new SelectList(_context.Ubicacions, "IdUbicacion", "IdUbicacion", libro.IdUbicacion);
            return View(libro);
        }

        // POST: Libros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesApp.EditanLibros)]
        public async Task<IActionResult> Edit(int id, [Bind("IdLibro,Codigo,Titulo,Autor,IdCategoria,IdUbicacion,Stock,Estado")] Libro libro)
        {
            if (id != libro.IdLibro)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(libro.Codigo))
            {
                libro.Codigo = libro.Codigo.Trim();
                bool codigoExiste = await _context.Libros
                    .AnyAsync(l => l.IdLibro != libro.IdLibro && l.Codigo.ToLower() == libro.Codigo.ToLower());

                if (codigoExiste)
                {
                    ModelState.AddModelError("Codigo", $"Código duplicado: '{libro.Codigo}' ya pertenece a otro libro. Cámbielo por otro.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(libro);
                    _auditoria.Registrar("Libro editado", $"Código {libro.Codigo} - {libro.Titulo}");
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LibroExists(libro.IdLibro))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("Codigo", $"Código duplicado: '{libro.Codigo}' ya pertenece a otro libro. Cámbielo por otro.");
                }
            }
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "IdCategoria", libro.IdCategoria);
            ViewData["IdUbicacion"] = new SelectList(_context.Ubicacions, "IdUbicacion", "IdUbicacion", libro.IdUbicacion);
            return View(libro);
        }

        // GET: Libros/Delete/5
        [Authorize(Roles = RolesApp.Gerente)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libro = await _context.Libros
                .Include(l => l.IdCategoriaNavigation)
                .Include(l => l.IdUbicacionNavigation)
                .FirstOrDefaultAsync(m => m.IdLibro == id);
            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }

        // POST: Libros/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesApp.Gerente)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LibroExists(int id)
        {
            return _context.Libros.Any(e => e.IdLibro == id);
        }
    }
}