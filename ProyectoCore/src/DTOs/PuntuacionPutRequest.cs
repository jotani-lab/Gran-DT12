namespace ProyectoCore.DTOs;

public class PuntuacionUpdateRequest
{
    public int? JugadorId { get; set; }
    public int? NroMes { get; set; }
    public int? NroFecha { get; set; }
    public decimal? Nota { get; set; }
}
