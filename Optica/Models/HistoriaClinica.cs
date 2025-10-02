using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace optica.Models
{
    [Table("historiaclinica")]
    public class HistoriaClinica
    {
        [Key]
        [Column("id_historiaclinica")]
        public int IdHistoriaClinica { get; set; }   // PK de la tabla

        [Column("fecha_creacion")]
        public DateTime? FechaCreacion { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;
    }
}
