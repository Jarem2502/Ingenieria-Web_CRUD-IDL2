using DtoModel.Persona;
using Mvc.Repository.CompatibilidadParejaRepo.Contratos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies.CompatibilidadParejaB
{
    public class CompatibilidadParejaBussnies : ICompatibilidadParejaBussnies
    {
        private readonly ICompatibilidadParejaRepository _repo;

        public CompatibilidadParejaBussnies(ICompatibilidadParejaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CompatibilidadParejaDto>> GetAll()
        {
            List<CompatibilidadParejaDto> lista = await _repo.GetAll();
            return lista;
        }
    }
}