namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMMarca
    {
        public int IdMarca { get; set; }

        public string? NombreMarca { get; set; }
    }
}



/*
********************************************************************************************
Es una version ligera de la entidad Marca, diseñada exclusivamente para la capa de 
presentacion. Su objetivo es transportar solo los datos necesarios (ID y Nombre) 
entre la vista y el controlador, evitando exponer informacion innecesaria de la base de datos.

CONEXIONES CLAVE:
1. MarcasController: Lo recibe desde la vista al crear o editar una marca.
2. AutoMapper: Se usa para convertir este ViewModel en una Entidad "Marca" real.
3. Marcas/Index.cshtml: Se utiliza para llenar las filas de la tabla de marcas en la web.
********************************************************************************************
*/