using DbModel.demoDb;
using DtoModel.Persona;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.SignoZodiacalRepo.Contratos;
using Mvc.Repository.SignoZodiacalRepo.Mapping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mvc.Repository.SignoZodiacalRepo.Implementacion
{
    public class SignoZodiacalRepository : ISignoZodiacalRepository
    {
        private readonly _demoContext _db;

        public SignoZodiacalRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<List<SignoZodiacalDto>> GetAll()
        {
            List<SignoZodiacalDto> res = new List<SignoZodiacalDto>();
            List<SignoZodiacal> data = await _db.SignoZodiacal.ToListAsync();
            res = SignoZodiacalMapping.ToDtoList(data);
            return res;
        }

        public Task<SignoZodiacalDto> Create(SignoZodiacalDto request) => throw new NotImplementedException();
        public Task Delete(int id) => throw new NotImplementedException();
        public Task<SignoZodiacalDto?> GetById(int id) => throw new NotImplementedException();
        public Task<SignoZodiacalDto> Update(SignoZodiacalDto request) => throw new NotImplementedException();

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}