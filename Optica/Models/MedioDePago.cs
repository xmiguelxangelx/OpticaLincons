using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    // Nota: El nombre del archivo coincide con el nombre de la tabla SQL
    public class MedioDePago
    {
        [Key]
        public int IdMedioDePago { get; set; }

        public string Descripcion { get; set; }
    }
}
