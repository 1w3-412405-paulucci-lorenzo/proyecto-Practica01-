using entrega2WebApi.Dto;
using proyecto_Practica01_.Data.Helpers;
using proyecto_Practica01_.Data.Implementations;
using proyecto_Practica01_.Data.Interfaces;
using proyecto_Practica01_.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace proyectoPractica01.Services
{
    public class DetalleService
    {
       
            // Referencia al repositorio de productos a través de su interfaz
            // Esto permite cambiar la implementación del repositorio sin afectar el servicio
            private IDetalleRepository _repository;
            public DetalleService()
            {
                _repository = new DetalleRepository();
            }

            public List<DetalleFactura> GetDetalles()
            {
                return _repository.GetAll();
            }

            public DetalleFactura GetDetalleById(int id)
            {
                return _repository.GetById(id);
            }

            public bool SaveDetalle(DetalleFacturaDto det)
            {
            var detalleFactura = new DetalleFactura
            {
                idFactura = det.idFactura,
                idArticulo = det.idArticulo,
                cantidad = det.cantidad
            }; 
                
                var rta = _repository.Save(detalleFactura);
                if (rta == false) Console.WriteLine("No se pudo guardar el detalle");
                else Console.WriteLine("Detalle guardado exitosamente");
                return rta;
            }

            public bool SaveDetalle(DetalleFactura det)
            {

            var rta = _repository.Save(det);
            if (rta == false) Console.WriteLine("No se pudo guardar el detalle");
            else Console.WriteLine("Detalle guardado exitosamente");
            return rta;
             }

        public bool DeleteDetalle(int id)
            {
                var rta = _repository.Delete(id);
                if(rta == false) Console.WriteLine("No se pudo eliminar el detalle");
                else Console.WriteLine("Detalle eliminado exitosamente");
                return rta;

            }

     }
    
}
