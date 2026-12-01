using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly ServiceUsuario _service;
    public UsuarioController(ServiceUsuario service) { _service = service; }

    [HttpGet]
    public IActionResult GetAll() => Ok(_service.ObtenerTodos().Select(UsuarioResumenResponse.DesdeUsuario));

    [HttpGet("Obtener usuario por ID")]
    public IActionResult GetById([FromQuery] int id)
    {
        try
        {
            var usuario = _service.ObtenerPorId(id);
            return usuario == null ? NotFound() : Ok(UsuarioResponse.DesdeUsuario(usuario));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { error = "La contraseña es obligatoria." });

        Usuario? user;
        if (!string.IsNullOrWhiteSpace(req.Email))
        {
            user = _service.Login(req.Email.Trim(), req.Password);
        }
        else if (!string.IsNullOrWhiteSpace(req.Nombre) && !string.IsNullOrWhiteSpace(req.Apellido))
        {
            user = _service.Login(req.Nombre.Trim(), req.Apellido.Trim(), req.Password);
        }
        else
        {
            return BadRequest(new { error = "Debes iniciar sesión con email y contraseña, o con nombre, apellido y contraseña." });
        }

        if (user == null) return Unauthorized(new { error = "Credenciales inválidas." });
        return Ok(UsuarioResponse.DesdeUsuario(user));
    }

    [HttpPost("Registro")]
    public IActionResult Registro([FromBody] RegistroRequest req)
    {
        if (req == null)
            return BadRequest(new { error = "Los datos del usuario son obligatorios." });

        try
        {
            var usuario = new Usuario
            {
                Nombre = req.Nombre,
                Apellido = req.Apellido,
                Email = req.Email,
                FechaNacimiento = req.FechaNacimiento
            };

            var errores = _service.Validar(usuario, req.Password);
            if (errores.Count > 0)
                return BadRequest(new { errores });

            int id = _service.Registrar(usuario, req.Password);
            usuario.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, UsuarioResponse.DesdeUsuario(usuario));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { error = "Ya existe un usuario registrado con ese email." });
        }
    }

    [HttpDelete("Borrar por idUsuario")]
    public IActionResult Borrar([FromBody] BorrarUsuarioPorIdRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Los datos del usuario son obligatorios." });

        try
        {
            var usuario = CrearEntidad(request);
            var eliminado = _service.BorrarPorId(usuario);
            return eliminado
                ? Ok(new { message = "Usuario eliminado correctamente." })
                : NotFound(new { error = "No existe el usuario indicado." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new { error = "No se puede eliminar el usuario porque tiene datos relacionados." });
        }
    }

    private static Usuario CrearEntidad(BorrarUsuarioPorIdRequest request)
    {
        return new Usuario
        {
            Id = request.Id
        };
    }
}
