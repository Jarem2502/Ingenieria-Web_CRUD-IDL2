using DtoModel.Persona;
using Mvc.Repository.General.Contratos;
using System;

namespace Mvc.Repository.PerfilAstrologicoRepo.Contratos
{
    public interface IPerfilAstrologicoRepository : ICrudRepository<PerfilAstrologicoDto>, IDisposable
    {
    }
}