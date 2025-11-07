using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("producto_venta")]
    public class ProductoVenta
    {
        [Key]
        [Column("id_productoventa")]
        public int IdProductoVenta { get; set; }

        [Column("id_venta")]
        public int IdVenta { get; set; }

        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        [NotMapped] // Si NO tienes el campo precio_unitario en la BD, quitarlo del modelo o marcar NotMapped
        public double? PrecioUnitario { get; set; }

        public Venta Venta { get; set; }
        public Producto Producto { get; set; }
    }
}
