using Optica.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; }
    public string Clave { get; set; }

    public long IdPersona { get; set; }
    public Persona Persona { get; set; }

    public ICollection<UsuarioPerfil> UsuarioPerfiles { get; set; }
}
