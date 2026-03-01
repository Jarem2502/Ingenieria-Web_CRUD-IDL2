using DtoModel.Persona;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies.SignoZodiacalB
{
    public interface ISignoZodiacalBussnies
    {
        Task<List<SignoZodiacalDto>> GetAll();
    }
}
