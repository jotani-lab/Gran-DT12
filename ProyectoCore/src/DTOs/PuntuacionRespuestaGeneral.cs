using ProyectoCore.Models;

namespace ProyectoCore.DTOs;


//usado para obtener todas las puntuaciones, del mes, por id, por jugador, etc.
public class PuntuacionResponse
{
    public int IdPuntuacion { get; set; }
    public int JugadorId { get; set; }
    public int NroMes { get; set; }
    public int NroFecha { get; set; }
    public decimal Nota { get; set; }

    public static PuntuacionResponse DesdePuntuacion(Puntuacion puntuacion) => new()
    {
        IdPuntuacion = puntuacion.IdPuntuacion,
        JugadorId = puntuacion.JugadorId,
        NroMes = puntuacion.NroMes,
        NroFecha = puntuacion.NroFecha,
        Nota = puntuacion.Nota
    };
}
