using SistemaFarmacia.Entity;

namespace SistemaFarmacia.AplicacionWed.Models.ViewModels
{
    public class VMcargo
    {
        public int idCargo { get; set; }

        public string? cargo { get; set; }

        

    }
}

/*
********************************************************************************************
Es una version simplificada de la tabla de cargos. Se usa exclusivamente para 
mostrar los nombres de los puestos en las listas de seleccion (combobox) cuando 
estamos registrando a un nuevo trabajador.

CONEXIONES CLAVE:
1. UsuarioController: Lo usa en el metodo "ListaCargo" para enviar la lista al navegador.
2. JavaScript: Facilita que el usuario elija un cargo mediante su nombre y no por su ID.
********************************************************************************************
*/