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

    public PlantillaController(ServicePlantilla service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("Obtener por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        var plantilla = _service.ObtenerPorId(id);

        return plantilla == null
            ? NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." })
            : Ok(plantilla);
    }

    [HttpGet("Obtener por ID de Usuario")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetByUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor a cero." });

        return Ok(_service.ObtenerPorUsuarioId(usuarioId));
    }

    [HttpGet("Obtener Puntaje por Fecha")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult PuntajeFecha(int id, int nroMes, int nroFecha)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });
        if (nroMes <= 0 || nroMes > 12)
            return BadRequest(new { codigo = "MES_INVALIDO", error = "El número de mes debe estar entre 1 y 12." });
        if (nroFecha <= 0 || nroFecha >= 32)
            return BadRequest(new { codigo = "FECHA_INVALIDA", error = "El número de fecha debe estar entre 1 y 31." });

        var plantilla = _service.ObtenerPorId(id);
        if (plantilla == null)
            return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." });

        var puntaje = _service.PuntajeFecha(plantilla, nroMes, nroFecha);
        return Ok(new { plantillaId = id, nroMes, nroFecha, puntajeTotal = puntaje });
    }

    [HttpPost("Crear plantilla")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] CrearPlantillaRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_PLANTILLA_OBLIGATORIOS", error = "Los datos de la plantilla son obligatorios." });

        var plantilla = CrearEntidad(request);
        var errores = _service.Validar(plantilla);

        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_PLANTILLA_INVALIDOS", errores });

        try
        {
            int id = _service.Crear(plantilla);
            plantilla.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, plantilla);
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "USUARIO_INEXISTENTE", error = "No existe el usuario indicado." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "PLANTILLA_DUPLICADA", error = "El usuario ya tiene una plantilla registrada." });
        }
    }

    [HttpDelete("Borrar por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Borrar(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        try
        {
            var filasEliminadas = _service.BorrarPorId(new Plantilla { Id = id });

            return filasEliminadas == 0
                ? NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." })
                : Ok(new { mensaje = "Plantilla eliminada correctamente.", id });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new
            {
                codigo = "PLANTILLA_CON_DATOS_RELACIONADOS",
                error = "No se puede eliminar la plantilla por sus datos relacionados."
            });
        }
    }

    private static Plantilla CrearEntidad(CrearPlantillaRequest request)
    {
        return new Plantilla
        {
            UsuarioId = request.UsuarioId,
            Nombre = string.IsNullOrWhiteSpace(request.Nombre) ? "Mi Plantilla" : request.Nombre,
            Presupuesto = 100000000.00m,
            CantidadJugadores = 20
        };
    }
}
