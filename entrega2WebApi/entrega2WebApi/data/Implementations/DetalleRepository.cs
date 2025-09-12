using proyecto_Practica01_.Data.Interfaces;
using proyecto_Practica01_.Domain;
using proyecto_Practica01_.Data.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using entrega2WebApi.Dto;

namespace proyecto_Practica01_.Data.Implementations
{
    public class DetalleRepository : IDetalleRepository
    {
      
        public bool Delete(int id)
        {
          
            // Preparar parámetros
            List<SpParameter> param = new List<SpParameter>()
            {
                new SpParameter()
                {
                    Name = "@idDetalleFactura",
                    Valor = id
                }
            };

            // Eliminamos el registro correspondiente a través del SP
            return DataHelper.GetInstance().ExecuteSpDml("sp_EliminarDetalleFactura", param);
        
        }

        public List<DetalleFactura> GetAll()
        {
            List<DetalleFactura> lst = new List<DetalleFactura>();

            // Traer registros de la BD
            var dt = DataHelper.GetInstance().ExecuteSpQuery("sp_RecuperarProductos");

            // Mapear cada DataRow a un Product
            foreach (DataRow row in dt.Rows)
            {
                DetalleFactura det = new DetalleFactura();
                det.idDetalleFactura = (int)row["idDetalleFactura"];
                det.idFactura = (int)row["idFactura"];
                det.idArticulo = (int)row["idArticulo"];
                det.cantidad = (int)row["cantidad"];
                lst.Add(det);
            }

            return lst;
        }

        public DetalleFactura GetById(int id)
        {

            // Preparar parámetros
            List<SpParameter> param = new List<SpParameter>()
            {
                new SpParameter()
                {
                    Name = "@idDetalleFactura",
                    Valor = id
                }
            };

            // Traemos el registro correspondiente a través del SP
            var dt = DataHelper.GetInstance().ExecuteSpQuery("sp_GetById", param);

            // Si vino un registro, lo mapeamos a Product y lo retornamos
            if (dt != null && dt.Rows.Count > 0)
            {
                DetalleFactura det = new DetalleFactura()
                {
                    idDetalleFactura = (int)dt.Rows[0][0],
                    idFactura = (int)dt.Rows[0][1],
                    idArticulo = (int)dt.Rows[0][2],
                    cantidad = (int)dt.Rows[0][3]
                };

                return det;
            }

            return null;
        }

        public bool Save(DetalleFactura detalleFactura)
        {
            bool exito;

            // Preparar parámetros
            List<SpParameter> param = new List<SpParameter>()
            {
               
                new SpParameter()
                {
                    Name = "@idFactura",
                    Valor = detalleFactura.idFactura
                },
                new SpParameter()
                {
                    Name = "@idArticulo",
                    Valor = detalleFactura.idArticulo
                },
                new SpParameter()
                {
                    Name = "@cantidad",
                    Valor = detalleFactura.cantidad
                }
            };

            exito = DataHelper.GetInstance().ExecuteSpDml("sp_GuardarDetalle", param);

            return exito;
        }


    }
    
}
