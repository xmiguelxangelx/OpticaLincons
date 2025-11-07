using System;

namespace Optica.Models
{
    /// <summary>
    /// Mapea a la tabla `tratamiento`.
    /// PK: id_tratamiento (int)
    /// FK: id_diagnostico -> diagnostico(id_diagnostico)
    /// </summary>
    public class Tratamiento
    {
        public int IdTratamiento { get; set; }         // id_tratamiento (PK)

        public DateTime? FechaEdicion { get; set; }     // fecha_edicion (date)
        public string? DetallesTratamiento { get; set; } // detalles_tratamiento (text)
        public string? Indicaciones { get; set; }       // indicaciones (text)

        public int IdDiagnostico { get; set; }          // FK a diagnostico
        public Diagnostico? Diagnostico { get; set; }   // navegación (N:1)
    }
}
