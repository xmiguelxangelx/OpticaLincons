using System;
using System.ComponentModel.DataAnnotations;

namespace Optica.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string TipoDocumento { get; set; }

        [Required]
        public string Documento { get; set; }

        [Required]
        public string PrimerNombre { get; set; }

        public string SegundoNombre { get; set; }

        [Required]
        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }

        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Clave { get; set; }

        public string Telefono { get; set; }

        public string Direccion { get; set; }

        public DateTime? FechaNacimiento { get; set; }
    }
}
