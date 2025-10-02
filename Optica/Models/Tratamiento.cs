using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class Tratamiento
    {
        [Key]
        public int IdTratamiento { get; set; }

        public DateTime? FechaEdicion { get; set; }
        public string DetallesTratamiento { get; set; }
        public string Indicaciones { get; set; }

        // Clave foránea
        public int? IdDiagnostico { get; set; }
    }
}