using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class ProveedorCompra
    {
        [Key]
        public int IdProveedorcompra { get; set; }

        public int? IdProveedorNit { get; set; }
        public int? IdCompra { get; set; }
    }
}