using Microsoft.AspNetCore.Mvc;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PosicionController : ControllerBase
{
    private readonly ServicePosicion _service;

    public PosicionController(ServicePosicion service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("Obtener posiciones")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get() => Ok(_service.ObtenerTodas());

    [HttpGet("Obtener posicion por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_POSICION_INVALIDO", error = "El ID de la posición debe ser mayor que cero." });
        if (id > 4)
            return BadRequest(new { codigo = "ID_POSICION_INVALIDO", error = "Solo existen 4 posiciones." });

        var posicion = _service.ObtenerPorId(id);

        return posicion == null
            ? NotFound(new { codigo = "POSICION_NO_ENCONTRADA", error = "No existe la posición indicada." })
            : Ok(posicion);
    }
}
