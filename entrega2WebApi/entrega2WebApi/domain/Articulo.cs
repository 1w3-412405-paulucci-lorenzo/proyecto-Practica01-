using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_Practica01_.Domain
{
    public class Articulo
    {
        int idArticulo { get; set; }
        string nombre { get; set; }
        double precioUnitario { get; set; }

        public Articulo() { }
        public Articulo(int idArticulo, string nombre, double precioUnitario)
        {
            this.idArticulo = idArticulo;
            this.nombre = nombre;
            this.precioUnitario = precioUnitario;
        }
        public override string ToString()
        {
            return $"IdArticulo: {idArticulo}, Nombre: {nombre}, PrecioUnitario: {precioUnitario}";
        }
    }
}
