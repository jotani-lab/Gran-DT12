using Microsoft.AspNetCore.Mvc;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PosicionController : ControllerBase
{
    private readonly ServicePosicion _service;
    public PosicionController(ServicePosicion service) { _service = service; }

    [HttpGet("Obtener posiciones")]
    public IActionResult Get() => Ok(_service.ObtenerTodas());

    [HttpGet("Obtener posicion por ID")]
    public IActionResult GetById([FromQuery] int? id)
    {
        if (id == null)
            return BadRequest(new { codigo = "ID_POSICION_OBLIGATORIO", error = "El ID de la posición es obligatorio." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_POSICION_INVALIDO", error = "El ID de la posición debe ser mayor que cero." });

        try
        {
            var res = _service.ObtenerPorId(id.Value);
            return res == null
                ? NotFound(new { codigo = "POSICION_NO_ENCONTRADA", error = "No existe una posición con el ID indicado." })
                : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_POSICION_INVALIDO", error = ex.Message });
        }
    }
}
