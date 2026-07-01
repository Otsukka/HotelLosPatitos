using System.ComponentModel.DataAnnotations;
using HotelLosPatitos.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HotelLosPatitos.ViewModels;

public class ReservacionFormViewModel
{
    [ValidateNever]
    public Habitacion Habitacion { get; set; } = new();

    [Required(ErrorMessage = "El nombre es requerido.")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$", ErrorMessage = "El nombre no puede contener números.")]
    [Display(Name = "Nombre Completo")]
    public string NombreDeLaPersona { get; set; } = null!;

    [Required(ErrorMessage = "La identificación es requerida.")]
    [RegularExpression(@"^\d-\d{4}-\d{4}$", ErrorMessage = "El formato de identificación debe ser #-####-####.")]
    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = null!;

    [Required(ErrorMessage = "El teléfono es requerido.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono solo puede contener números.")]
    [MaxLength(20, ErrorMessage = "Máximo 20 dígitos.")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = null!;

    [Required(ErrorMessage = "El correo es requerido.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
    [Display(Name = "Correo Electrónico")]
    public string Correo { get; set; } = null!;

    [Required(ErrorMessage = "La fecha de nacimiento es requerida.")]
    [Display(Name = "Fecha de Nacimiento")]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "La dirección es requerida.")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = null!;

    [Required(ErrorMessage = "La fecha de inicio es requerida.")]
    [Display(Name = "Fecha Inicio de Reserva")]
    public DateTime FechaInicioReserva { get; set; }

    [Required(ErrorMessage = "La fecha de fin es requerida.")]
    [Display(Name = "Fecha Fin de Reserva")]
    public DateTime FechaFinReserva { get; set; }
}
