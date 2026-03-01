using DtoModel.Persona;
using Mvc.Repository.PerfilAstrologicoRepo.Contratos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies.PerfilAstrologicoB
{
    public class PerfilAstrologicoBussnies : IPerfilAstrologicoBussnies
    {
        private readonly IPerfilAstrologicoRepository _repo;

        public PerfilAstrologicoBussnies(IPerfilAstrologicoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<PerfilAstrologicoDto>> GetAll()
        {
            List<PerfilAstrologicoDto> lista = await _repo.GetAll();
            return lista;
        }
    }
}