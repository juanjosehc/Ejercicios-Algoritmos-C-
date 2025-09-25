using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Distribuidora.WebApp.ViewModels;

namespace Distribuidora.WebApp.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Usuarios.Include(u => u.Rol);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuarios/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateUsuarioViewModel
            {
                RolesDisponibles = new SelectList(await _context.Roles.Where(r => r.Activo).ToListAsync(), "Id", "Nombre")
            };
            return View(viewModel);
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUsuarioViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var nuevoUsuario = new Usuario
                {
                    Nombre = viewModel.Nombre,
                    Email = viewModel.Email,
                    PasswordHash = viewModel.Password,
                    Activo = viewModel.Activo,
                    RolId = viewModel.RolId
                };
                _context.Add(nuevoUsuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            viewModel.RolesDisponibles = new SelectList(await _context.Roles.Where(r => r.Activo).ToListAsync(), "Id", "Nombre", viewModel.RolId);
            return View(viewModel);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            ViewData["RolId"] = new SelectList(_context.Roles, "Id", "Nombre", usuario.RolId);
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // --- ESTA ES LA VERSIÓN FINAL Y CORREGIDA ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Email,Activo,RolId")] Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return NotFound();
            }

            // --- INICIO DE LA CORRECCIÓN CLAVE ---
            // Excluimos explícitamente las propiedades que no vienen del formulario 
            // y que causarían que ModelState.IsValid falle.
            ModelState.Remove("PasswordHash");
            ModelState.Remove("Rol"); // Esta era la causa del problema
            // --- FIN DE LA CORRECCIÓN CLAVE ---

            if (ModelState.IsValid)
            {
                try
                {
                    var userToUpdate = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
                    if (userToUpdate == null)
                    {
                        return NotFound();
                    }

                    // Actualizamos solo los campos que vienen del formulario.
                    // La contraseña (PasswordHash) se mantiene intacta.
                    userToUpdate.Nombre = usuario.Nombre;
                    userToUpdate.Email = usuario.Email;
                    userToUpdate.Activo = usuario.Activo;
                    userToUpdate.RolId = usuario.RolId;

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Usuarios.Any(e => e.Id == usuario.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Si llegamos aquí, es que la validación falló por otra razón.
            // Recargamos el ViewBag para el dropdown y devolvemos la vista con los errores.
            ViewData["RolId"] = new SelectList(_context.Roles, "Id", "Nombre", usuario.RolId);
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}