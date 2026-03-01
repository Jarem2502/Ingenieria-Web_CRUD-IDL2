using DtoModel.Persona;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies.CompatibilidadParejaB
{
    public interface ICompatibilidadParejaBussnies
    {
        Task<List<CompatibilidadParejaDto>> GetAll();
    }
}