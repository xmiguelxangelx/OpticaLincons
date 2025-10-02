using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class ProductoCompra
    {
        [Key]
        public int IdProductocompra { get; set; }

        public int? IdProducto { get; set; }
        public int? IdCompra { get; set; }
        public int? Cantidad { get; set; }

        // Propiedades de navegación
        // public virtual Producto Producto { get; set; }
        // public virtual Compra Compra { get; set; }
    }
}
