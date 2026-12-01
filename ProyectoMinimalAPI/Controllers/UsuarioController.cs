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
    public IActionResult GetById([FromQuery] int? id)
    {
        if (id == null)
            return BadRequest(new { codigo = "ID_USUARIO_OBLIGATORIO", error = "El ID del usuario es obligatorio." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor que cero." });

        try
        {
            var usuario = _service.ObtenerPorId(id.Value);
            return usuario == null
                ? NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe un usuario con el ID indicado." })
                : Ok(UsuarioResponse.DesdeUsuario(usuario));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = ex.Message });
        }
    }

    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginRequest? req)
    {
        if (req == null)
            return BadRequest(new { codigo = "DATOS_LOGIN_OBLIGATORIOS", error = "Los datos de inicio de sesión son obligatorios." });

        if (string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { codigo = "CONTRASENA_OBLIGATORIA", error = "La contraseña es obligatoria." });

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
            return BadRequest(new
            {
                codigo = "DATOS_LOGIN_INVALIDOS",
                error = "Debes iniciar sesión con email y contraseña, o con nombre, apellido y contraseña."
            });
        }

        if (user == null)
            return Unauthorized(new { codigo = "CREDENCIALES_INVALIDAS", error = "Credenciales inválidas." });

        return Ok(UsuarioResponse.DesdeUsuario(user));
    }

    [HttpPost("Registro")]
    public IActionResult Registro([FromBody] RegistroRequest? req)
    {
        if (req == null)
            return BadRequest(new { codigo = "DATOS_USUARIO_OBLIGATORIOS", error = "Los datos del usuario son obligatorios." });

        try
        {
            var fechaValida = DateOnly.TryParseExact(
                req.FechaNacimiento,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var fechaNacimiento);

            var usuario = new Usuario
            {
                Nombre = req.Nombre,
                Apellido = req.Apellido,
                Email = req.Email,
                FechaNacimiento = fechaValida ? fechaNacimiento : default
            };

            var errores = _service.Validar(usuario, req.Password);

            if (!fechaValida)
            {
                errores.RemoveAll(error => error == "La fecha de nacimiento no es válida.");
                errores.Add("La fecha de nacimiento no es válida. Debe usar el formato yyyy-MM-dd.");
            }

            if (errores.Count > 0)
                return BadRequest(new { codigo = "DATOS_USUARIO_INVALIDOS", errores });

            int id = _service.Registrar(usuario, req.Password);
            usuario.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, UsuarioResponse.DesdeUsuario(usuario));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_USUARIO_INVALIDOS", error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { codigo = "USUARIO_DUPLICADO", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "USUARIO_DUPLICADO", error = "Ya existe un usuario registrado con ese email." });
        }
    }

    [HttpDelete("Borrar por idUsuario")]
    public IActionResult Borrar([FromBody] BorrarUsuarioPorIdRequest? request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_USUARIO_OBLIGATORIOS", error = "Los datos del usuario son obligatorios." });

        if (request.Id <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor que cero." });

        try
        {
            var usuario = CrearEntidad(request);
            var eliminado = _service.BorrarPorId(usuario);
            return eliminado
                ? Ok(new { message = "Usuario eliminado correctamente.", id = request.Id })
                : NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe el usuario indicado." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new
            {
                codigo = "USUARIO_CON_DATOS_RELACIONADOS",
                error = "No se puede eliminar el usuario porque tiene datos relacionados."
            });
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
