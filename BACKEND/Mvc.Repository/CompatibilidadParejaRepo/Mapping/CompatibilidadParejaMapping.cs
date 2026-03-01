using DbModel.demoDb;
using DtoModel.Persona;
using System.Collections.Generic;
using System.Linq;

namespace Mvc.Repository.CompatibilidadParejaRepo.Mapping
{
    public static class CompatibilidadParejaMapping
    {
        public static CompatibilidadParejaDto ToDto(this CompatibilidadPareja compatibilidad)
        {
            return new CompatibilidadParejaDto
            {
                Id = compatibilidad.Id,
                IdPersona = compatibilidad.IdPersona,
                NombrePareja = compatibilidad.NombrePareja,
                IdSignoPareja = compatibilidad.IdSignoPareja,
                PorcentajeCompatibilidad = compatibilidad.PorcentajeCompatibilidad,
                UserCreate = compatibilidad.UserCreate,
                UserUpdate = compatibilidad.UserUpdate,
                DateCreated = compatibilidad.DateCreated,
                DateUpdate = compatibilidad.DateUpdate
            };
        }

        public static CompatibilidadPareja ToEntity(this CompatibilidadParejaDto request)
        {
            return new CompatibilidadPareja
            {
                Id = request.Id,
                IdPersona = request.IdPersona,
                NombrePareja = request.NombrePareja,
                IdSignoPareja = request.IdSignoPareja,
                PorcentajeCompatibilidad = request.PorcentajeCompatibilidad,
                UserCreate = request.UserCreate,
                UserUpdate = request.UserUpdate,
                DateCreated = request.DateCreated,
                DateUpdate = request.DateUpdate
            };
        }

        public static List<CompatibilidadParejaDto> ToDtoList(this List<CompatibilidadPareja> compatibilidades)
        {
            return compatibilidades.Select(c => c.ToDto()).ToList();
        }

        public static List<CompatibilidadPareja> ToEntityList(this List<CompatibilidadParejaDto> dtos)
        {
            return dtos.Select(c => c.ToEntity()).ToList();
        }
    }
}