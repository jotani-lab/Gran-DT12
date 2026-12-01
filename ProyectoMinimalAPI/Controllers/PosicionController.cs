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
    public IActionResult GetById([FromQuery] int id)
    {
        try
        {
            var res = _service.ObtenerPorId(id);
            return res == null ? NotFound(new { error = "No existe la posición indicada." }) : Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
