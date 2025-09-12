using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_Practica01_.Domain
{
    public class Factura
    {
        int Id { get; set; }
        DateTime fecha { get; set; }
        int idFormaPago { get; set; }
        string cliente { get; set; }

        public Factura(int id, DateTime fecha, int idFormaPago, string cliente)
        {
            Id = id;
            this.fecha = fecha;
            this.idFormaPago = idFormaPago;
            this.cliente = cliente;
        }
        public Factura()
        {
        }

        public override string ToString()
        {
            return $"Id: {Id}, Fecha: {fecha}, IdFormaPago: {idFormaPago}, Cliente: {cliente}";
        }
    }
}
