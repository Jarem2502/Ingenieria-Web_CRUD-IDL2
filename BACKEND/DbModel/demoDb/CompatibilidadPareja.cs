using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DbModel.demoDb;

[Table("compatibilidad_pareja")]
public partial class CompatibilidadPareja
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_persona")]
    public int IdPersona { get; set; }

    [Column("nombre_pareja")]
    [StringLength(100)]
    public string NombrePareja { get; set; } = null!;

    [Column("id_signo_pareja")]
    public int IdSignoPareja { get; set; }

    [Column("porcentaje_compatibilidad")]
    public int PorcentajeCompatibilidad { get; set; }

    [Column("user_create")]
    public int UserCreate { get; set; }

    [Column("user_update")]
    public int? UserUpdate { get; set; }

    [Column("date_created", TypeName = "timestamp")]
    public DateTime? DateCreated { get; set; }

    [Column("date_update", TypeName = "timestamp")]
    public DateTime? DateUpdate { get; set; }
}