using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;
using static ApiComandero.Models.ModelComandas;

namespace ApiComandero.Controllers
{
    [ApiController]
    //[Route("[controller]")]
    public class Comandas : ControllerBase
    {

        [HttpPost]
        [Route("guardarParamSectExp")]
        [EnableCors("MyCors")]
        public ActionResult Post([FromBody] sectoresExped s) 
        {
            try
            {
                // Ruta del archivo. Asegúrate de que la aplicación tenga permisos de escritura en esta ruta.
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "paramSectores.ini");
                // Borrar el archivo si ya existe
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                // Usar StreamWriter para escribir el valor al final del archivo
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    foreach (var item in s)
                    {

                        writer.WriteLine(item.idSector.ToString()+":"+item.descSector+":"+item.combinaComandas.ToString()+
                        ":"+item.idImpresora.ToString()+":" + item.ip+":"+item.cantSaltos.ToString()+":" +item.cantSaltosCut.ToString() +":"+
                        item.margen.ToString()+":"+item.anchoHoja.ToString());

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
        [Route("guardarParamComandas")]
        [EnableCors("MyCors")]
        public ActionResult Post([FromBody] paramComandas p)
        {
            try
            {
                // Ruta del archivo. Asegúrate de que la aplicación tenga permisos de escritura en esta ruta.
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "paramComandas.ini");
                // Borrar el archivo si ya existe
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                // Usar StreamWriter para escribir el valor al final del archivo
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                        writer.WriteLine(p.idImpresoraComandaCentral.ToString() + ":" + p.concatenarGustos.ToString() + ":" +
                        ":" + p.detallarPlatosEnCombina.ToString() + ":" + p.delimitadorEntrada1+":"+p.delimitadorEntrada2+":"+p.delimitadorEntrada3);
                  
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
              Imprimir.ImprimirMensaje(c.descripcion, c.nombre,c.nroMesa,c.idSectorExped);
            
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

        [HttpPost]
        [Route("comandarPrueba")]
        [EnableCors("MyCors")]
        public ActionResult Post(IConfiguration configuration, [FromBody] MensPrueba c)
        {
            Imprimir.ImprimirPrueba(c.descripcion, c.iP, c.cantSaltos, c.margen, c.anchoHoja, c.cantSaltosCut);

            return Ok();
        }

    }
}
