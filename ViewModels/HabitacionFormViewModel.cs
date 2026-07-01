using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelLosPatitos.ViewModels;

public class HabitacionFormViewModel
{
    [Required(ErrorMessage = "El código es requerido.")]
    [MaxLength(7, ErrorMessage = "Máximo 7 caracteres.")]
    [Display(Name = "Código de Habitación")]
    public string CodigoDeHabitacion { get; set; } = null!;

    [Required(ErrorMessage = "El nombre es requerido.")]
    [MaxLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    [Display(Name = "Nombre de Habitación")]
    public string NombreDeHabitacion { get; set; } = null!;

    [Required(ErrorMessage = "La cantidad de huéspedes es requerida.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    [Display(Name = "Huéspedes Permitidos")]
    public int CantidadDeHuespedesPermitidos { get; set; }

    [Required(ErrorMessage = "La cantidad de camas es requerida.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    [Display(Name = "Cantidad de Camas")]
    public int CantidadDeCamas { get; set; }

    [Required(ErrorMessage = "La cantidad de baños es requerida.")]
    [Range(0, int.MaxValue, ErrorMessage = "No puede ser negativo.")]
    [Display(Name = "Cantidad de Baños")]
    public int CantidadDeBanos { get; set; }

    [Required(ErrorMessage = "La ubicación es requerida.")]
    [MaxLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    [Display(Name = "Ubicación")]
    public string Ubicacion { get; set; } = null!;

    [Required(ErrorMessage = "El encargado de limpieza es requerido.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Encargado de Limpieza")]
    public string EncargadoDeLimpieza { get; set; } = null!;

    [Required(ErrorMessage = "El tipo de habitación es requerido.")]
    [Range(1, 3, ErrorMessage = "Seleccione un tipo válido.")]
    [Display(Name = "Tipo de Habitación")]
    public int TipoDeHabitacion { get; set; }

    [Required(ErrorMessage = "El costo de limpieza es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    [Display(Name = "Costo de Limpieza")]
    public decimal CostoDeLimpieza { get; set; }

    [Required(ErrorMessage = "El costo de reserva es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    [Display(Name = "Costo de Reserva")]
    public decimal CostoDeReserva { get; set; }

    [Display(Name = "Estado")]
    public bool Estado { get; set; } = true;

    public List<SelectListItem> TiposDeHabitacion { get; set; } = [];
}
