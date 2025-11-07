using System.ComponentModel.DataAnnotations;

namespace Optica.Models
{
    public class ProveedorCompra
    {
        [Key]
        public int IdProveedorCompra { get; set; }

        public int IdProveedorNit { get; set; }

        public int IdCompra { get; set; }
    }
}
