using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_Practica01_.Domain
{
    public class FormaPago
    {
        int idFormaPago { get; set; }
        string nombre { get; set; }
        public FormaPago() { }
        public FormaPago(int idFormaPago, string nombre)
        {
            this.idFormaPago = idFormaPago;
            this.nombre = nombre;
        }
        public override string ToString()
        {
            return $"IdFormaPago: {idFormaPago}, Descripcion: {nombre}";
        }
    }
}
