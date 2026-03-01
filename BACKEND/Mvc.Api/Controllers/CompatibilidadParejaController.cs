using DtoModel.Persona;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.CompatibilidadParejaB;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompatibilidadParejaController : ControllerBase
    {
        private readonly ICompatibilidadParejaBussnies _bussnies;

        public CompatibilidadParejaController(ICompatibilidadParejaBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<CompatibilidadParejaDto>>> Get()
        {
            return Ok(await _bussnies.GetAll());
        }
    }
}