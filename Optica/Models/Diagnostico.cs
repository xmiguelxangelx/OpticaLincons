using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("diagnostico")]
    public class Diagnostico
    {
        [Key]
        [Column("id_diagnostico")]
        public int IdDiagnostico { get; set; }

        [Column("fecha_edicion", TypeName = "date")]
        [Display(Name = "Fecha de Edición")]
        public DateTime? FechaEdicion { get; set; }

        [Column("descripcion", TypeName = "text")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Column("observaciones", TypeName = "text")]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; }

        [Column("id_historiaclinica")]
        [Display(Name = "Historia Clínica")]
        public int IdHistoriaClinica { get; set; }

        // Relación con HistoriaClinica
        public HistoriaClinica HistoriaClinica { get; set; }
    }
}
