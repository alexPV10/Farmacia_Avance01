using System;

namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMProducto
    {
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public string? Descripcion { get; set; }
        public string? Ubicacion { get; set; }
        public int? IdMarca { get; set; }
        public string? NombreMarca { get; set; }
        public int? IdPresentacion { get; set; }
        public string? NombrePresentacion { get; set; }

        // Campos adicionales para el manejo en el Front-End y Automapper
        public int Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public string? FechaVencimiento { get; set; }
        public string? LoteInterno { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeEliminar { get; set; }
    }
}


/*
namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMProducto
    {
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public string? Descripcion { get; set; }
        public string? Ubicacion { get; set; }
        public int? IdMarca { get; set; }
        public string? NombreMarca { get; set; }
        public int? IdPresentacion { get; set; }
        public string? NombrePresentacion { get; set; }

        // ESTOS SON LOS CAMPOS QUE FALTABAN PARA QUE EL AUTOMAPPER NO DE ERROR
        public int Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public string? FechaVencimiento { get; set; }
        public string? LoteInterno { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeEliminar { get; set; }
    }
}

*/