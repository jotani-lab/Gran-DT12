using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/futbolistas")]
public class JugadorController : ControllerBase
{
    private readonly ServiceJugador _service;

    public JugadorController(ServiceJugador service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_service.ObtenerTodos());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID debe ser mayor que cero." });

        var jugador = _service.ObtenerPorId(id);
        return jugador == null
            ? NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "No existe el futbolista indicado." })
            : Ok(jugador);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CrearJugadorRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_FUTBOLISTA_OBLIGATORIOS", error = "Los datos del futbolista son obligatorios." });

        int posicionId = request.PosicionId ?? ResolverPosicion(request.Posicion);
        var partesNombre = (request.Nombre ?? string.Empty).Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var nombre = partesNombre.Length > 0 ? partesNombre[0] : string.Empty;
        var apellido = !string.IsNullOrWhiteSpace(request.Apellido)
            ? request.Apellido.Trim()
            : (partesNombre.Length > 1 ? partesNombre[1] : "Sin apellido");

        var jugador = new Jugador
        {
            Nombre = nombre,
            Apellido = apellido,
            Apodo = request.Apodo,
            FechaNacimiento = ParsearFecha(request.FechaNacimiento) ?? new DateOnly(2000, 1, 1),
            EquipoId = request.EquipoId,
            PosicionId = posicionId,
            Cotizacion = request.Cotizacion
        };

        var errores = _service.Validar(jugador);
        if (errores.Count > 0)
            return errores.Any(error => error.Contains("ya está registrado", StringComparison.OrdinalIgnoreCase))
                ? Conflict(new { codigo = "FUTBOLISTA_DUPLICADO", errores })
                : BadRequest(new { codigo = "DATOS_FUTBOLISTA_INVALIDOS", errores });

        if (request.EquipoId <= 0 || request.Cotizacion < 0 || request.Cotizacion > 99999999.99m)
            return BadRequest(new
            {
                codigo = "DATOS_FUTBOLISTA_INVALIDOS",
                errores = new[]
                {
                    request.EquipoId <= 0 ? "El equipo no es válido." : string.Empty,
                    request.Cotizacion < 0 || request.Cotizacion > 99999999.99m
                        ? "La cotización debe estar entre $0 y $99.999.999,99."
                        : string.Empty
                }.Where(error => error.Length > 0)
            });

        try
        {
            jugador.Id = _service.Crear(jugador);
            return CreatedAtAction(nameof(GetById), new { id = jugador.Id }, jugador);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_FUTBOLISTA_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return NotFound(new { codigo = "EQUIPO_O_POSICION_INEXISTENTE", error = "El equipo o la posición indicada no existe." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "FUTBOLISTA_DUPLICADO", error = "El futbolista ya está registrado." });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID debe ser mayor que cero." });

        try
        {
            var filas = _service.BorrarPorId(new Jugador { Id = id });
            return filas == 0
                ? NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "No existe el futbolista indicado." })
                : Ok(new { message = "Futbolista eliminado correctamente.", id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_JUGADOR_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new { codigo = "JUGADOR_CON_RELACIONES", error = "El futbolista tiene puntuaciones o plantillas relacionadas." });
        }
    }

    private static int ResolverPosicion(string? posicion)
    {
        return posicion?.Trim().ToUpperInvariant() switch
        {
            "ARQ" or "ARQUERO" => 1,
            "DEF" or "DEFENSOR" => 2,
            "MED" or "MEDIOCAMPISTA" or "VOLANTE" => 3,
            "DEL" or "DELANTERO" => 4,
            _ => 0
        };
    }

    private static DateOnly? ParsearFecha(string? fecha)
        => DateOnly.TryParseExact(fecha, "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var resultado)
            ? resultado
            : null;
}
