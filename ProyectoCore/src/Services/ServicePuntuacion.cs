using Microsoft.VisualBasic;
using ProyectoCore.Models;
using ProyectoCore.Repositories.Interfaces;


namespace ProyectoCore.Services;


public class ServicePuntuacion
{
   private readonly IRepoPuntuacion _repo;
   public ServicePuntuacion(IRepoPuntuacion repo) { _repo = repo; }

   public List<string> Validar(Puntuacion puntuacion)
   {
       var errores = new List<string>();
       var existe = _repo.ObtenerPorJugadorMesFecha(puntuacion.JugadorId, puntuacion.NroMes, puntuacion.NroFecha);

       if (puntuacion is null)
       {
           errores.Add("Se debe ingresar una puntuación.");
           return errores;
       }

       if (puntuacion.JugadorId <= 0)
           errores.Add("El ID del jugador debe ser mayor a 0.");

       if (puntuacion.NroMes <= 0 || puntuacion.NroMes > 12)
           errores.Add("El número de mes debe estar entre 1 y 12.");

       if (puntuacion.NroFecha <= 0 || puntuacion.NroFecha >= 31)
           errores.Add("El número de fecha debe ser menor a 31.");

       if (puntuacion.Nota < 1.0m || puntuacion.Nota > 10.0m)
           errores.Add("La nota debe ser decimal entre 1.0 y 10.0.");

        if (existe != null)
            errores.Add("Ya existe una puntuación con el mismo jugador y fecha.");

       return errores;
   }

   public bool RegistrarPuntuacion(Puntuacion puntuacion)
   {
       var errores = Validar(puntuacion);
       if (errores.Count > 0)
           throw new ArgumentException(string.Join(" ", errores), nameof(puntuacion));
        
       return _repo.RegistrarPuntuacion(puntuacion);
   }

   public bool ActualizarPuntuacion(Puntuacion puntuacion)
   {
       var errores = Validar(puntuacion);
       if (puntuacion is not null && puntuacion.IdPuntuacion <= 0)
           errores.Add("El ID de la puntuación debe ser mayor a 0.");
       if (errores.Count > 0)
           throw new ArgumentException(string.Join(" ", errores), nameof(puntuacion));

    return _repo.ActualizarPuntuacion(puntuacion!);
   }

   public bool BorrarPorId(Puntuacion puntuacion)
   {
        if (puntuacion is null)
            throw new ArgumentOutOfRangeException(nameof(puntuacion.IdPuntuacion), "No existe esta puntuación.");

        if (puntuacion.IdPuntuacion <= 0)
            throw new ArgumentOutOfRangeException(nameof(puntuacion.IdPuntuacion), "El ID de la puntuación debe ser mayor a 0.");
        return _repo.BorrarPorId(puntuacion);
   }

   public Puntuacion? ObtenerPorId(int idPuntuacion)
   {
       if (idPuntuacion <= 0)
           throw new ArgumentOutOfRangeException(nameof(idPuntuacion), "El ID de la puntuación debe ser mayor a 0.");
       return _repo.ObtenerPorId(idPuntuacion);
   }

   public List<Puntuacion> ObtenerTodas() => _repo.ObtenerTodas();

   public List<Puntuacion> ObtenerPorJugadorId(int jugadorId)
   {
       if (jugadorId <= 0)
           throw new ArgumentOutOfRangeException(nameof(jugadorId), "El ID del jugador debe ser mayor a 0.");
       return _repo.ObtenerPorJugadorId(jugadorId);
   }

   public List<Puntuacion> ObtenerPorMes(int nroMes)
   {
       if (nroMes <= 0 || nroMes > 12)
           throw new ArgumentOutOfRangeException(nameof(nroMes), "El número de mes debe estar entre 1 y 12.");
       return _repo.ObtenerPorMes(nroMes);
   }

   public Puntuacion? ObtenerPorJugadorMesFecha(int jugadorId, int nroMes, int nroFecha)
   {
       if (jugadorId <= 0)
           throw new ArgumentOutOfRangeException(nameof(jugadorId), "El ID del jugador debe ser mayor a 0.");
       if (nroMes <= 0 || nroMes > 12)
           throw new ArgumentOutOfRangeException(nameof(nroMes), "El número de mes debe estar entre 1 y 12.");
       if (nroFecha <= 0 || nroFecha >= 50)
           throw new ArgumentOutOfRangeException(nameof(nroFecha), "El número de fecha debe ser menor a 50.");
       return _repo.ObtenerPorJugadorMesFecha(jugadorId, nroMes, nroFecha);
   }
}



