using DbModel.demoDb;
using DtoModel.Persona;
using System.Collections.Generic;
using System.Linq;

namespace Mvc.Repository.SignoZodiacalRepo.Mapping
{
    public static class SignoZodiacalMapping
    {
        public static SignoZodiacalDto ToDto(this SignoZodiacal signo)
        {
            return new SignoZodiacalDto
            {
                Id = signo.Id,
                Nombre = signo.Nombre,
                Elemento = signo.Elemento
            };
        }

        public static SignoZodiacal ToEntity(this SignoZodiacalDto request)
        {
            return new SignoZodiacal
            {
                Id = request.Id,
                Nombre = request.Nombre,
                Elemento = request.Elemento
            };
        }

        public static List<SignoZodiacalDto> ToDtoList(this List<SignoZodiacal> signos)
        {
            return signos.Select(s => s.ToDto()).ToList();
        }

        public static List<SignoZodiacal> ToEntityList(this List<SignoZodiacalDto> dtos)
        {
            return dtos.Select(s => s.ToEntity()).ToList();
        }
    }
}