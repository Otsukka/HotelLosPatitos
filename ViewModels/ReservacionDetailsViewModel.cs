using HotelLosPatitos.Models;

namespace HotelLosPatitos.ViewModels;

public class ReservacionDetailsViewModel
{
    public Reservacion Reservacion { get; set; } = new();
    public string CodigoHabitacion { get; set; } = string.Empty;
    public string TipoHabitacionNombre { get; set; } = string.Empty;
    public int CantidadHuespedesPermitidos { get; set; }
}
