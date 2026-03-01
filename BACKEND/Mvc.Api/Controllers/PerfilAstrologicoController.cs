using DtoModel.Persona;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.PerfilAstrologicoB;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilAstrologicoController : ControllerBase
    {
        private readonly IPerfilAstrologicoBussnies _bussnies;

        public PerfilAstrologicoController(IPerfilAstrologicoBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<PerfilAstrologicoDto>>> Get()
        {
            return Ok(await _bussnies.GetAll());
        }
    }
}