namespace Proyecto_Experiencias.Models
{
    public static class RolesApp
    {
        public const string Gerente = "Gerente";
        public const string Gestor = "Gestor";
        public const string Organizador = "Organizador";
        public const string Empaquetador = "Empaquetador";

        public const string TodosLosRoles = Gerente + "," + Gestor + "," + Organizador + "," + Empaquetador;
        public const string EditanLibros = Gerente + "," + Gestor + "," + Organizador;
        public const string Supervision = Gerente + "," + Gestor;
        public const string Traslada = Gerente + "," + Gestor + "," + Empaquetador;
    }
}