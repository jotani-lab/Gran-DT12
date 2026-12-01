using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipoController : ControllerBase
{
    private const string ErrorNombreDuplicado = "Nombre del equipo ya existente.";
    private readonly ServiceEquipo _service;

    public EquipoController(ServiceEquipo service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("Obtener todos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get() => Ok(_service.ObtenerTodos());

    [HttpGet("Obtener por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
<<<<<<< Updated upstream
        try
        {
            var equipo = _service.ObtenerPorId(id);
            return equipo == null
                ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el ID indicado." })
                : Ok(equipo);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { codigo = "ID_EQUIPO_INVALIDO", error = ex.Message });
        }
    }

    [HttpGet("Obtener por nombre")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetByNombre(string nombre)
    {
        try
        {
            var equipo = _service.ObtenerPorNombre(nombre);
            return equipo == null
                ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el nombre indicado." })
                : Ok(equipo);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { codigo = "NOMBRE_EQUIPO_INVALIDO", error = ex.Message });
        }
=======

        if (id <= 0)
            return BadRequest(new { codigo = "ID_EQUIPO_INVALIDO", error = "El id del equipo debe ser mayor que cero." });

        var equipo = _service.ObtenerPorId(id);

        return equipo == null
            ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el ID indicado." })
            : Ok(equipo);
    }

    [HttpGet("Obtener por nombre")]
    public IActionResult GetByNombre(string? nombre)
    {
        if(nombre == null)
            return BadRequest(new { codigo = "NOMBRE_EQUIPO_VACIO", error = "Se debe ingresar un nombre" });
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest(new { codigo = "NOMBRE_EQUIPO_INVALIDO", error = "El nombre del equipo es obligatorio." });

        var equipo = _service.ObtenerPorNombre(nombre);

        return equipo == null
            ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el nombre indicado." })
            : Ok(equipo);
>>>>>>> Stashed changes
    }

    [HttpPost("Crear equipo")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult Create([FromBody] CrearEquipoRequest request)
    {
<<<<<<< Updated upstream
=======
        if (request == null)
            return BadRequest(new { codigo = "DATOS_EQUIPO_OBLIGATORIOS", error = "Los datos del equipo son obligatorios." });

        var equipo = CrearEntidad(request);
        var errores = _service.Validar(equipo);

        if (errores.Any(error => string.Equals(error, error, StringComparison.Ordinal)))
            return Conflict(new { codigo = "EQUIPO_DUPLICADO", error = "Ya existe un equipo con ese nombre." });

        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_EQUIPO_INVALIDOS", errores });

>>>>>>> Stashed changes
        try
        {
            var equipo = CrearEntidad(request);
            var errores = _service.Validar(equipo);

            if (errores.Any(error => string.Equals(error, ErrorNombreDuplicado, StringComparison.Ordinal)))
                return Conflict(new { codigo = "EQUIPO_DUPLICADO", error = "Ya existe un equipo con ese nombre." });

            if (errores.Count > 0)
                return BadRequest(new { codigo = "DATOS_EQUIPO_INVALIDOS", errores });

            int id = _service.Crear(equipo);
            equipo.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, new { mensaje = $"Equipo creado correctamente con id {id}" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_EQUIPO_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "EQUIPO_DUPLICADO", error = "Ya existe un equipo con ese nombre." });
        }
        catch (MySqlException ex) when (ex.Number == 1644)
        {
            return UnprocessableEntity(new
            {
                codigo = "LIMITE_EQUIPOS_ALCANZADO",
                error = "No se pueden registrar más de 32 equipos en la liga."
            });
        }
    }

    private static Equipo CrearEntidad(CrearEquipoRequest request)
    {
        return new Equipo { Nombre = request.Nombre };
    }

    [HttpDelete("Borrar por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Borrar([FromBody] BorrarEquipoPorIdRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_EQUIPO_OBLIGATORIOS", error = "Los datos del equipo son obligatorios." });

        try
        {
            var filasEliminadas = _service.BorrarPorId(BorrarEntidad(request));
            return filasEliminadas == 0
                ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el ID indicado." })
                : Ok(new { message = "Equipo eliminado correctamente.", id = request.Id });
<<<<<<< Updated upstream
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_EQUIPO_INVALIDO", error = ex.Message });
=======
>>>>>>> Stashed changes
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new
            {
                codigo = "EQUIPO_CON_JUGADORES",
                error = "No se puede eliminar el equipo porque tiene jugadores relacionados."
            });
        }
    }

    private static Equipo BorrarEntidad(BorrarEquipoPorIdRequest request)
    {
        return new Equipo
        {
            Id = request.Id
        };
    }
}
