using DbModel.demoDb;
using DtoModel.Persona;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.PerfilAstrologicoRepo.Contratos;
using Mvc.Repository.PerfilAstrologicoRepo.Mapping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository.PerfilAstrologicoRepo.Implementacion
{
    public class PerfilAstrologicoRepository : IPerfilAstrologicoRepository
    {
        private readonly _demoContext _db;

        public PerfilAstrologicoRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<List<PerfilAstrologicoDto>> GetAll()
        {
            List<PerfilAstrologicoDto> res = new List<PerfilAstrologicoDto>();
            List<PerfilAstrologico> data = await _db.PerfilAstrologico.ToListAsync();
            res = PerfilAstrologicoMapping.ToDtoList(data);
            return res;
        }

        public Task<PerfilAstrologicoDto> Create(PerfilAstrologicoDto request) => throw new NotImplementedException();
        public Task Delete(int id) => throw new NotImplementedException();
        public Task<PerfilAstrologicoDto?> GetById(int id) => throw new NotImplementedException();
        public Task<PerfilAstrologicoDto> Update(PerfilAstrologicoDto request) => throw new NotImplementedException();

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}