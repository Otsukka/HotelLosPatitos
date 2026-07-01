using HotelLosPatitos.Models;

namespace HotelLosPatitos.ViewModels;

public class VerReservasViewModel
{
    public List<Reservacion> Reservaciones { get; set; } = [];
    public int? IdHabitacion { get; set; }
    public string? NombreHabitacion { get; set; }
}
