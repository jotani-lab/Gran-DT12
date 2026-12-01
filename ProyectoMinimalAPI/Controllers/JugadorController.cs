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
    private const string ErrorJugadorDuplicado = "El jugador ya está registrado.";
    private readonly ServiceJugador _service;

    public JugadorController(ServiceJugador service)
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
        if (id <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

        var jugador = _service.ObtenerPorId(id);

        return jugador == null
            ? NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "No existe el jugador indicado." })
            : Ok(jugador);
    }

    [HttpPost("Crear Jugador")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] CrearJugadorRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_JUGADOR_OBLIGATORIOS", error = "Los datos del jugador son obligatorios." });

        var jugador = CrearEntidad(request);
        var errores = _service.Validar(jugador);

        if (errores.Any(error => string.Equals(error, ErrorJugadorDuplicado, StringComparison.Ordinal)))
            return Conflict(new { codigo = "JUGADOR_DUPLICADO", error = ErrorJugadorDuplicado });

        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_JUGADOR_INVALIDOS", errores });

        try
        {
            int id = _service.Crear(jugador);
            jugador.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, jugador);
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "EQUIPO_O_POSICION_INEXISTENTE", error = "El equipo o la posición indicada no existe." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "JUGADOR_DUPLICADO", error = ErrorJugadorDuplicado });
        }
    }

    [HttpDelete("Borrar por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Borrar([FromBody] BorrarPorIdRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_JUGADOR_OBLIGATORIOS", error = "Los datos del jugador son obligatorios." });

        if (request.Id <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

        try
        {
            var filasEliminadas = _service.BorrarPorId(BorrarEntidad(request));

            return filasEliminadas == 0
                ? NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "No existe el jugador indicado." })
                : Ok(new { mensaje = "Jugador eliminado correctamente.", id = request.Id });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new
            {
                codigo = "JUGADOR_CON_DATOS_RELACIONADOS",
                error = "No se puede eliminar el jugador porque tiene puntuaciones o plantillas relacionadas."
            });
        }
    }

    private static Jugador CrearEntidad(CrearJugadorRequest request)
    {
        return new Jugador
        {
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            Apodo = request.Apodo,
            FechaNacimiento = request.FechaNacimiento,
            EquipoId = request.EquipoId,
            PosicionId = request.PosicionId,
            Cotizacion = request.Cotizacion
        };
    }

    private static Jugador BorrarEntidad(BorrarPorIdRequest request)
    {
        return new Jugador { Id = request.Id };
    }
}
