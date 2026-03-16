using System;
using System.Collections.Generic;

namespace SistemaFarmacia.Entity;

public partial class Formaspago
{
    public int IdFormPago { get; set; }

    public string? FormPago { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}


/*
********************************************************************************************
Representa la tabla donde se guardan las opciones de pago (ej. Efectivo, Tarjeta).
Sirve para que al final del dia, el dueño pueda saber cuanto dinero 
hay en efectivo y cuanto debe haber en las cuentas bancarias.

CONEXIONES CLAVE:
1. Venta: Cada venta debe estar amarrada a una forma de pago obligatoriamente para 
   que la contabilidad cuadre.
********************************************************************************************
*/