using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DtoModel.Persona
{
    public class PersonaDto
    {
        public int Id { get; set; }
        public int IdTipoDocumento { get; set; }
        public string? Nombres { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public int UserCreate { get; set; }
        public int? UserUpdate { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateUpdate { get; set; }

        // --- DATOS ASTROLÓGICOS ---
        public int? IdSignoZodiacal { get; set; }

        // --- DATOS DE COMPATIBILIDAD ---
        public string? NombrePareja { get; set; }
        public int? IdSignoPareja { get; set; }
        public int? PorcentajeCompatibilidad { get; set; }
    }
}