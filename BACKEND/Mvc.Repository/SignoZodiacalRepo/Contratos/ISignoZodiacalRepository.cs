using DtoModel.Persona;
using Mvc.Repository.General.Contratos;
using System;

namespace Mvc.Repository.SignoZodiacalRepo.Contratos
{
    public interface ISignoZodiacalRepository : ICrudRepository<SignoZodiacalDto>, IDisposable
    {
    }
}