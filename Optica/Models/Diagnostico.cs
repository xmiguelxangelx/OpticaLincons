using System.ComponentModel.DataAnnotations;

namespace optica.Models
{
    public class Diagnostico
    {
        [Key]
        public int IdDiagnostico { get; set; }

        public DateTime? FechaEdicion { get; set; }
        public string Descripcion { get; set; }
        public string Observaciones { get; set; }

        // Clave foránea
        public int? IdHistoriaclinica { get; set; }
    }
}
