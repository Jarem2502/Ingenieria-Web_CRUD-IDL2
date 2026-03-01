using DtoModel.Persona;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.SignoZodiacalB;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignoZodiacalController : ControllerBase
    {
        private readonly ISignoZodiacalBussnies _bussnies;

        public SignoZodiacalController(ISignoZodiacalBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<SignoZodiacalDto>>> Get()
        {
            return Ok(await _bussnies.GetAll());
        }
    }
}