using System.ComponentModel.DataAnnotations;

namespace Optica.Models
{
    public class ProductoCompra
    {
        [Key]
        public int IdProductoCompra { get; set; }

        public int IdProducto { get; set; }

        public int IdCompra { get; set; }

        public int Cantidad { get; set; }
    }
}
