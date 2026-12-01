using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantillaSuplenteController : ControllerBase
{
    private readonly ServicePlantillaSuplente _service;
    public PlantillaSuplenteController(ServicePlantillaSuplente service) { _service = service; }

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
            bool ok = _service.AgregarSuplente(plantillaId.Value, jugadorId.Value);
            return ok
                ? Ok(new { message = "Suplente agregado correctamente.", plantillaId = plantillaId.Value, jugadorId = jugadorId.Value })
                : Conflict(new { codigo = "SUPLENTE_NO_AGREGADO", error = "No se pudo agregar el suplente." });
        }
        catch (ArgumentException ex)
        {
            if (ex.Message.Contains("plantilla indicada no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "La plantilla indicada no existe." });

            if (ex.Message.Contains("jugador indicado no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "El jugador indicado no existe." });

            return BadRequest(new { codigo = "DATOS_SUPLENTE_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "SUPLENTE_DUPLICADO", error = "El jugador ya está asignado como suplente en esa plantilla." });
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
            bool ok = _service.RemoverSuplente(plantillaId.Value, jugadorId.Value);
            return ok
                ? Ok(new { message = "Suplente removido correctamente.", plantillaId = plantillaId.Value, jugadorId = jugadorId.Value })
                : NotFound(new { codigo = "SUPLENTE_NO_ENCONTRADO", error = "No existe ese suplente en la plantilla indicada." });
        }
        catch (ArgumentException ex)
        {
            if (ex.Message.Contains("plantilla indicada no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "La plantilla indicada no existe." });

            if (ex.Message.Contains("jugador indicado no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "El jugador indicado no existe." });

            return BadRequest(new { codigo = "DATOS_SUPLENTE_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return NotFound(new { codigo = "PLANTILLA_O_JUGADOR_NO_EXISTE", error = "La plantilla o el jugador indicado no existe." });
        }
    }
}
