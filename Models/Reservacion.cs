using System.ComponentModel.DataAnnotations;

namespace HotelLosPatitos.Models;

public partial class Reservacion
{
    public int Id { get; set; }

    [Display(Name = "Nombre de la Persona")]
    public string NombreDeLaPersona { get; set; } = null!;

    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = null!;

    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = null!;

    [Display(Name = "Correo")]
    public string Correo { get; set; } = null!;

    [Display(Name = "Fecha de Nacimiento")]
    public DateTime FechaNacimiento { get; set; }

    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = null!;

    [Display(Name = "Monto Total")]
    public decimal MontoTotal { get; set; }

    [Display(Name = "Fecha Inicio de Reserva")]
    public DateTime FechaInicioReserva { get; set; }

    [Display(Name = "Fecha Fin de Reserva")]
    public DateTime FechaFinReserva { get; set; }

    [Display(Name = "Fecha de Registro")]
    public DateTime FechaDeRegistro { get; set; }

    [Display(Name = "Habitación")]
    public int IdHabitacion { get; set; }
}
