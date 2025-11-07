using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Optica.Models
{
    [Table("proveedor")]
    public class Proveedor
    {
        [Key]
        [Column("id_proveedor_nit")]
        public int IdProveedorNit { get; set; }  // INT(11) → int

        [Column("nombre", TypeName = "varchar(45)")]
        public string Nombre { get; set; }

        [Column("direccion", TypeName = "varchar(150)")]
        public string Direccion { get; set; }

        [Column("telefono")]
        public long? Telefono { get; set; } // BIGINT(20) → long

        [Column("correo", TypeName = "varchar(45)")]
        public string Correo { get; set; }

        [Column("activo")]
        public bool Activo { get; set; }

        public ICollection<Compra> Compras { get; set; }
    }
}
