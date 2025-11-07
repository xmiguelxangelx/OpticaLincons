using System.ComponentModel.DataAnnotations;

namespace Optica.Models
{
    public class MedioDePago
    {
        [Key]
        public int IdMedioDePago { get; set; }

        [StringLength(45)]
        public string Descripcion { get; set; }
    }
}
