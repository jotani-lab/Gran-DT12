namespace ProyectoCore.DTOs;

public class CrearJugadorRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Apellido { get; set; }
    public string? Apodo { get; set; }
    public string? FechaNacimiento { get; set; }
    public int EquipoId { get; set; }
    public int? PosicionId { get; set; }
    public string? Posicion { get; set; }
    public decimal Cotizacion { get; set; }
}
