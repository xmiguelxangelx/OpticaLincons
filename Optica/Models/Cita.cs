using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("cita")]
    public class Cita
    {
        [Key]
        [Column("id_cita")]
        public int IdCita { get; set; }

        [Column("fecha", TypeName = "date")]
        public DateTime? Fecha { get; set; }

        [Column("hora", TypeName = "time")]
        public TimeSpan? Hora { get; set; }

        [Column("motivo", TypeName = "varchar(255)")]
        public string Motivo { get; set; }

        [Column("estado", TypeName = "varchar(45)")]
        public string Estado { get; set; }

        [Column("id_usuariopaciente")]
        public long IdUsuarioPaciente { get; set; }  // FK → Persona

        [Column("id_usuarioempleado")]
        public long IdUsuarioEmpleado { get; set; }  // FK → Persona

        [Column("id_historiaclinica")]
        public int IdHistoriaClinica { get; set; }

        public Persona UsuarioPaciente { get; set; }
        public Persona UsuarioEmpleado { get; set; }
        public HistoriaClinica HistoriaClinica { get; set; }
    }
}
