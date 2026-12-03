using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ProyectoCore.DTOs;
using ProyectoCore.Models;
using ProyectoCore.Services;

namespace ProyectoMinimalAPI.Controllers;

[ApiController]
[Route("api")]
public class PlantillaController : ControllerBase
{
    private readonly ServicePlantilla _service;
    private readonly ServicePlantillaTitular _titulares;
    private readonly ServicePlantillaSuplente _suplentes;

    public PlantillaController(
        ServicePlantilla service,
        ServicePlantillaTitular titulares,
        ServicePlantillaSuplente suplentes)
    {
        _service = service;
        _titulares = titulares;
        _suplentes = suplentes;
    }

    [HttpGet("usuarios/{usuarioId:int}/plantillas")]
    public IActionResult GetByUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor que cero." });

        try
        {
            var plantillas = _service.ObtenerPorUsuarioId(usuarioId);
            return plantillas.Count == 0
                ? NotFound(new { codigo = "PLANTILLAS_NO_ENCONTRADAS", error = "El usuario no existe o no tiene plantillas." })
                : Ok(plantillas);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = ex.Message });
        }
    }

    [HttpPost("usuarios/{usuarioId:int}/plantillas")]
    public IActionResult Create(int usuarioId, [FromBody] CrearPlantillaRequest? request)
    {
        if (request == null)
            return BadRequest(new { codigo = "DATOS_PLANTILLA_OBLIGATORIOS", error = "Los datos de la plantilla son obligatorios." });

        if (usuarioId <= 0)
            return BadRequest(new { codigo = "ID_USUARIO_INVALIDO", error = "El ID del usuario debe ser mayor que cero." });

        var plantilla = new Plantilla
        {
            UsuarioId = usuarioId,
            Nombre = (request.Nombre ?? string.Empty).Trim(),
            Presupuesto = request.PresupuestoMaximo,
            CantidadJugadores = 20
        };

        var errores = _service.Validar(plantilla);
        if (errores.Count > 0)
            return BadRequest(new { codigo = "DATOS_PLANTILLA_INVALIDOS", errores });

        try
        {
            plantilla.Id = _service.Crear(plantilla);
            return Created($"/api/plantillas/{plantilla.Id}", plantilla);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_PLANTILLA_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return NotFound(new { codigo = "USUARIO_NO_EXISTE", error = "No existe el usuario indicado." });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "PLANTILLA_YA_EXISTE", error = "El usuario ya tiene una plantilla registrada." });
        }
    }

    [HttpGet("plantillas/{id:int}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID debe ser mayor que cero." });

        var plantilla = _service.ObtenerPorId(id);
        return plantilla == null
            ? NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." })
            : Ok(plantilla);
    }

    [HttpPost("plantillas/{id:int}/jugadores")]
    public IActionResult AddJugador(int id, [FromBody] PlantillaAgregarJugadorRequest? request)
    {
        if (request == null || request.FutbolistaId <= 0)
            return BadRequest(new { codigo = "DATOS_JUGADOR_INVALIDOS", error = "El futbolistaId es obligatorio y debe ser mayor que cero." });

        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID debe ser mayor que cero." });

        try
        {
            bool agrego = request.EsTitular
                ? _titulares.AgregarTitular(id, request.FutbolistaId)
                : _suplentes.AgregarSuplente(id, request.FutbolistaId);

            return agrego
                ? Ok(new { message = "Jugador agregado correctamente.", plantillaId = id, futbolistaId = request.FutbolistaId, esTitular = request.EsTitular })
                : Conflict(new { codigo = "JUGADOR_NO_AGREGADO", error = "No se pudo agregar el jugador." });
        }
        catch (ArgumentException ex)
        {
            if (ex.Message.Contains("plantilla indicada no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "La plantilla indicada no existe." });
            if (ex.Message.Contains("jugador indicado no existe", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { codigo = "JUGADOR_NO_ENCONTRADO", error = "El futbolista indicado no existe." });
            return Conflict(new { codigo = "JUGADOR_NO_VALIDO", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { codigo = "JUGADOR_YA_EN_PLANTILLA", error = "El jugador ya está asignado a la plantilla." });
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return NotFound(new { codigo = "PLANTILLA_O_JUGADOR_NO_EXISTE", error = "La plantilla o el futbolista no existe." });
        }
    }

    [HttpGet("plantillas/{id:int}/validez")]
    public IActionResult GetValidez(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID debe ser mayor que cero." });

        var plantilla = _service.ObtenerPorId(id);
        if (plantilla == null)
            return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." });

        var presupuestoDisponible = plantilla.Presupuesto;
        return Ok(new
        {
            plantillaId = id,
            valida = true,
            presupuestoMaximo = plantilla.Presupuesto,
            presupuestoDisponible,
            cantidadMaximaJugadores = plantilla.CantidadJugadores,
            titulares = 0,
            suplentes = 0,
            observaciones = new string[] { "Validez parcial: composición detallada disponible desde los recursos titulares y suplentes." }
        });
    }

    [HttpGet("plantillas/{id:int}/puntaje/{fecha}")]
    public IActionResult GetPuntaje(int id, string fecha)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID debe ser mayor que cero." });

        var plantilla = _service.ObtenerPorId(id);
        if (plantilla == null)
            return NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." });

        if (!DateTime.TryParseExact(fecha, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var fechaValida))
            return BadRequest(new { codigo = "FECHA_INVALIDA", error = "El formato de fecha debe ser yyyy-MM-dd." });

        var puntuacion = _service.PuntajeFecha(plantilla, fechaValida.Month, fechaValida.Day);
        return Ok(new
        {
            plantillaId = id,
            fecha,
            puntajeTotal = puntuacion
        });
    }

    [HttpDelete("plantillas/{id:int}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { codigo = "ID_PLANTILLA_INVALIDO", error = "El ID debe ser mayor que cero." });

        try
        {
            var filas = _service.BorrarPorId(new Plantilla { Id = id });
            return filas == 0
                ? NotFound(new { codigo = "PLANTILLA_NO_ENCONTRADA", error = "No existe la plantilla indicada." })
                : Ok(new { message = "Plantilla eliminada correctamente.", id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { codigo = "DATOS_PLANTILLA_INVALIDOS", error = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return Conflict(new { codigo = "PLANTILLA_CON_RELACIONES", error = "La plantilla tiene titulares o suplentes relacionados." });
        }
    }
}
