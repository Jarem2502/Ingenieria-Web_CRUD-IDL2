using DtoModel.Persona;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies.PerfilAstrologicoB
{
    public interface IPerfilAstrologicoBussnies
    {
        Task<List<PerfilAstrologicoDto>> GetAll();
    }
}