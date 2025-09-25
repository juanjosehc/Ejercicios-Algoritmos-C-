using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Distribuidora.WebApp.Controllers
{
    
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Roles
        public async Task<IActionResult> Index()
        {
            return View(await _context.Roles.ToListAsync());
        }

        // GET: Roles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (rol == null)
            {
                return NotFound();
            }

            return View(rol);
        }

        // GET: Roles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Activo")] Rol rol)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rol);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rol);
        }

        // GET: Roles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles.FindAsync(id);
            if (rol == null)
            {
                return NotFound();
            }

            // 1. Obtener TODOS los permisos de la base de datos.
            var todosLosPermisos = await _context.Permisos.ToListAsync();

            // 2. Obtener los IDs de los permisos que este rol YA TIENE asignados.
            var permisosDelRol = await _context.RolPermisos
                .Where(rp => rp.RolId == id)
                .Select(rp => rp.PermisoId)
                .ToListAsync();

            // 3. Construir el ViewModel.
            var viewModel = new EditRolViewModel
            {
                RolId = rol.Id,
                Nombre = rol.Nombre,
                Descripcion = rol.Descripcion,
                // Proyectamos la lista de todos los permisos al ViewModel de permisos.
                // Para cada permiso, verificamos si su ID está en la lista de permisos que el rol ya tiene.
                // Si está, la propiedad 'Asignado' será true, y el checkbox aparecerá marcado.
                Permisos = todosLosPermisos.Select(p => new PermisoAsignadoViewModel
                {
                    PermisoId = p.Id,
                    NombreModulo = p.NombreModulo,
                    Asignado = permisosDelRol.Contains(p.Id)
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: Roles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditRolViewModel viewModel)
        {
            if (id != viewModel.RolId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Actualizar los datos básicos del Rol.
                    var rolAActualizar = await _context.Roles.FindAsync(id);
                    if (rolAActualizar == null)
                    {
                        return NotFound(); // Si no se encuentra el rol, no se puede continuar.
                    }
                    rolAActualizar.Nombre = viewModel.Nombre;
                    rolAActualizar.Descripcion = viewModel.Descripcion;

                    // 2. Actualizar los permisos. La forma más fácil es borrar los antiguos y añadir los nuevos.
                    var permisosActuales = _context.RolPermisos.Where(rp => rp.RolId == id);
                    _context.RolPermisos.RemoveRange(permisosActuales);

                    // 3. Añadir los nuevos permisos basados en los checkboxes que se marcaron.
                    foreach (var permisoViewModel in viewModel.Permisos)
                    {
                        if (permisoViewModel.Asignado)
                        {
                            _context.RolPermisos.Add(new RolPermiso { RolId = id, PermisoId = permisoViewModel.PermisoId });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // ... (manejo de errores, no es necesario cambiarlo)
                }
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: Roles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (rol == null)
            {
                return NotFound();
            }

            return View(rol);
        }

        // POST: Roles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rol = await _context.Roles.FindAsync(id);
            if (rol != null)
            {
                _context.Roles.Remove(rol);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RolExists(int id)
        {
            return _context.Roles.Any(e => e.Id == id);
        }
    }
}
