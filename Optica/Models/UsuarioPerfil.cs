using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace optica.Models
{
    [Table("usuario_perfil")]
    public class UsuarioPerfil
    {
        [Key]
        [Column("id_usuarioperfil")]
        public int IdUsuarioPerfil { get; set; }  // normalmente int(11)

        [Column("id_usuario")]
        public long IdUsuario { get; set; }  // bigint → long
        public virtual Usuario Usuario { get; set; }

        [Column("id_perfil")]
        public int IdPerfil { get; set; }   // int → int
        public virtual Perfil Perfil { get; set; }
    }
}
