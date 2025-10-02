using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class ProductoVenta
    {
        [Key]
        public int IdProductoventa { get; set; }

        public int? IdProducto { get; set; }
        public int? IdVenta { get; set; }
        public int? Cantidad { get; set; }

        // Propiedades de navegación
        // public virtual Producto Producto { get; set; }
        // public virtual Venta Venta { get; set; }
    }
}