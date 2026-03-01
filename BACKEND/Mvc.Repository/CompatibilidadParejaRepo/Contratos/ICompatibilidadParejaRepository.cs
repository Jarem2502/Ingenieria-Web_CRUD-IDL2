using DtoModel.Persona;
using Mvc.Repository.General.Contratos;
using System;

namespace Mvc.Repository.CompatibilidadParejaRepo.Contratos
{
    public interface ICompatibilidadParejaRepository : ICrudRepository<CompatibilidadParejaDto>, IDisposable
    {
    }
}