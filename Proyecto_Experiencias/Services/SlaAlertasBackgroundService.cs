using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Models;

namespace Proyecto_Experiencias.Services
{
    public class SlaAlertasBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SlaAlertasBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await VerificarOrdenesYGenerarAlertas(stoppingToken);
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }

        private async Task VerificarOrdenesYGenerarAlertas(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AlmacenLibrosContext>();
            var ahora = DateTime.Now;

            var ordenesActivas = await context.MensajesInternos
                .Where(m => m.EstadoOrden != "Completada"
                         && m.EstadoOrden != "Derivada"
                         && m.FechaLimiteSLA != null)
                .ToListAsync(ct);

            foreach (var orden in ordenesActivas)
            {
                var tiempoTotal = orden.FechaLimiteSLA!.Value - orden.Fecha;
                if (tiempoTotal.TotalMinutes <= 0) continue;

                var tiempoTranscurrido = ahora - orden.Fecha;
                double porcentajeConsumido = tiempoTranscurrido.TotalMinutes / tiempoTotal.TotalMinutes;

                // 1. Alerta Preventiva (75 % del tiempo transcurrido)
                if (porcentajeConsumido >= 0.75 && porcentajeConsumido < 1.0 && !orden.AlertaPreventivaEnviada)
                {
                    orden.AlertaPreventivaEnviada = true;

                    context.Auditoria.Add(new Auditorium
                    {
                        UsuarioCorreo = orden.ParaCorreo,
                        Accion = "ALERTA_SLA_PREVENTIVA",
                        Detalle = $"Orden '{orden.Asunto}' alcanzó el 75 % de su tiempo límite ({orden.FechaLimiteSLA:dd/MM/yyyy HH:mm}).",
                        Fecha = ahora
                    });
                }

                // 2. Alerta Crítica (100 % del tiempo excedido)
                if (ahora > orden.FechaLimiteSLA.Value && !orden.AlertaCriticaEnviada)
                {
                    orden.EstadoOrden = "Vencida";
                    orden.AlertaCriticaEnviada = true;

                    context.Auditoria.Add(new Auditorium
                    {
                        UsuarioCorreo = orden.ParaCorreo,
                        Accion = "ALERTA_SLA_VENCIDO",
                        Detalle = $"Orden '{orden.Asunto}' excedió el tiempo límite ({orden.FechaLimiteSLA:dd/MM/yyyy HH:mm}).",
                        Fecha = ahora
                    });
                }
            }

            await context.SaveChangesAsync(ct);
        }
    }
}