using DtoModel.Persona;
using Mvc.Repository.SignoZodiacalRepo.Contratos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Bussnies.SignoZodiacalB
{
    public class SignoZodiacalBussnies : ISignoZodiacalBussnies
    {
        private readonly ISignoZodiacalRepository _repo;

        public SignoZodiacalBussnies(ISignoZodiacalRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<SignoZodiacalDto>> GetAll()
        {
            List<SignoZodiacalDto> lista = await _repo.GetAll();
            return lista;
        }
    }
}