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

    public UsuarioController(ServiceUsuario service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(_service.ObtenerTodos().Select(UsuarioResumenResponse.DesdeUsuario));

    [HttpGet("Obtener usuario por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor a cero." });

        var usuario = _service.ObtenerPorId(id);

        return usuario == null
            ? NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe el usuario indicado." })
            : Ok(UsuarioResponse.DesdeUsuario(usuario));
    }

    [HttpPost("Login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest req)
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

        return user == null
            ? Unauthorized(new { codigo = "CREDENCIALES_INVALIDAS", error = "Credenciales inválidas." })
            : Ok(UsuarioResponse.DesdeUsuario(user));
    }

    [HttpPost("Registro")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Registro([FromBody] RegistroRequest req)
    {
        if (req == null)
            return BadRequest(new { codigo = "DATOS_USUARIO_OBLIGATORIOS", error = "Los datos del usuario son obligatorios." });

        var usuario = new Usuario
        {
            Nombre = req.Nombre,
            Apellido = req.Apellido,
            Email = req.Email,
            FechaNacimiento = req.FechaNacimiento
        };

        var errores = _service.Validar(usuario, req.Password);
        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_USUARIO_INVALIDOS", errores });

        try
        {
            int id = _service.Registrar(usuario, req.Password);
            usuario.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, UsuarioResponse.DesdeUsuario(usuario));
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Borrar([FromBody] BorrarUsuarioPorIdRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_USUARIO_OBLIGATORIOS", error = "Los datos del usuario son obligatorios." });
        if (request.Id <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor a cero." });

        try
        {
            var eliminado = _service.BorrarPorId(CrearEntidad(request));

            return eliminado
                ? Ok(new { mensaje = "Usuario eliminado correctamente." })
                : NotFound(new { codigo = "USUARIO_NO_ENCONTRADO", error = "No existe el usuario indicado." });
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
        return new Usuario { Id = request.Id };
    }
}
