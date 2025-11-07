using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("historiaclinica")]
    public class HistoriaClinica
    {
        [Key]
        [Column("id_historiaclinica")]
        public int IdHistoriaClinica { get; set; }

        [Column("fecha_creacion", TypeName = "date")]
        [Display(Name = "Fecha de Creación")]
        public DateTime? FechaCreacion { get; set; }

        [Column("activo", TypeName = "tinyint(1)")]
        [Display(Name = "Activo")]
        public bool Activo { get; set; }
    }
}
