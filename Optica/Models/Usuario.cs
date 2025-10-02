using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class Usuario
    {
        [Key]
        public long IdUsuario { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(255)]
        public string Clave { get; set; }

        public long IdPersona { get; set; }   // FK hacia Persona
        public Persona Persona { get; set; }  // Navegación simple

        // 👇 Navegación a la tabla puente usuario_perfil
        public ICollection<UsuarioPerfil> UsuarioPerfiles { get; set; } = new List<UsuarioPerfil>();
    }
}
