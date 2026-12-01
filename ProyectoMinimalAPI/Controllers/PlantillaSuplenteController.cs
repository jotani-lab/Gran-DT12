using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantillaSuplenteController : ControllerBase
{
    private readonly ServicePlantillaSuplente _service;

    public PlantillaSuplenteController(ServicePlantillaSuplente service)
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
            return _service.AgregarSuplente(plantillaId, jugadorId)
                ? Ok(new { mensaje = "Suplente agregado correctamente.", plantillaId, jugadorId })
                : Conflict(new { codigo = "SUPLENTE_NO_AGREGADO", error = "No se pudo agregar el suplente." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "SUPLENTE_DUPLICADO", error = "El jugador ya está asignado como suplente en esa plantilla." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "PLANTILLA_O_JUGADOR_INEXISTENTE", error = "La plantilla o el jugador indicado no existe." });
        }
    }

    [HttpDelete("Borrar idJugador de idPlantilla")]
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
            return _service.RemoverSuplente(plantillaId, jugadorId)
                ? Ok(new { mensaje = "Suplente removido correctamente.", plantillaId, jugadorId })
                : NotFound(new { codigo = "SUPLENTE_NO_ENCONTRADO", error = "No existe ese suplente en la plantilla indicada." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "PLANTILLA_O_JUGADOR_INEXISTENTE", error = "La plantilla o el jugador indicado no existe." });
        }
    }
}
