using DbModel.demoDb;
using DtoModel.Persona;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.PersonaRepo.Contratos;
using Mvc.Repository.PersonaRepo.Mapping;
using System; // <-- Necesario para usar Random()
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mvc.Repository.PersonaRepo.Implementacion
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly _demoContext _db;

        public PersonaRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<PersonaDto> Create(PersonaDto request)
        {
            // 1. Guardamos la Persona primero para que la Base de Datos le genere su ID (Identity)
            Persona person = PersonaMapping.ToEntity(request);
            await _db.Persona.AddAsync(person);
            await _db.SaveChangesAsync(); // Aquí person.Id ya recibe su valor

            // 2. Guardamos el Perfil Astrológico (si el usuario eligió un signo válido)
            if (request.IdSignoZodiacal.HasValue && request.IdSignoZodiacal > 0)
            {
                var perfil = new PerfilAstrologico
                {
                    IdPersona = person.Id,
                    IdSignoZodiacal = request.IdSignoZodiacal.Value,
                    UserCreate = request.UserCreate,
                    DateCreated = DateTime.Now
                };
                await _db.PerfilAstrologico.AddAsync(perfil);
            }

            // 3. Guardamos la Compatibilidad y calculamos el % aleatorio
            if (!string.IsNullOrEmpty(request.NombrePareja) && request.IdSignoPareja.HasValue && request.IdSignoPareja > 0)
            {
                // 🔥 LA MAGIA: Generamos un número aleatorio entre 1 y 100
                Random random = new Random();
                int porcentajeAleatorio = random.Next(1, 101);

                var compatibilidad = new CompatibilidadPareja
                {
                    IdPersona = person.Id,
                    NombrePareja = request.NombrePareja,
                    IdSignoPareja = request.IdSignoPareja.Value,
                    PorcentajeCompatibilidad = porcentajeAleatorio, // Se asigna el cálculo sorpresa
                    UserCreate = request.UserCreate,
                    DateCreated = DateTime.Now
                };
                await _db.CompatibilidadPareja.AddAsync(compatibilidad);
            }

            // Guardamos los cambios de las tablas hijas
            await _db.SaveChangesAsync();

            request.Id = person.Id;
            return request;
        }

        public async Task Delete(int id)
        {
            // IMPORTANTE: Primero borramos a los "hijos" para evitar el error de Llaves Foráneas (Foreign Key) en DBeaver
            await _db.PerfilAstrologico.Where(x => x.IdPersona == id).ExecuteDeleteAsync();
            await _db.CompatibilidadPareja.Where(x => x.IdPersona == id).ExecuteDeleteAsync();

            // Finalmente borramos a la Persona
            await _db.Persona.Where(x => x.Id == id).ExecuteDeleteAsync();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<PersonaDto>> GetAll()
        {
            // Hacemos un LEFT JOIN con las otras dos tablas para traer toda la info junta
            var query = from p in _db.Persona
                        join pa in _db.PerfilAstrologico on p.Id equals pa.IdPersona into paGroup
                        from pa in paGroup.DefaultIfEmpty()
                        join cp in _db.CompatibilidadPareja on p.Id equals cp.IdPersona into cpGroup
                        from cp in cpGroup.DefaultIfEmpty()
                        select new PersonaDto
                        {
                            Id = p.Id,
                            IdTipoDocumento = p.IdTipoDocumento,
                            Nombres = p.Nombres,
                            ApellidoPaterno = p.ApellidoPaterno,
                            ApellidoMaterno = p.ApellidoMaterno,
                            Direccion = p.Direccion,
                            Telefono = p.Telefono,
                            UserCreate = p.UserCreate,
                            UserUpdate = p.UserUpdate,
                            DateCreated = p.DateCreated,
                            DateUpdate = p.DateUpdate,

                            // Rescatamos los datos de las tablas unidas (si es que existen)
                            IdSignoZodiacal = pa != null ? pa.IdSignoZodiacal : null,
                            NombrePareja = cp != null ? cp.NombrePareja : null,
                            IdSignoPareja = cp != null ? cp.IdSignoPareja : null,
                            PorcentajeCompatibilidad = cp != null ? cp.PorcentajeCompatibilidad : null
                        };

            return await query.ToListAsync();
        }

        public async Task<PersonaDto?> GetById(int id)
        {
            var query = from p in _db.Persona
                        where p.Id == id
                        join pa in _db.PerfilAstrologico on p.Id equals pa.IdPersona into paGroup
                        from pa in paGroup.DefaultIfEmpty()
                        join cp in _db.CompatibilidadPareja on p.Id equals cp.IdPersona into cpGroup
                        from cp in cpGroup.DefaultIfEmpty()
                        select new PersonaDto
                        {
                            Id = p.Id,
                            IdTipoDocumento = p.IdTipoDocumento,
                            Nombres = p.Nombres,
                            ApellidoPaterno = p.ApellidoPaterno,
                            ApellidoMaterno = p.ApellidoMaterno,
                            Direccion = p.Direccion,
                            Telefono = p.Telefono,
                            UserCreate = p.UserCreate,
                            UserUpdate = p.UserUpdate,
                            DateCreated = p.DateCreated,
                            DateUpdate = p.DateUpdate,

                            IdSignoZodiacal = pa != null ? pa.IdSignoZodiacal : null,
                            NombrePareja = cp != null ? cp.NombrePareja : null,
                            IdSignoPareja = cp != null ? cp.IdSignoPareja : null,
                            PorcentajeCompatibilidad = cp != null ? cp.PorcentajeCompatibilidad : null
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<PersonaDto> Update(PersonaDto request)
        {
            var person = await _db.Persona.FindAsync(request.Id);
            try
            {
                if (person == null)
                {
                    throw new Exception("Persona no encontrada");
                }

                // 1. Actualizamos la Persona principal
                person.IdTipoDocumento = request.IdTipoDocumento;
                person.Nombres = request.Nombres;
                person.ApellidoPaterno = request.ApellidoPaterno;
                person.ApellidoMaterno = request.ApellidoMaterno;
                person.Direccion = request.Direccion;
                person.Telefono = request.Telefono;
                person.UserUpdate = request.UserUpdate;
                person.DateUpdate = DateTime.Now;

                // 2. Actualizamos o Insertamos el Perfil Astrológico
                if (request.IdSignoZodiacal.HasValue && request.IdSignoZodiacal > 0)
                {
                    var perfil = await _db.PerfilAstrologico.FirstOrDefaultAsync(p => p.IdPersona == person.Id);
                    if (perfil != null)
                    {
                        perfil.IdSignoZodiacal = request.IdSignoZodiacal.Value;
                        perfil.UserUpdate = request.UserUpdate;
                        perfil.DateUpdate = DateTime.Now;
                    }
                    else
                    {
                        perfil = new PerfilAstrologico
                        {
                            IdPersona = person.Id,
                            IdSignoZodiacal = request.IdSignoZodiacal.Value,
                            UserCreate = request.UserUpdate ?? 1,
                            DateCreated = DateTime.Now
                        };
                        await _db.PerfilAstrologico.AddAsync(perfil);
                    }
                }

                // 3. Actualizamos o Insertamos la Compatibilidad de Pareja
                if (!string.IsNullOrEmpty(request.NombrePareja) && request.IdSignoPareja.HasValue && request.IdSignoPareja > 0)
                {
                    var compatibilidad = await _db.CompatibilidadPareja.FirstOrDefaultAsync(c => c.IdPersona == person.Id);
                    if (compatibilidad != null)
                    {
                        // Si cambia de pareja o de signo de pareja, ¡recalculamos el porcentaje!
                        if (compatibilidad.NombrePareja != request.NombrePareja || compatibilidad.IdSignoPareja != request.IdSignoPareja.Value)
                        {
                            Random random = new Random();
                            compatibilidad.PorcentajeCompatibilidad = random.Next(1, 101);
                        }

                        compatibilidad.NombrePareja = request.NombrePareja;
                        compatibilidad.IdSignoPareja = request.IdSignoPareja.Value;
                        compatibilidad.UserUpdate = request.UserUpdate;
                        compatibilidad.DateUpdate = DateTime.Now;
                    }
                    else
                    {
                        Random random = new Random();
                        var nuevaCompatibilidad = new CompatibilidadPareja
                        {
                            IdPersona = person.Id,
                            NombrePareja = request.NombrePareja,
                            IdSignoPareja = request.IdSignoPareja.Value,
                            PorcentajeCompatibilidad = random.Next(1, 101),
                            UserCreate = request.UserUpdate ?? 1,
                            DateCreated = DateTime.Now
                        };
                        await _db.CompatibilidadPareja.AddAsync(nuevaCompatibilidad);
                    }
                }

                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return PersonaMapping.ToDto(person); // Devolvemos el DTO
        }
    }
}