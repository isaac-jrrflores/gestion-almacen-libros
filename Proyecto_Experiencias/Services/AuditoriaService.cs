using Microsoft.AspNetCore.Mvc;
using Proyecto_Experiencias.Models;
namespace Proyecto_Experiencias.Services
{

    public interface IAuditoriaService
{
    void Registrar(string accion, string? detalle = null);
}

public class AuditoriaService : IAuditoriaService
{
    private readonly AlmacenLibrosContext _context;
    private readonly IHttpContextAccessor _http;

    public AuditoriaService(AlmacenLibrosContext context, IHttpContextAccessor http)
    {
        _context = context;
        _http = http;
    }

    public void Registrar(string accion, string? detalle = null)
    {
        _context.Set<Auditorium>().Add(new Auditorium
        {
            UsuarioCorreo = _http.HttpContext?.User?.Identity?.Name,
            Accion = accion,
            Detalle = detalle,
            Fecha = DateTime.Now
        });
    }
    }
    }