namespace Proyecto_Experiencias.Models
{
    public class DashboardViewModel
    {
        public int TotalTitulos { get; set; }
        public int TotalUnidades { get; set; }
        public int SinUbicacion { get; set; }
        public int TrasladosHoy { get; set; }
        public List<CategoriaStock> PorCategoria { get; set; } = new();
        public List<Movimiento> Recientes { get; set; } = new();
        public List<Libro> StockBajo { get; set; } = new();
    }

    public class CategoriaStock
    {
        public string Nombre { get; set; } = "";
        public int Unidades { get; set; }
    }
}