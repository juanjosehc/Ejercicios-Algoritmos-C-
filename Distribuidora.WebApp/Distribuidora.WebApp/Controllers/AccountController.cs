using Distribuidora.WebApp.Data;
using Distribuidora.WebApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // --- VISTA DE LOGIN ---
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // --- PROCESAR LOGIN ---
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        // Busca al usuario por su email. Incluye su Rol para tener esa información.
        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .ThenInclude(r => r.RolPermisos)
            .ThenInclude(rp => rp.Permiso) // <-- AÑADE ESTA LÍNEA
            .FirstOrDefaultAsync(u => u.Email == email);



        if (usuario == null)
        {
            ViewData["Error"] = "Email o contraseña incorrectos.";
            return View();
        }

        // Aquí deberías usar una librería de Hashing para verificar la contraseña
        // Por simplicidad, aquí comparamos texto plano. ¡NO HACER ESTO EN PRODUCCIÓN!
        // Ejemplo con BCrypt: if (!BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
        if (usuario.PasswordHash != password) // Reemplazar con verificación de hash
        {
            ViewData["Error"] = "Email o contraseña incorrectos.";
            return View();
        }

        // --- Creación de la Identidad del Usuario (Claims) ---
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, usuario.Email),
            new Claim("FullName", usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol.Nombre),
            // Aquí podrías agregar los permisos específicos del rol como claims
        };

        foreach (var rolPermiso in usuario.Rol.RolPermisos)
        {
            claims.Add(new Claim("Permission", rolPermiso.Permiso.NombreModulo));
        }

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true, // Para que la cookie persista entre sesiones
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        return RedirectToAction("Index", "Home"); // Redirigir al inicio tras login exitoso
    }

    // --- CERRAR SESIÓN ---
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }

    // --- VISTA DE REGISTRO ---
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // --- PROCESAR REGISTRO ---
    [HttpPost]
    public async Task<IActionResult> Register(string nombre, string email, string password)
    {
        // 1. Verificar si el email ya existe
        if (await _context.Usuarios.AnyAsync(u => u.Email == email))
        {
            ViewData["Error"] = "El correo electrónico ya está registrado.";
            return View();
        }

        // 2. Buscar el rol por defecto (ej. "Vendedor"). Asegúrate que este rol exista en tu DB.
        var rolPorDefecto = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "Vendedor");
        if (rolPorDefecto == null)
        {
            // Manejar el caso en que el rol no exista. Quizás crear uno o lanzar un error.
            ViewData["Error"] = "El rol por defecto 'Vendedor' no se encuentra. Contacte al administrador.";
            return View();
        }

        // 3. Crear el nuevo usuario
        var nuevoUsuario = new Usuario
        {
            Nombre = nombre,
            Email = email,
            // ¡IMPORTANTE! Aquí debes "hashear" la contraseña antes de guardarla.
            // NUNCA guardes contraseñas en texto plano.
            PasswordHash = password, // Reemplazar con: BCrypt.Net.BCrypt.HashPassword(password)
            Activo = true, // Se activa por defecto
            RolId = rolPorDefecto.Id
        };

        // 4. Guardar en la base de datos
        _context.Usuarios.Add(nuevoUsuario);
        await _context.SaveChangesAsync();

        // 5. Redirigir al Login para que pueda iniciar sesión
        return RedirectToAction("Login");
    }
}

