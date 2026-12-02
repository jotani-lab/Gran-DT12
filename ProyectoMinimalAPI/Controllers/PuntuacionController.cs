using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;


namespace ProyectoMinimalAPI.Controllers;


[ApiController]
[Route("api")]
public class PuntuacionController : ControllerBase
{
   private readonly ServicePuntuacion _service;
   public PuntuacionController(ServicePuntuacion service) { _service = service; }


   [HttpGet("ObtenerJugador")]
   public IActionResult GetByJugador([FromQuery] int? jugadorId)
   {
       if (jugadorId == null)
           return BadRequest(new { codigo = "ID_JUGADOR_OBLIGATORIO", error = "El ID del jugador es obligatorio." });

       if (jugadorId <= 0)
           return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

       try
       {
           var puntuaciones = _service.ObtenerPorJugadorId(jugadorId.Value);
           return puntuaciones.Count == 0
               ? NotFound(new { codigo = "PUNTUACIONES_NO_ENCONTRADAS", error = "No existen puntuaciones para el jugador indicado." })
               : Ok(puntuaciones.Select(PuntuacionResponse.DesdePuntuacion));
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = ex.Message });
       }
   }

   [HttpGet("Todos")]
    public IActionResult GetAll() => Ok(_service.ObtenerTodas().Select(PuntuacionResponse.DesdePuntuacion));

   [HttpGet("ObtenerId")]
   public IActionResult GetById([FromQuery] int? idPuntuacion)
   {
       if (idPuntuacion == null)
           return BadRequest(new { codigo = "ID_PUNTUACION_OBLIGATORIO", error = "El ID de la puntuación es obligatorio." });

       if (idPuntuacion <= 0)
           return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = "El ID de la puntuación debe ser mayor a cero." });

       try
       {
           var puntuacion = _service.ObtenerPorId(idPuntuacion.Value);
           return puntuacion == null
               ? NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe una puntuación con el ID indicado." })
               : Ok(PuntuacionResponse.DesdePuntuacion(puntuacion));
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = ex.Message });
       }
   }

   [HttpGet("ObtenerMes")]
   public IActionResult GetByMes([FromQuery] int? nroMes)
   {
       if (nroMes == null)
           return BadRequest(new { codigo = "MES_OBLIGATORIO", error = "El número de mes es obligatorio." });

       if (nroMes <= 0 || nroMes > 12)
           return BadRequest(new { codigo = "MES_INVALIDO", error = "El número de mes debe estar entre 1 y 12." });

       try
       {
           var puntuaciones = _service.ObtenerPorMes(nroMes.Value);
           return puntuaciones.Count == 0
               ? NotFound(new { codigo = "PUNTUACIONES_NO_ENCONTRADAS", error = "No existen puntuaciones para el mes indicado." })
               : Ok(puntuaciones.Select(PuntuacionResponse.DesdePuntuacion));
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "MES_INVALIDO", error = ex.Message });
       }
   }

   [HttpGet("ObtenerJugadorMesFecha")]
   public IActionResult GetByJugadorMesFecha([FromQuery] int? jugadorId, [FromQuery] int? nroMes, [FromQuery] int? nroFecha)
   {
       if (jugadorId == null)
           return BadRequest(new { codigo = "ID_JUGADOR_OBLIGATORIO", error = "El ID del jugador es obligatorio." });

       if (jugadorId <= 0)
           return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a cero." });

       if (nroMes == null)
           return BadRequest(new { codigo = "MES_OBLIGATORIO", error = "El número de mes es obligatorio." });

       if (nroMes <= 0 || nroMes > 12)
           return BadRequest(new { codigo = "MES_INVALIDO", error = "El número de mes debe estar entre 1 y 12." });

       if (nroFecha == null)
           return BadRequest(new { codigo = "FECHA_OBLIGATORIA", error = "El número de fecha es obligatorio." });

       if (nroFecha <= 0 || nroFecha > 31)
           return BadRequest(new { codigo = "FECHA_INVALIDA", error = "El número de fecha debe estar entre 1 y 31." });

       try
       {
           var puntuacion = _service.ObtenerPorJugadorMesFecha(jugadorId.Value, nroMes.Value, nroFecha.Value);
           return puntuacion == null
               ? NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe una puntuación para ese jugador, mes y fecha." })
               : Ok(PuntuacionResponse.DesdePuntuacion(puntuacion));
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "PUNTUACION_INVALIDA", error = ex.Message });
       }
   }


   [HttpPost("Registro")]
    public IActionResult Post([FromBody] PuntuacionRequest? request)
   {
       if (request == null)
           return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });

       try
       {
           var puntuacion = new Puntuacion
           {
               JugadorId = request.JugadorId,
               NroMes = request.NroMes,
               NroFecha = request.NroFecha,
               Nota = request.Nota
           };

           var errores = _service.Validar(puntuacion);
           if (errores.Count > 0)
               return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", errores });

           return Registrar(puntuacion);
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", error = ex.Message });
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
           return NotFound(new { error = "No existe el jugador indicado." });
       }
       catch (MySqlException ex) when (ex.Number == 1062)
       {
           return Conflict(new { error = "Ya existe una puntuación con el mismo jugador y fecha." });
       }
   }

   [HttpPut("Actualizar")]
    public IActionResult Put([FromQuery] int? idPuntuacion, [FromBody] PuntuacionUpdateRequest? request)
   {
       if (idPuntuacion == null)
           return BadRequest(new { codigo = "ID_PUNTUACION_OBLIGATORIO", error = "El ID de la puntuación es obligatorio." });

       if (idPuntuacion <= 0)
           return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = "El ID de la puntuación debe ser mayor a cero." });

       if (request == null)
           return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });

       try
       {
           var actual = _service.ObtenerPorId(idPuntuacion.Value);
           if (actual == null)
               return NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." });

           var puntuacion = new Puntuacion
           {
               IdPuntuacion = idPuntuacion.Value,
               JugadorId = actual.JugadorId,
               NroMes = actual.NroMes,
               NroFecha = actual.NroFecha,
               Nota = request.Nota
           };

           var errores = _service.Validar(puntuacion);
           if (puntuacion.IdPuntuacion <= 0)
               errores.Add("El ID de la puntuación debe ser mayor a 0.");

           if (errores.Count > 0)
               return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", errores });

           bool ok = _service.ActualizarPuntuacion(puntuacion);
           if (!ok)
               return NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." });

           var actualizada = _service.ObtenerPorId(idPuntuacion.Value);
           return Ok(new
           {
               message = "Puntuación actualizada con éxito.",
               puntuacion = PuntuacionResponse.DesdePuntuacion(actualizada ?? puntuacion)
           });
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", error = ex.Message });
       }
       catch (MySqlException ex) when (ex.Number == 1062)
       {
           return Conflict(new { codigo = "PUNTUACION_DUPLICADA", error = "Ya existe una puntuación para ese jugador, mes y fecha." });
       }
   }

   [HttpDelete("BorrarId")]
   public IActionResult Delete([FromBody] Puntuacion? puntuacion)
   {
       if (puntuacion == null)
           return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });

       if (puntuacion.IdPuntuacion <= 0)
           return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = "El ID de la puntuación debe ser mayor a cero." });

       try
       {
           bool ok = _service.BorrarPorId(puntuacion);
           return ok
               ? Ok(new { message = "Puntuación eliminada con éxito." })
               : NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." });
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = ex.Message });
       }
   }

   [HttpPost("futbolistas/{jugadorId:int}/puntuaciones")]
   public IActionResult RegistrarPorFutbolista(int jugadorId, [FromBody] PuntuacionRequest? request)
   {
       if (request == null)
           return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });

       int nroMes;
       int nroFecha;
       decimal nota = request.Puntos ?? request.Nota;

       if (!string.IsNullOrWhiteSpace(request.Fecha))
       {
           if (!DateTime.TryParseExact(request.Fecha, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                   System.Globalization.DateTimeStyles.None, out var fecha))
               return BadRequest(new { codigo = "FECHA_INVALIDA", error = "El formato de fecha debe ser yyyy-MM-dd." });
           nroMes = fecha.Month;
           nroFecha = fecha.Day;
       }
       else
       {
           nroMes = request.NroMes;
           nroFecha = request.NroFecha;
       }

       var puntuacion = new Puntuacion
       {
           JugadorId = jugadorId,
           NroMes = nroMes,
           NroFecha = nroFecha,
           Nota = nota
       };

       var errores = _service.Validar(puntuacion);
       if (errores.Count > 0)
       {
           if (errores.Any(error => error.Contains("ya existe", StringComparison.OrdinalIgnoreCase)))
               return Conflict(new { codigo = "PUNTUACION_DUPLICADA", errores });
           return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", errores });
       }

       try
       {
           if (!_service.RegistrarPuntuacion(puntuacion))
               return BadRequest(new { codigo = "PUNTUACION_NO_REGISTRADA", error = "No se pudo registrar la puntuación." });

           var registrada = _service.ObtenerPorJugadorMesFecha(jugadorId, nroMes, nroFecha);
           return StatusCode(StatusCodes.Status201Created, new
           {
               message = "Puntuación registrada con éxito.",
               puntuacion = PuntuacionResponse.DesdePuntuacion(registrada ?? puntuacion)
           });
       }
       catch (ArgumentException ex)
       {
           return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", error = ex.Message });
       }
       catch (MySqlException ex) when (ex.Number == 1452)
       {
           return NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "No existe el futbolista indicado." });
       }
       catch (MySqlException ex) when (ex.Number == 1062)
       {
           return Conflict(new { codigo = "PUNTUACION_DUPLICADA", error = "Ya existe una puntuación para ese futbolista y fecha." });
       }
   }
}



