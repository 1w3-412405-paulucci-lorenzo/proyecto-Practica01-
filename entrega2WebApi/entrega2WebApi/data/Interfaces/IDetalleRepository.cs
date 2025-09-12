using proyecto_Practica01_.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_Practica01_.Data.Interfaces
{
    public interface IDetalleRepository
    {
        List<DetalleFactura> GetAll();
        DetalleFactura GetById(int id);
        bool Save(DetalleFactura detalleFactura);
        bool Delete(int id);
    }
}
