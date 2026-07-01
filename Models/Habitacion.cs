using System.ComponentModel.DataAnnotations;

namespace HotelLosPatitos.Models;

public partial class Habitacion
{
    public int Id { get; set; }

    [Display(Name = "Código")]
    public string CodigoDeHabitacion { get; set; } = null!;

    [Display(Name = "Nombre de Habitación")]
    public string NombreDeHabitacion { get; set; } = null!;

    [Display(Name = "Huéspedes Permitidos")]
    public int CantidadDeHuespedesPermitidos { get; set; }

    [Display(Name = "Camas")]
    public int CantidadDeCamas { get; set; }

    [Display(Name = "Baños")]
    public int CantidadDeBanos { get; set; }

    [Display(Name = "Ubicación")]
    public string Ubicacion { get; set; } = null!;

    [Display(Name = "Encargado de Limpieza")]
    public string EncargadoDeLimpieza { get; set; } = null!;

    [Display(Name = "Tipo de Habitación")]
    public int TipoDeHabitacion { get; set; }

    [Display(Name = "Costo de Limpieza")]
    public decimal CostoDeLimpieza { get; set; }

    [Display(Name = "Costo de Reserva")]
    public decimal CostoDeReserva { get; set; }

    [Display(Name = "Fecha de Registro")]
    public DateTime FechaDeRegistro { get; set; }

    [Display(Name = "Fecha de Modificación")]
    public DateTime? FechaDeModificacion { get; set; }

    [Display(Name = "Estado")]
    public bool Estado { get; set; }
}
