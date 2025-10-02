using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace optica.Models
{
    [Table("persona")]
    public class Persona
    {
        [Key]
        [Column("id_persona")]
        public long IdPersona { get; set; }   // bigint(20) → long en C#

        [Required]
        [Column("tipo_documento")]
        [StringLength(2)] // enum('CC','TI') → máximo 2 caracteres
        public string TipoDocumento { get; set; }

        [Required]
        [Column("documento")]
        [StringLength(20)]
        public string Documento { get; set; }

        [Required]
        [Column("primer_nombre")]
        [StringLength(45)]
        public string PrimerNombre { get; set; }

        [Column("segundo_nombre")]
        [StringLength(45)]
        public string SegundoNombre { get; set; }

        [Required]
        [Column("primer_apellido")]
        [StringLength(45)]
        public string PrimerApellido { get; set; }

        [Column("segundo_apellido")]
        [StringLength(45)]
        public string SegundoApellido { get; set; }

        [Column("correo")]
        [StringLength(100)]
        public string Correo { get; set; }

        [Column("telefono")]
        public long? Telefono { get; set; }  // bigint(20) → long?

        [Column("direccion")]
        [StringLength(150)]
        public string Direccion { get; set; }

        [Column("fecha_nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Required]
        [Column("rol")]
        [StringLength(20)] // enum('Administrador','Empleado','Optometra','Cliente')
        public string Rol { get; set; }
    }
}
