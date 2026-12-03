using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api")]
public class PlantillaTitularController : ControllerBase
{
    private readonly ServicePlantillaTitular _service;
    public PlantillaTitularController(ServicePlantillaTitular service) { _service = service; }

    [HttpPost("plantillas/{plantillaId:int}/titulares/{jugadorId:int}")]
    public IActionResult Add(int plantillaId, int jugadorId)
    {
        if (plantillaId <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

        try
        {
            bool ok = _service.AgregarTitular(plantillaId, jugadorId);
            return ok
                ? Ok(new { message = "Titular agregado correctamente.", plantillaId = plantillaId, jugadorId = jugadorId })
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

    [HttpDelete("plantillas/{plantillaId:int}/titulares/{jugadorId:int}")]
    public IActionResult Remove(int plantillaId, int jugadorId)
    {
        if (plantillaId <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a cero." });

        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

        try
        {
            bool ok = _service.RemoverTitular(plantillaId, jugadorId);
            return ok
                ? Ok(new { message = "Titular removido correctamente.", plantillaId = plantillaId, jugadorId = jugadorId })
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
