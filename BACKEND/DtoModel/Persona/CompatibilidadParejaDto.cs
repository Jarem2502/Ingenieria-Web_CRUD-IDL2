using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DtoModel.Persona
{
    public class CompatibilidadParejaDto
    {
        public int Id { get; set; }
        public int IdPersona { get; set; }
        public string NombrePareja { get; set; } = null!;
        public int IdSignoPareja { get; set; }
        public int PorcentajeCompatibilidad { get; set; }
        public int UserCreate { get; set; }
        public int? UserUpdate { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateUpdate { get; set; }
    }
}