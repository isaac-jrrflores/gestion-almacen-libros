using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Models;

namespace Proyecto_Experiencias.Controllers
{
    public class HomeController : Controller
    {
        private readonly AlmacenLibrosContext _context;

        public HomeController(AlmacenLibrosContext context)
        {
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;

            var vm = new DashboardViewModel
            {
                TotalTitulos = await _context.Set<Libro>().CountAsync(),
                TotalUnidades = await _context.Set<Libro>().SumAsync(l => (int?)l.Stock) ?? 0,
                SinUbicacion = await _context.Set<Libro>().CountAsync(l => l.IdUbicacion == null),
                TrasladosHoy = await _context.Set<Movimiento>().CountAsync(m => m.Fecha >= hoy),

                PorCategoria = await _context.Set<Libro>()
                    .GroupBy(l => l.IdCategoriaNavigation!.Nombre)
                    .Select(g => new CategoriaStock { Nombre = g.Key, Unidades = g.Sum(l => l.Stock) })
                    .OrderByDescending(c => c.Unidades)
                    .Take(6)
                    .ToListAsync(),

                Recientes = await _context.Set<Movimiento>()
                    .Include(m => m.IdLibroNavigation)
                    .Include(m => m.UbicacionOrigenNavigation)
                    .Include(m => m.UbicacionDestinoNavigation)
                    .OrderByDescending(m => m.Fecha)
                    .Take(6)
                    .ToListAsync(),

                StockBajo = await _context.Set<Libro>()
                    .Where(l => l.Stock <= 3)
                    .OrderBy(l => l.Stock)
                    .Take(5)
                    .ToListAsync()
            };

            return View(vm);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}