using DbModel.demoDb;
using DtoModel.Persona;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.CompatibilidadParejaRepo.Contratos;
using Mvc.Repository.CompatibilidadParejaRepo.Mapping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository.CompatibilidadParejaRepo.Implementacion
{
    public class CompatibilidadParejaRepository : ICompatibilidadParejaRepository
    {
        private readonly _demoContext _db;

        public CompatibilidadParejaRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<List<CompatibilidadParejaDto>> GetAll()
        {
            List<CompatibilidadParejaDto> res = new List<CompatibilidadParejaDto>();
            List<CompatibilidadPareja> data = await _db.CompatibilidadPareja.ToListAsync();
            res = CompatibilidadParejaMapping.ToDtoList(data);
            return res;
        }

        public Task<CompatibilidadParejaDto> Create(CompatibilidadParejaDto request) => throw new NotImplementedException();
        public Task Delete(int id) => throw new NotImplementedException();
        public Task<CompatibilidadParejaDto?> GetById(int id) => throw new NotImplementedException();
        public Task<CompatibilidadParejaDto> Update(CompatibilidadParejaDto request) => throw new NotImplementedException();

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}