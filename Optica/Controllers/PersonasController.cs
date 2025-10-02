using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using optica.Models;

namespace optica.Controllers
{
    public class PersonasController : Controller
    {
        private readonly OpticaContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public PersonasController(OpticaContext context,
                                  UserManager<IdentityUser> userManager,
                                  RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Personas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Persona.ToListAsync());
        }

        // GET: Personas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Persona.FirstOrDefaultAsync(m => m.IdPersona == id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // GET: Personas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Personas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPersona,TipoDocumento,Documento,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,Correo,Telefono,Direccion,FechaNacimiento,Activo,Rol")] Persona persona)
        {
            if (ModelState.IsValid)
            {
                _context.Add(persona);
                await _context.SaveChangesAsync();

                // 🔗 Sincronizar con Identity
                var user = await _userManager.FindByEmailAsync(persona.Correo);
                if (user == null)
                {
                    user = new IdentityUser
                    {
                        UserName = persona.Correo,
                        Email = persona.Correo,
                        EmailConfirmed = true
                    };
                    await _userManager.CreateAsync(user, "Password123*");
                }

                if (!await _roleManager.RoleExistsAsync(persona.Rol.ToString()))
                {
                    await _roleManager.CreateAsync(new IdentityRole(persona.Rol.ToString()));
                }

                if (!await _userManager.IsInRoleAsync(user, persona.Rol.ToString()))
                {
                    await _userManager.AddToRoleAsync(user, persona.Rol.ToString());
                }

                return RedirectToAction(nameof(Index));
            }
            return View(persona);
        }

        // GET: Personas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Persona.FindAsync(id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // POST: Personas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPersona,TipoDocumento,Documento,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,Correo,Telefono,Direccion,FechaNacimiento,Activo,Rol")] Persona persona)
        {
            if (id != persona.IdPersona) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(persona);
                    await _context.SaveChangesAsync();

                    // 🔗 Actualizar en Identity
                    var user = await _userManager.FindByEmailAsync(persona.Correo);
                    if (user != null)
                    {
                        var rolesActuales = await _userManager.GetRolesAsync(user);
                        await _userManager.RemoveFromRolesAsync(user, rolesActuales);

                        if (!await _roleManager.RoleExistsAsync(persona.Rol.ToString()))
                        {
                            await _roleManager.CreateAsync(new IdentityRole(persona.Rol.ToString()));
                        }

                        await _userManager.AddToRoleAsync(user, persona.Rol.ToString());
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Persona.Any(e => e.IdPersona == persona.IdPersona))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(persona);
        }

        // GET: Personas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var persona = await _context.Persona.FirstOrDefaultAsync(m => m.IdPersona == id);
            if (persona == null) return NotFound();

            return View(persona);
        }

        // POST: Personas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var persona = await _context.Persona.FindAsync(id);
            if (persona != null)
            {
                _context.Persona.Remove(persona);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
