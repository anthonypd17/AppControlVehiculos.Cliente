using AppControlVehiculos.Negocio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppControlVehiculos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {


        private readonly IMarcaNegocio _repositorio;

        public MarcaController(IMarcaNegocio repositorio)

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
