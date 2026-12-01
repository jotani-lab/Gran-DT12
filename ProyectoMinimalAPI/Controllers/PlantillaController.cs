using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantillaController : ControllerBase
{
    private readonly ServicePlantilla _service;
    public PlantillaController(ServicePlantilla service) { _service = service; }

    [HttpGet("ObtenerxID")]
    public IActionResult GetById([FromQuery] int? id)
    {
        if (id == null)
            return BadRequest(new { codigo = "ID_PLANTILLA_OBLIGATORIO", error = "El ID de la plantilla es obligatorio." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor que cero." });

        try
        {
            var res = _service.ObtenerPorId(id.Value);
            return res == null
                ? NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe una plantilla con el ID indicado." })
                : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = ex.Message });
        }
    }

    [HttpGet("ObtenerxIDdeUsuario")]
    public IActionResult GetByUsuario([FromQuery] int? usuarioId)
    {
        if (usuarioId == null)
            return BadRequest(new { codigo = "ID_USUARIO_OBLIGATORIO", error = "El ID del usuario es obligatorio." });

        if (usuarioId <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor que cero." });

        try
        {
            var res = _service.ObtenerPorId(usuarioId.Value);
            return res == null
                ? NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe una plantilla con el ID indicado." })
                : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = ex.Message });
        }
    }

    [HttpGet("ObtenerPuntajeFecha")]
    public IActionResult PuntajeFecha([FromQuery] int? id, [FromQuery] int? nroMes, [FromQuery] int? nroFecha)
    {
        if (id == null)
            return BadRequest(new { codigo = "ID_PLANTILLA_OBLIGATORIO", error = "El ID de la plantilla es obligatorio." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        var plantilla = _service.ObtenerPorId(id.Value);
        if (plantilla == null)
            return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe una plantilla con el ID indicado." });

        if (nroMes == null)
            return BadRequest(new { codigo = "MES_OBLIGATORIO", error = "El número de mes es obligatorio." });

        if (nroMes <= 0 || nroMes > 12)
            return BadRequest(new { codigo = "MES_INVALIDO", error = "El número de mes debe ser mayor a cero y menor o igual a 12." });

        if (nroFecha == null)
            return BadRequest(new { codigo = "FECHA_OBLIGATORIA", error = "El número de fecha es obligatorio." });

        if (nroFecha <= 0 || nroFecha > 31)
            return BadRequest(new { codigo = "FECHA_INVALIDA", error = "El número de fecha debe ser mayor a cero y menor o igual a 31." });

        try
        {
            return Ok(new
            {
                plantillaId = id.Value,
                nroMes = nroMes.Value,
                nroFecha = nroFecha.Value,
                puntajeTotal = _service.PuntajeFecha(plantilla, nroMes.Value, nroFecha.Value)
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "PUNTUACION_INVALIDA", error = ex.Message });
        }
    }

    [HttpPost("CrearPlantilla")]
    public IActionResult Create([FromBody] CrearPlantillaRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_PLANTILLA_OBLIGATORIOS", error = "Los datos de la plantilla son obligatorios." });

        try
        {
            var plantilla = CrearEntidad(request);
            var errores = _service.Validar(plantilla);
            if (errores.Count > 0)
                return BadRequest(new { errores });

            int id = _service.Crear(plantilla);
            plantilla.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, plantilla);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_PLANTILLA_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "USUARIO_NO_EXISTE", error = "No existe el usuario indicado." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "PLANTILLA_YA_EXISTE", error = "El usuario ya tiene una plantilla registrada." });
        }
    }

    [HttpDelete("Borrar por ID")]
    public IActionResult Borrar([FromQuery] int? id)
    {
        if (id == null)
            return BadRequest(new { codigo = "ID_PLANTILLA_OBLIGATORIO", error = "El ID de la plantilla es obligatorio." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        try
        {
            var plantilla = new Plantilla { Id = id.Value };
            var filasEliminadas = _service.BorrarPorId(plantilla);
            return filasEliminadas == 0
                ? NotFound(new { codigo = "PLANTILLA_NO_EXISTE", error = "No existe la plantilla indicada." })
                : Ok(new { codigo = "PLANTILLA_ELIMINADA", message = "Plantilla eliminada correctamente.", id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "PUNTUACION_INVALIDA", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new { codigo = "PLANTILLA_CON_RELACIONES", error = "No se puede eliminar la plantilla por sus datos relacionados." });
        }
    }

    private static Plantilla CrearEntidad(CrearPlantillaRequest request)
    {
        return new Plantilla
        {
            UsuarioId = request.UsuarioId,
            Nombre = string.IsNullOrWhiteSpace(request.Nombre)
                ? "Mi Plantilla"
                : request.Nombre,
            Presupuesto = 100000000.00m,
            CantidadJugadores = 20
        };
    }
}
