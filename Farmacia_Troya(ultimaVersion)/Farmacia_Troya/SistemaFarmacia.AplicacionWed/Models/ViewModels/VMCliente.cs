namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMCliente
    {
        public int IdCliente { get; set; }
        public string? Nombre { get; set; }
        public string? Correo { get; set; }
        public string? Dui { get; set; }
        public string? Telefono { get; set; }

        // propiedad calculada para mostrar en listas y selectores
        // combina el nombre con el dui, si no hay dui muestra "Sin DUI"
        public string NombreCompleto => $"{Nombre} - {Dui ?? "Sin DUI"}";
    }
}