using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;


namespace ProyectoMinimalAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class PuntuacionController : ControllerBase
{
   private readonly ServicePuntuacion _service;
   public PuntuacionController(ServicePuntuacion service) { _service = service; }


   [HttpGet("Obtener por idJugador")]
   public IActionResult GetByJugador([FromQuery] int jugadorId)
   {
       try
       {
           return Ok(_service.ObtenerPorJugadorId(jugadorId).Select(PuntuacionResponse.DesdePuntuacion));
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { error = ex.Message });
       }
   }

   [HttpGet("Obtener todas las puntuaciones")]
    public IActionResult GetAll() => Ok(_service.ObtenerTodas().Select(PuntuacionResponse.DesdePuntuacion));

   [HttpGet("Obtener puntuacion por idPuntuacion")]
   public IActionResult GetById([FromQuery] int idPuntuacion)
   {
       try
       {
           var puntuacion = _service.ObtenerPorId(idPuntuacion);
           return puntuacion == null ? NotFound() : Ok(PuntuacionResponse.DesdePuntuacion(puntuacion));
       }
       catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
   }

   [HttpGet("Obtener puntuaciones por mes")]
   public IActionResult GetByMes([FromQuery] int nroMes)
   {
    try { return Ok(_service.ObtenerPorMes(nroMes).Select(PuntuacionResponse.DesdePuntuacion)); }
       catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
   }

   [HttpGet("obtener puntuacion por idJugador, nroMes y nroFecha")]
   public IActionResult GetByJugadorMesFecha([FromQuery] int jugadorId, [FromQuery] int nroMes, [FromQuery] int nroFecha)
   {
       try
       {
           var puntuacion = _service.ObtenerPorJugadorMesFecha(jugadorId, nroMes, nroFecha);
           return puntuacion == null
               ? NotFound(new { error = "No existe una puntuación para ese jugador, mes y fecha." })
               : Ok(PuntuacionResponse.DesdePuntuacion(puntuacion));
       }
       catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
   }


   [HttpPost("Registrar puntuacion")]
    public IActionResult Post([FromBody] PuntuacionRequest request)
   {
       if (request == null)
           return BadRequest(new { error = "Los datos de la puntuación son obligatorios." });

       try
       {
           var puntuacion = new Puntuacion
           {
               JugadorId = request.JugadorId,
               NroMes = request.NroMes,
               NroFecha = request.NroFecha,
               Nota = request.Nota
           };
           return Registrar(puntuacion);
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { error = ex.Message });
       }
   }


   [HttpPost("Poner puntaje")]
    public IActionResult PonerPuntaje([FromQuery] int jugadorId, [FromQuery] int nroMes, [FromQuery] int nroFecha, [FromBody] PuntuarJugadorRequest request)
   {
       if (request == null)
           return BadRequest(new { error = "Los datos de la puntuación son obligatorios." });

       try
       {
           var puntuacion = new Puntuacion
           {
               JugadorId = jugadorId,
               NroMes = nroMes,
               NroFecha = nroFecha,
               Nota = request.Nota
           };

           return Registrar(puntuacion);
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { error = ex.Message });
       }
   }

   private IActionResult Registrar(Puntuacion puntuacion)
   {
       try
       {
           bool ok = _service.RegistrarPuntuacion(puntuacion);
           if (!ok)
               return BadRequest(new { error = "No se pudo registrar la puntuación." });

           var registrada = _service.ObtenerPorId(puntuacion.IdPuntuacion);
           return Ok(new
           {
               message = "Puntuación registrada con éxito.",
               puntuacion = PuntuacionResponse.DesdePuntuacion(registrada ?? puntuacion)
           });
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { error = ex.Message });
       }
       catch (MySqlException ex) when (ex.Number == 1452)
       {
           return BadRequest(new { error = "No existe el jugador indicado." });
       }
   }

   [HttpPut("Actualizar puntuacion existente")]
    public IActionResult Put([FromQuery] int idPuntuacion, [FromBody] PuntuacionUpdateRequest request)
   {
       try
       {
           if (request == null)
               return BadRequest(new { error = "Los datos de la puntuación son obligatorios." });

           var actual = _service.ObtenerPorId(idPuntuacion);
           if (actual == null)
               return NotFound(new { error = "No existe la puntuación indicada." });

           var puntuacion = new Puntuacion
           {
               IdPuntuacion = idPuntuacion,
               JugadorId = request.JugadorId ?? actual.JugadorId,
               NroMes = request.NroMes ?? actual.NroMes,
               NroFecha = request.NroFecha ?? actual.NroFecha,
               Nota = request.Nota ?? actual.Nota
           };

           bool ok = _service.ActualizarPuntuacion(puntuacion);
           if (!ok)
               return NotFound(new { error = "No existe la puntuación indicada." });

           var actualizada = _service.ObtenerPorId(idPuntuacion);
           return Ok(new
           {
               message = "Puntuación actualizada con éxito.",
               puntuacion = PuntuacionResponse.DesdePuntuacion(actualizada ?? puntuacion)
           });
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { error = ex.Message });
       }
       catch (MySqlException ex) when (ex.Number == 1062)
       {
           return Conflict(new { error = "Ya existe una puntuación para ese jugador, mes y fecha." });
       }
       catch (MySqlException ex) when (ex.Number == 1452)
       {
           return BadRequest(new { error = "No existe el jugador indicado." });
       }
   }

   [HttpDelete("Borrar por ID")]
   public IActionResult Delete([FromBody] Puntuacion puntuacion)
   {
       try
       {
           bool ok = _service.BorrarPorId(puntuacion);
           return ok ? Ok(new { message = "Puntuación eliminada con éxito." })
                     : NotFound(new { error = "No existe la puntuación indicada." });
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { error = ex.Message });
       }
   }
}



