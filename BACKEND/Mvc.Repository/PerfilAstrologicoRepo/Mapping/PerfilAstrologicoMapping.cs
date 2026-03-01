using DbModel.demoDb;
using DtoModel.Persona;
using System.Collections.Generic;
using System.Linq;

namespace Mvc.Repository.PerfilAstrologicoRepo.Mapping
{
    public static class PerfilAstrologicoMapping
    {
        public static PerfilAstrologicoDto ToDto(this PerfilAstrologico perfil)
        {
            return new PerfilAstrologicoDto
            {
                Id = perfil.Id,
                IdPersona = perfil.IdPersona,
                IdSignoZodiacal = perfil.IdSignoZodiacal,
                UserCreate = perfil.UserCreate,
                UserUpdate = perfil.UserUpdate,
                DateCreated = perfil.DateCreated,
                DateUpdate = perfil.DateUpdate
            };
        }

        public static PerfilAstrologico ToEntity(this PerfilAstrologicoDto request)
        {
            return new PerfilAstrologico
            {
                Id = request.Id,
                IdPersona = request.IdPersona,
                IdSignoZodiacal = request.IdSignoZodiacal,
                UserCreate = request.UserCreate,
                UserUpdate = request.UserUpdate,
                DateCreated = request.DateCreated,
                DateUpdate = request.DateUpdate
            };
        }

        public static List<PerfilAstrologicoDto> ToDtoList(this List<PerfilAstrologico> perfiles)
        {
            return perfiles.Select(p => p.ToDto()).ToList();
        }

        public static List<PerfilAstrologico> ToEntityList(this List<PerfilAstrologicoDto> dtos)
        {
            return dtos.Select(p => p.ToEntity()).ToList();
        }
    }
}