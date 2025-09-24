using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;
using static ApiComandero.Models.Comandas;

namespace ApiComandero.Controllers
{
    [ApiController]
    //[Route("[controller]")]
    public class Comandas : ControllerBase
    {

        [HttpPost]
        [Route("guardarParam")]
        [EnableCors("MyCors")]
        public ActionResult Post([FromBody] Impresoras i) 
        {
            try
            {
                // Ruta del archivo. Asegúrate de que la aplicación tenga permisos de escritura en esta ruta.
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "param.ini");
                // Borrar el archivo si ya existe
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                // Usar StreamWriter para escribir el valor al final del archivo
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    foreach (var item in i)
                    {

                        writer.WriteLine($"[{item.id}]" + item.ip+","+item.margen.ToString());

                    }
                }

                return Ok("Valor escrito en el archivo local.");
            }
            catch (Exception ex)
            {
                // Log de la excepción para fines de diagnóstico
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al escribir en el archivo: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("comandarMensaje")]
        [EnableCors("MyCors")]
        public ActionResult Post(IConfiguration configuration, [FromBody] MensXcomanda c)
        {
           
               Imprimir.ImprimirMensaje("//SERVIDOR/COCINA", "COCINA", "Mensaje de Prueba", 10, "Mozo");
            
            return Ok();
        }

        [HttpPost]
        [Route("comandarMesa")]
        [EnableCors("MyCors")]
        public ActionResult Post(IConfiguration configuration, [FromBody] comanda c)
        {

            Imprimir.ImprimirComanda(c);


            return Ok();
        }
    }
}
