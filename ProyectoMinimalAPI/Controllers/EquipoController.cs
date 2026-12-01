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
        try
        {
            var res = _service.ObtenerPorId(id);
            return res == null ? NotFound() : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("Obtener por nombre")]
    public IActionResult GetByNombre(string nombre)
    {
        try
        {
            var equipo = _service.ObtenerPorNombre(nombre);
            return equipo == null ? NotFound() : Ok(equipo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("Crear equipo")]
    public IActionResult Create([FromBody] CrearEquipoRequest request)
    {
        try
        {
            var equipo = CrearEntidad(request);
            var errores = _service.Validar(equipo);
            if (errores.Count > 0)
                return BadRequest(new { errores });

            int id = _service.Crear(equipo);
            equipo.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, new { mensaje = $"Equipo creado correctamente con id {id}" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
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
            return BadRequest(new { error = "Los datos del equipo son obligatorios." });

        try
        {
            var filasEliminadas = _service.BorrarPorId(BorrarEntidad(request));
            return filasEliminadas == 0
                ? NotFound(new { error = "No existe el equipo indicado." })
                : Ok(new { message = $"Equipo eliminado correctamente.", id = request.Id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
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
