using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using proyecto_Practica01_;
using proyecto_Practica01_.Data.Implementations;
using proyecto_Practica01_.Data.Interfaces;
using proyecto_Practica01_.Domain;
using proyectoPractica01.Services;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                       DetalleService detalleService = new DetalleService();
            // 
            //             DetalleFactura det = new DetalleFactura()
            //             {
            //                 idFactura = 1,
            //                 idArticulo = 1,
            //                 cantidad = 2
            //             };
            // 
            //             bool resultCreate = detalleService.SaveDetalle(det);
            //             Console.WriteLine(resultCreate);

//             List<DetalleFactura> detalles = detalleService.GetDetalles();
//             foreach (var detalle in detalles)
//             {
//                 Console.WriteLine(detalle);
//             }
            
            /*bool resultDelete = detalleService.DeleteDetalle(9);*/


            



        }
    }
}
