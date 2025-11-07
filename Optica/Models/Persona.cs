using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("persona")]
    public class Persona
    {
        [Key]
        [Column("id_persona")]
        public long IdPersona { get; set; }

        [Column("tipo_documento", TypeName = "varchar(20)")]
        [Required]
        public string TipoDocumento { get; set; }

        [Column("documento", TypeName = "varchar(20)")]
        [Required]
        public string Documento { get; set; }

        [Column("primer_nombre", TypeName = "varchar(45)")]
        [Required]
        public string PrimerNombre { get; set; }

        [Column("segundo_nombre", TypeName = "varchar(45)")]
        public string? SegundoNombre { get; set; }   // ✔ Nullable

        [Column("primer_apellido", TypeName = "varchar(45)")]
        [Required]
        public string PrimerApellido { get; set; }

        [Column("segundo_apellido", TypeName = "varchar(45)")]
        public string? SegundoApellido { get; set; } // ✔ Nullable

        [Column("correo", TypeName = "varchar(100)")]
        [Required, EmailAddress]
        public string Correo { get; set; }

        [Column("clave", TypeName = "varchar(255)")]
        [Required, DataType(DataType.Password)]
        public string Clave { get; set; }   // 🔑 importante para login

        [Column("telefono", TypeName = "varchar(10)")]
        public string? Telefono { get; set; }        // ✔ Nullable

        [Column("direccion", TypeName = "varchar(150)")]
        public string? Direccion { get; set; }       // ✔ Nullable

        [Column("fecha_nacimiento", TypeName = "date")]
        public DateTime? FechaNacimiento { get; set; } // ✔ Nullable

        [Column("activo")]
        public bool Activo { get; set; }

        [Column("rol", TypeName = "varchar(20)")]
        [Required]
        public string Rol { get; set; }
    }
}
