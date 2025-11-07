using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("producto")]
    public class Producto
    {
        [Key]
        [Column("id_producto")]
        [Display(Name = "ID Producto")]
        public int IdProducto { get; set; }

        [Column("nombre")]
        [Display(Name = "Nombre del Producto")]
        public string Nombre { get; set; }

        [Column("precio", TypeName = "decimal(10,2)")]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Column("stock")]
        [Display(Name = "Stock")]
        public int Stock { get; set; }

        [Column("activo")]
        [Display(Name = "Activo")]
        public bool Activo { get; set; }

        [Column("fecha_actualizacion", TypeName = "date")]
        [Display(Name = "Fecha de Actualización")]
        public DateTime? FechaActualizacion { get; set; }

        public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    }
}
