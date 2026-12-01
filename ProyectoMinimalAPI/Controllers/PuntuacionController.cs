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

    public PuntuacionController(ServicePuntuacion service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("Obtener por idJugador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetByJugador(int jugadorId)
    {
        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a 0." });

        return Ok(_service.ObtenerPorJugadorId(jugadorId).Select(PuntuacionResponse.DesdePuntuacion));
    }

    [HttpGet("Obtener todas las puntuaciones")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(_service.ObtenerTodas().Select(PuntuacionResponse.DesdePuntuacion));

    [HttpGet("Obtener puntuacion por idPuntuacion")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int idPuntuacion)
    {
        if (idPuntuacion <= 0)
            return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = "El ID de la puntuación debe ser mayor a 0." });

        var puntuacion = _service.ObtenerPorId(idPuntuacion);
        return puntuacion == null
            ? NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." })
            : Ok(PuntuacionResponse.DesdePuntuacion(puntuacion));
    }

    [HttpGet("Obtener puntuaciones por mes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetByMes(int nroMes)
    {
        if (nroMes <= 0 || nroMes > 12)
            return BadRequest(new { codigo = "MES_INVALIDO", error = "El número de mes debe estar entre 1 y 12." });

        return Ok(_service.ObtenerPorMes(nroMes).Select(PuntuacionResponse.DesdePuntuacion));
    }

    [HttpGet("obtener puntuacion por idJugador, nroMes y nroFecha")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetByJugadorMesFecha(int jugadorId, int nroMes, int nroFecha)
    {
        if (jugadorId <= 0)
            return BadRequest(new { codigo = "ID_JUGADOR_INVALIDO", error = "El ID del jugador debe ser mayor a 0." });
        if (nroMes <= 0 || nroMes > 12)
            return BadRequest(new { codigo = "MES_INVALIDO", error = "El número de mes debe estar entre 1 y 12." });
        if (nroFecha <= 0 || nroFecha >= 50)
            return BadRequest(new { codigo = "FECHA_INVALIDA", error = "El número de fecha debe ser menor a 50." });

        var puntuacion = _service.ObtenerPorJugadorMesFecha(jugadorId, nroMes, nroFecha);
        return puntuacion == null
            ? NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe una puntuación para ese jugador, mes y fecha." })
            : Ok(PuntuacionResponse.DesdePuntuacion(puntuacion));
    }

    [HttpPost("Registrar puntuacion")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Post([FromBody] PuntuacionRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });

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

    [HttpPost("Poner puntaje")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult PonerPuntaje(int jugadorId, int nroMes, int nroFecha, [FromBody] PuntuarJugadorRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });

        var puntuacion = new Puntuacion
        {
            JugadorId = jugadorId,
            NroMes = nroMes,
            NroFecha = nroFecha,
            Nota = request.Nota
        };

        var errores = _service.Validar(puntuacion);
        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", errores });

        return Registrar(puntuacion);
    }

    private IActionResult Registrar(Puntuacion puntuacion)
    {
        try
        {
            if (!_service.RegistrarPuntuacion(puntuacion))
                return BadRequest(new { codigo = "PUNTUACION_NO_REGISTRADA", error = "No se pudo registrar la puntuación." });

            var registrada = _service.ObtenerPorId(puntuacion.IdPuntuacion);
            return Ok(new
            {
                mensaje = "Puntuación registrada con éxito.",
                puntuacion = PuntuacionResponse.DesdePuntuacion(registrada ?? puntuacion)
            });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "JUGADOR_INEXISTENTE", error = "No existe el jugador indicado." });
        }
    }

    [HttpPut("Actualizar puntuacion existente")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Put(int idPuntuacion, [FromBody] PuntuacionUpdateRequest request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });
        if (idPuntuacion <= 0)
            return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = "El ID de la puntuación debe ser mayor a 0." });

        var actual = _service.ObtenerPorId(idPuntuacion);
        if (actual == null)
            return NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." });

        var puntuacion = new Puntuacion
        {
            IdPuntuacion = idPuntuacion,
            JugadorId = request.JugadorId ?? actual.JugadorId,
            NroMes = request.NroMes ?? actual.NroMes,
            NroFecha = request.NroFecha ?? actual.NroFecha,
            Nota = request.Nota ?? actual.Nota
        };

        var errores = _service.Validar(puntuacion);
        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_PUNTUACION_INVALIDOS", errores });

        try
        {
            if (!_service.ActualizarPuntuacion(puntuacion))
                return NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." });

            var actualizada = _service.ObtenerPorId(idPuntuacion);
            return Ok(new
            {
                mensaje = "Puntuación actualizada con éxito.",
                puntuacion = PuntuacionResponse.DesdePuntuacion(actualizada ?? puntuacion)
            });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "PUNTUACION_DUPLICADA", error = "Ya existe una puntuación para ese jugador, mes y fecha." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return BadRequest(new { codigo = "JUGADOR_INEXISTENTE", error = "No existe el jugador indicado." });
        }
    }

    [HttpDelete("Borrar por ID")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(Puntuacion puntuacion)
    {
        if (puntuacion == null)
            return BadRequest(new { codigo = "DATOS_PUNTUACION_OBLIGATORIOS", error = "Los datos de la puntuación son obligatorios." });
        if (puntuacion.IdPuntuacion <= 0)
            return BadRequest(new { codigo = "ID_PUNTUACION_INVALIDO", error = "El ID de la puntuación debe ser mayor a 0." });

        return _service.BorrarPorId(puntuacion)
            ? Ok(new { mensaje = "Puntuación eliminada con éxito." })
            : NotFound(new { codigo = "PUNTUACION_NO_ENCONTRADA", error = "No existe la puntuación indicada." });
    }
}



