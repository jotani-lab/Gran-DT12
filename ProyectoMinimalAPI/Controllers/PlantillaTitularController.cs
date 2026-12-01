using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantillaTitularController : ControllerBase
{
    private readonly ServicePlantillaTitular _service;
    public PlantillaTitularController(ServicePlantillaTitular service) { _service = service; }

    [HttpPost("AgregarJugadorAPlantilla")]
    public IActionResult Add([FromQuery] int? plantillaId, [FromQuery] int? jugadorId)
    {
        if (plantillaId == null)
            return BadRequest(new { codigo = "ID_PLANTILLA_OBLIGATORIO", error = "El ID de la plantilla es obligatorio." });

        if (jugadorId == null)
            return BadRequest(new { codigo = "ID_JUGADOR_OBLIGATORIO", error = "El ID del jugador es obligatorio." });

        if (plantillaId <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

        try
        {
            bool ok = _service.AgregarTitular(plantillaId.Value, jugadorId.Value);
            return ok
                ? Ok(new { message = "Titular agregado correctamente.", plantillaId = plantillaId.Value, jugadorId = jugadorId.Value })
                : Conflict(new { codigo = "TITULAR_NO_AGREGADO", error = "No se pudo agregar el titular." });
        }
        catch (ArgumentException ex)
        {
            if (ex.Message.Contains("plantilla indicada no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "La plantilla indicada no existe." });

            if (ex.Message.Contains("jugador indicado no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "El jugador indicado no existe." });

            return BadRequest(new { codigo = "DATOS_TITULAR_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "TITULAR_DUPLICADO", error = "El jugador ya está asignado como titular en esa plantilla." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return NotFound(new { codigo = "PLANTILLA_O_JUGADOR_NO_EXISTE", error = "La plantilla o el jugador indicado no existe." });
        }
    }

    [HttpDelete("BorrarJugadorDePlantilla")]
    public IActionResult Remove([FromQuery] int? plantillaId, [FromQuery] int? jugadorId)
    {
        if (plantillaId == null)
            return BadRequest(new { codigo = "ID_PLANTILLA_OBLIGATORIO", error = "El ID de la plantilla es obligatorio." });

        if (jugadorId == null)
            return BadRequest(new { codigo = "ID_JUGADOR_OBLIGATORIO", error = "El ID del jugador es obligatorio." });

        if (plantillaId <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

        try
        {
            bool ok = _service.RemoverTitular(plantillaId.Value, jugadorId.Value);
            return ok
                ? Ok(new { message = "Titular removido correctamente.", plantillaId = plantillaId.Value, jugadorId = jugadorId.Value })
                : NotFound(new { codigo = "TITULAR_NO_ENCONTRADO", error = "No existe ese titular en la plantilla indicada." });
        }
        catch (ArgumentException ex)
        {
            if (ex.Message.Contains("plantilla indicada no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "La plantilla indicada no existe." });

            if (ex.Message.Contains("jugador indicado no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "El jugador indicado no existe." });

            return BadRequest(new { codigo = "DATOS_TITULAR_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return NotFound(new { codigo = "PLANTILLA_O_JUGADOR_NO_EXISTE", error = "La plantilla o el jugador indicado no existe." });
        }
    }
}
