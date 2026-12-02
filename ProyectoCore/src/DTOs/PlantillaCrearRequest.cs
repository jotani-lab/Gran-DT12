namespace ProyectoCore.DTOs;

public class CrearPlantillaRequest
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = "Mi Plantilla";
    public decimal PresupuestoMaximo { get; set; } = 100000000.00m;
}
