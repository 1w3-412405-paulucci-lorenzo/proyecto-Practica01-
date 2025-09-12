using entrega2WebApi.Dto;
using Microsoft.AspNetCore.Mvc;
using proyecto_Practica01_.Domain;
using proyectoPractica01.Services;

namespace entrega2WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetalleFacturaController : ControllerBase
    {
        private readonly DetalleService detallleService;

        public DetalleFacturaController(DetalleService DetallleService)
        {
            detallleService = DetallleService;
        }

        [HttpGet]
        [Route("getAll")]

        public IActionResult Get()
        {
            try
            {
                var productList = detallleService.GetDetalles();
                return Ok(productList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete]
        [Route("Delete")]

        public IActionResult Delete([FromBody] int id)
        {

            try
            {
                detallleService.DeleteDetalle(id);
                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save")]

        public IActionResult Save([FromBody] DetalleFacturaDto det)
        {
            try
            {
                detallleService.SaveDetalle(det);
                return Ok(det);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("update")]

        public IActionResult Update([FromBody] DetalleFactura det)
        {
            try
            {
                detallleService.SaveDetalle(det);
                return Ok(det);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
