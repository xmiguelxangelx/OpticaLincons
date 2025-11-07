using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("venta")]
    public class Venta
    {
        [Key]
        [Column("id_venta")]
        public int IdVenta { get; set; }

        [Column("fecha", TypeName = "date")]
        public DateTime? Fecha { get; set; }

        [Column("total")]
        public decimal Total { get; set; }

        [Column("abono")]
        public decimal Abono { get; set; }

        [Column("fecha_entrega", TypeName = "date")]
        public DateTime? FechaEntrega { get; set; }

        [Column("id_usuariopaciente")]
        public long IdUsuarioPaciente { get; set; }  // FK → Persona.IdPersona

        [Column("id_usuarioempleado")]
        public long IdUsuarioEmpleado { get; set; }  // FK → Persona.IdPersona

        public Persona UsuarioPaciente { get; set; }
        public Persona UsuarioEmpleado { get; set; }
    }
}
