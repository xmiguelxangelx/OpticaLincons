using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Optica.Models;
using Optica.ViewModels;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Optica.Controllers
{
    public class AccountController : Controller
    {
        private readonly OpticaContext _context;

        public AccountController(OpticaContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var correo = model.Correo?.Trim().ToLower();
                var clave = model.Clave?.Trim();

                var persona = await _context.Personas
                    .FirstOrDefaultAsync(p => p.Correo.ToLower() == correo
                                           && p.Clave == clave
                                           && p.Activo);

                if (persona == null)
                {
                    ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                    return View(model);
                }

                // Guardar en sesión
                HttpContext.Session.SetString("Usuario", $"{persona.PrimerNombre} {persona.PrimerApellido}");
                HttpContext.Session.SetString("Rol", persona.Rol);
                HttpContext.Session.SetString("UsuarioId", persona.IdPersona.ToString());

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existe = await _context.Personas
                    .AnyAsync(p => p.Correo.ToLower() == model.Correo.Trim().ToLower());

                if (existe)
                {
                    ModelState.AddModelError("Correo", "El correo ya está registrado.");
                    return View(model);
                }

                var persona = new Persona
                {
                    TipoDocumento = model.TipoDocumento,
                    Documento = model.Documento,
                    PrimerNombre = model.PrimerNombre,
                    SegundoNombre = model.SegundoNombre,
                    PrimerApellido = model.PrimerApellido,
                    SegundoApellido = model.SegundoApellido,
                    Correo = model.Correo.Trim().ToLower(),
                    Clave = model.Clave.Trim(),
                    Telefono = model.Telefono,
                    Direccion = model.Direccion,
                    FechaNacimiento = model.FechaNacimiento,
                    Activo = true,
                    Rol = "Cliente" // por defecto
                };

                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                TempData["RegistroExitoso"] = "Registro completado, ahora puedes iniciar sesión.";
                return RedirectToAction("Login");
            }

            return View(model);
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
