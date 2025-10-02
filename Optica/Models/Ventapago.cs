using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace optica.Models
{
    // Nota: Esta es una tabla de relación N:M
    public class Ventapago
    {
        [Key]
        public int IdVentapago { get; set; }

        public int? IdMedioDePago { get; set; }
        public int? IdVenta { get; set; }

        [ForeignKey("IdMedioDePago")]
        public MedioDePago? MedioDePago { get; set; }

        [ForeignKey("IdVenta")]
        public Venta? Venta { get; set; }
    }
}
