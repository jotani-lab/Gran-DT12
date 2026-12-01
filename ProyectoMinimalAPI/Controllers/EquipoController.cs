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
    private readonly ServiceEquipo _service;

    public EquipoController(ServiceEquipo service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("Obtener todos")]
    public IActionResult Get() => Ok(_service.ObtenerTodos());

    [HttpGet("Obtener por ID")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_EQUIPO_INVALIDO", error = "El id del equipo debe ser mayor que cero." });

        var equipo = _service.ObtenerPorId(id);

        return equipo == null
            ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el ID indicado." })
            : Ok(equipo);
<<<<<<< Updated upstream
        try
        {
            var res = _service.ObtenerPorId(id);
            return res == null ? NotFound() : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
=======
>>>>>>> Stashed changes
    }

    [HttpGet("Obtener por nombre")]
    public IActionResult GetByNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return BadRequest(new { codigo = "NOMBRE_EQUIPO_INVALIDO", error = "El nombre del equipo es obligatorio." });

        var equipo = _service.ObtenerPorNombre(nombre);

        return equipo == null
            ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el nombre indicado." })
            : Ok(equipo);
    }

    [HttpPost("Crear equipo")]
    public IActionResult Create([FromBody] CrearEquipoRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_EQUIPO_OBLIGATORIOS", error = "Los datos del equipo son obligatorios." });

        var equipo = CrearEntidad(request);
        var errores = _service.Validar(equipo);

        if (errores.Any(error => string.Equals(error, ErrorNombreDuplicado, StringComparison.Ordinal)))
            return Conflict(new { codigo = "EQUIPO_DUPLICADO", error = "Ya existe un equipo con ese nombre." });

        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_EQUIPO_INVALIDOS", errores });

        try
        {
            int id = _service.Crear(equipo);
            equipo.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, new { mensaje = $"Equipo creado correctamente con id {id}" });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { error = "Ya existe un equipo con ese nombre." });
        }

    }

    private static Equipo CrearEntidad(CrearEquipoRequest request)
    {
        return new Equipo { Nombre = request.Nombre };
    }

    [HttpDelete("Borrar por ID")]
    public IActionResult Borrar([FromBody] BorrarEquipoPorIdRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_EQUIPO_OBLIGATORIOS", error = "Los datos del equipo son obligatorios." });

        if (request.Id <= 0)
            return BadRequest(new { codigo = "ID_EQUIPO_INVALIDO", error = "El id del equipo debe ser mayor que cero." });

        try
        {
            var filasEliminadas = _service.BorrarPorId(BorrarEntidad(request));

            return filasEliminadas == 0
<<<<<<< Updated upstream
                ? NotFound(new { error = "No existe el equipo indicado." })
                : Ok(new { message = $"Equipo eliminado correctamente.", id = request.Id });
=======
                ? NotFound(new { codigo = "EQUIPO_NO_ENCONTRADO", error = "No existe un equipo con el ID indicado." })
                : Ok(new { message = "Equipo eliminado correctamente.", id = request.Id });
>>>>>>> Stashed changes
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new { error = "No se puede eliminar el equipo porque tiene jugadores relacionados." });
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
