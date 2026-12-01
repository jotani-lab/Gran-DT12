using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantillaTitularController : ControllerBase
{
    private readonly ServicePlantillaTitular _service;

    public PlantillaTitularController(ServicePlantillaTitular service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpPost("Agregar idJugador a idPlantilla")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Add(int plantillaId, int jugadorId)
    {
        if (plantillaId <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a 0." });
        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a 0." });

        try
        {
            return _service.AgregarTitular(plantillaId, jugadorId)
                ? Ok(new { mensaje = "Titular agregado correctamente.", plantillaId, jugadorId })
                : Conflict(new { codigo = "TITULAR_NO_AGREGADO", error = "No se pudo agregar el titular." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "TITULAR_DUPLICADO", error = "El jugador ya está asignado como titular en esa plantilla." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "PLANTILLA_O_JUGADOR_INEXISTENTE", error = "La plantilla o el jugador indicado no existe." });
        }

    }

    [HttpDelete("Remover idJugador de idPlantilla")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Remove(int plantillaId, int jugadorId)
    {
        if (plantillaId <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID de la plantilla debe ser mayor a 0." });
        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a 0." });

        try
        {
            return _service.RemoverTitular(plantillaId, jugadorId)
                ? Ok(new { mensaje = "Titular removido correctamente.", plantillaId, jugadorId })
                : NotFound(new { codigo = "TITULAR_NO_ENCONTRADO", error = "No existe ese titular en la plantilla indicada." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "PLANTILLA_O_JUGADOR_INEXISTENTE", error = "La plantilla o el jugador indicado no existe." });
        }
    }
}
