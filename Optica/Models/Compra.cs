using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("compra")]
    public class Compra
    {
        [Key]
        [Column("id_compra")]
        public int IdCompra { get; set; }

        [Column("fecha_compra", TypeName = "date")]
        public DateTime FechaCompra { get; set; }

        [Column("id_proveedor")]
        public int IdProveedor { get; set; }   // INT → int

        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Column("precio_unitario")]
        public decimal PrecioUnitario { get; set; }

        [Column("total")]
        public decimal Total { get; set; }

        [Column("metodo_pago", TypeName = "varchar(45)")]
        public string MetodoPago { get; set; }

        [Column("estado", TypeName = "varchar(45)")]
        public string Estado { get; set; }

        [Column("observaciones", TypeName = "varchar(255)")]
        public string Observaciones { get; set; }

        public Proveedor Proveedor { get; set; }
        public Producto Producto { get; set; }
    }
}
