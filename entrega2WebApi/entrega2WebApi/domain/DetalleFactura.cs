using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_Practica01_.Domain
{
    public class DetalleFactura
    {
        public int idDetalleFactura { get; set; }
        public int idFactura { get; set; }
        public int idArticulo { get; set; }
        public int cantidad { get; set; }

        public DetalleFactura() { }
        public DetalleFactura(int idFactura, int idArticulo, int cantidad)
        {
            this.idFactura = idFactura;
            this.idArticulo = idArticulo;
            this.cantidad = cantidad;
        }
        
        public DetalleFactura(int idDetalleFactura, int idFactura, int idArticulo, int cantidad)
        {
            this.idDetalleFactura = idDetalleFactura;
            this.idFactura = idFactura;
            this.idArticulo = idArticulo;
            this.cantidad = cantidad;
        }

        public override string ToString()
        {
            return $"IdDetalleFactura: {idDetalleFactura}, IdFactura: {idFactura}, IdArticulo: {idArticulo}, Cantidad: {cantidad}";
        }
    }
}
