using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JugadorController : ControllerBase
{
    private readonly ServiceJugador _service;
    public JugadorController(ServiceJugador service) { _service = service; }

    [HttpGet("Obtener todos")]
    public IActionResult Get() => Ok(_service.ObtenerTodos());

    [HttpGet("Obtener por ID")]
    public IActionResult GetById([FromQuery] int? id)
    {
        if (id == null)
            return BadRequest(new { codigo = "ID_JUGADOR_OBLIGATORIO", error = "El ID del jugador es obligatorio." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor que cero." });

        try
        {
            var res = _service.ObtenerPorId(id.Value);
            return res == null
                ? NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "No existe un jugador con el ID indicado." })
                : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = ex.Message });
        }
    }

    [HttpDelete("Borrar por ID")]
    public IActionResult Borrar([FromBody] BorrarPorIdRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Los datos del jugador son obligatorios." });

        try
        {
            var jugador = BorrarEntidad(request);
            var filasEliminadas = _service.BorrarPorId(jugador);
            return filasEliminadas == 0
                ? NotFound(new { error = "No existe el jugador indicado." })
                : Ok(new { message = "Jugador eliminado correctamente.", id = request.Id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new { error = "No se puede eliminar el jugador porque tiene puntuaciones o plantillas relacionadas." });
        }
    }

    [HttpPost("Crear Jugador")]
    public IActionResult Create([FromBody] CrearJugadorRequest request)
    {
        if (request == null)
            return BadRequest(new { error = "Los datos del jugador son obligatorios." });

        try
        {
            var jugador = CrearEntidad(request);
            var errores = _service.Validar(jugador);

            if (!DateOnly.TryParseExact(
                    request.FechaNacimiento,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out var fechaNacimiento))
            {
                errores.RemoveAll(error => error == "La fecha de nacimiento no es válida.");
                errores.Add("La fecha de nacimiento no es válida. Debe usar el formato yyyy-MM-dd.");
            }
            else
            {
                jugador.FechaNacimiento = fechaNacimiento;
            }

            if (errores.Count > 0)
                return BadRequest(new { errores });

            int id = _service.Crear(jugador);
            jugador.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, jugador);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { error = "El equipo o la posición indicada no existe." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { error = "El jugador ya está registrado." });
        }
    }

    private static Jugador CrearEntidad(CrearJugadorRequest request)
    {
        return new Jugador
        {
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            Apodo = request.Apodo,
            FechaNacimiento = DateOnly.TryParseExact(
                request.FechaNacimiento,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var fechaNacimiento)
                    ? fechaNacimiento
                    : default,
            EquipoId = request.EquipoId,
            PosicionId = request.PosicionId,
            Cotizacion = request.Cotizacion
        };
    }

    private static Jugador BorrarEntidad(BorrarPorIdRequest request)
    {
        return new Jugador
        {
            Id = request.Id
        };
    }
}
