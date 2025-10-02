using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class Proveedor
    {
        [Key]
        public int IdProveedorNit { get; set; }
        public string Nombre { get; set; }
        // ... (Puedes agregar el resto de propiedades si quieres)
    }
}
