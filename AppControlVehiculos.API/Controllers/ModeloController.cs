using AppControlVehiculos.Negocio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppControlVehiculos.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ModeloController : ControllerBase
    {


        private readonly IModeloNegocio _repositorio;

        public ModeloController(IModeloNegocio repositorio)

        {

            _repositorio = repositorio;


        }


        [HttpGet]

        public async Task<IActionResult> Listar()

        {

            var resultado = await _repositorio.Listar();

            return Ok(resultado);

        }
    }
}
