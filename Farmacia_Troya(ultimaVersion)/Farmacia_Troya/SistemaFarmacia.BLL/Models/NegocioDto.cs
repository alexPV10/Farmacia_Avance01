using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFarmacia.BLL.Models
{
    public class NegocioDto
    {
        public int IdNegocio { get; set; }
        public string NombreComercial { get; set; }
        public string RazonSocial { get; set; }
        public string Nit { get; set; }
        public string Nrc { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Giro { get; set; }
        public decimal Impuesto { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        // nombre del usuario que realizo la ultima actualizacion
        public string NombreActualizadoPor { get; set; }
    }


    public class NegocioResponseDto
    {
        // indica si la operacion fue exitosa o no
        public bool Estado { get; set; }
        // mensaje descriptivo del resultado
        public string Mensaje { get; set; }
        // objeto con los datos guardados
        public NegocioDto Objeto { get; set; }
    }
}