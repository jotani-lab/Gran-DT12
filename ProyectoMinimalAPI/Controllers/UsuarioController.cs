using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuarioController : ControllerBase
{
    private readonly ServiceUsuario _service;

    public UsuarioController(ServiceUsuario service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.ObtenerTodos().Select(UsuarioResumenResponse.DesdeUsuario));

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID debe ser mayor que cero." });

        var usuario = _service.ObtenerPorId(id);
        return usuario == null
            ? NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe el usuario indicado." })
            : Ok(UsuarioResponse.DesdeUsuario(usuario));
    }

    [HttpPost]
    public IActionResult Create([FromBody] RegistroRequest? request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_USUARIO_OBLIGATORIOS", error = "Los datos del usuario son obligatorios." });

        var partesNombre = (request.Nombre ?? string.Empty).Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var nombre = partesNombre.Length > 0 ? partesNombre[0] : string.Empty;
        var apellido = !string.IsNullOrWhiteSpace(request.Apellido)
            ? request.Apellido.Trim()
            : (partesNombre.Length > 1 ? partesNombre[1] : "Sin apellido");

        var fechaValida = DateOnly.TryParseExact(request.FechaNacimiento, "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var fechaNacimiento);

        var usuario = new Usuario
        {
            Nombre = nombre,
            Apellido = apellido,
            Email = request.Email?.Trim() ?? string.Empty,
            FechaNacimiento = fechaValida ? fechaNacimiento : new DateOnly(2000, 1, 1)
        };

        var errores = _service.Validar(usuario, request.Password);
        if (!errores.Any(e => e.Contains("email", StringComparison.OrdinalIgnoreCase)) &&
            !EsEmailValido(usuario.Email))
            errores.Add("El email no es válido.");

        if (request.Password.Length < 8)
            errores.Add("La contraseña debe tener al menos 8 caracteres.");

        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_USUARIO_INVALIDOS", errores });

        try
        {
            usuario.Id = _service.Registrar(usuario, request.Password);
            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, UsuarioResponse.DesdeUsuario(usuario));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { codigo = "USUARIO_DUPLICADO", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "USUARIO_DUPLICADO", error = "Ya existe un usuario con ese email." });
        }
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest? request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_LOGIN_OBLIGATORIOS", error = "Los datos de inicio de sesión son obligatorios." });

        Usuario? usuario = !string.IsNullOrWhiteSpace(request.Email)
            ? _service.Login(request.Email.Trim(), request.Password)
            : null;

        if (usuario == null && !string.IsNullOrWhiteSpace(request.Nombre) && !string.IsNullOrWhiteSpace(request.Apellido))
            usuario = _service.Login(request.Nombre.Trim(), request.Apellido.Trim(), request.Password);

        return usuario == null
            ? Unauthorized(new { codigo = "CREDENCIALES_INVALIDAS", error = "Credenciales inválidas." })
            : Ok(UsuarioResponse.DesdeUsuario(usuario));
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID debe ser mayor que cero." });

        var usuario = _service.ObtenerPorId(id);
        if (usuario == null)
            return NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe el usuario indicado." });

        try
        {
            var eliminado = _service.BorrarPorId(usuario);
            return eliminado
                ? Ok(new { message = "Usuario eliminado correctamente.", id })
                : NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe el usuario indicado." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_USUARIO_INVALIDOS", error = ex.Message });
        }
    }

    private static bool EsEmailValido(string email)
        => email.Contains('@') && email.Contains('.') && !email.StartsWith('@');
}
