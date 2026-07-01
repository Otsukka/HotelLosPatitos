using HotelLosPatitos.Data;
using HotelLosPatitos.Helpers;
using HotelLosPatitos.Models;
using HotelLosPatitos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelLosPatitos.Controllers;

public class ReservasController : Controller
{
    private readonly HotelContext _context;

    public ReservasController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var habitaciones = await _context.Habitaciones
            .Where(h => h.Estado)
            .OrderBy(h => h.NombreDeHabitacion)
            .ToListAsync();
        return View(habitaciones);
    }

    public async Task<IActionResult> Buscar(int? id)
    {
        if (id is null)
        {
            TempData["ErrorMessage"] = "Estimado usuario, no se ha encontrado la reservación, favor realice una.";
            return RedirectToAction(nameof(Index));
        }

        var reservacion = await _context.Reservaciones.FirstOrDefaultAsync(r => r.Id == id);
        if (reservacion is null)
        {
            TempData["ErrorMessage"] = "Estimado usuario, no se ha encontrado la reservación, favor realice una.";
            return RedirectToAction(nameof(Index));
        }

        return RedirectToAction(nameof(Details), new { id = reservacion.Id });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var reservacion = await _context.Reservaciones.FirstOrDefaultAsync(r => r.Id == id);
        if (reservacion is null)
        {
            return NotFound();
        }

        var habitacion = await _context.Habitaciones.FindAsync(reservacion.IdHabitacion);

        var viewModel = new ReservacionDetailsViewModel
        {
            Reservacion = reservacion,
            CodigoHabitacion = habitacion?.CodigoDeHabitacion ?? "N/A",
            TipoHabitacionNombre = TipoHabitacionHelper.ObtenerNombre(habitacion?.TipoDeHabitacion ?? 0),
            CantidadHuespedesPermitidos = habitacion?.CantidadDeHuespedesPermitidos ?? 0
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Reservar(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var habitacion = await _context.Habitaciones.FindAsync(id);
        if (habitacion is null || !habitacion.Estado)
        {
            TempData["ErrorMessage"] = "La habitación seleccionada no está disponible.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new ReservacionFormViewModel
        {
            Habitacion = habitacion,
            FechaNacimiento = DateTime.Today.AddYears(-18),
            FechaInicioReserva = DateTime.Today.AddDays(1),
            FechaFinReserva = DateTime.Today.AddDays(2)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var reservacion = await _context.Reservaciones.FindAsync(id);
        if (reservacion is null)
        {
            TempData["ErrorMessage"] = "No se encontró la reservación.";
            return RedirectToAction("VerReservas", "Habitaciones");
        }

        _context.Reservaciones.Remove(reservacion);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reservación cancelada exitosamente.";
        return RedirectToAction("VerReservas", "Habitaciones");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reservar(int id, ReservacionFormViewModel viewModel)
    {
        var habitacion = await _context.Habitaciones.FindAsync(id);
        if (habitacion is null || !habitacion.Estado)
        {
            TempData["ErrorMessage"] = "La habitación seleccionada no está disponible.";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Habitacion = habitacion;

        if (viewModel.FechaNacimiento > DateTime.Today.AddYears(-18))
        {
            ModelState.AddModelError("FechaNacimiento", "El huésped debe ser mayor de edad (mínimo 18 años).");
        }

        if (viewModel.FechaInicioReserva < DateTime.Today)
        {
            ModelState.AddModelError("FechaInicioReserva", "La fecha de inicio no puede ser en el pasado.");
        }

        if (viewModel.FechaFinReserva <= DateTime.Today)
        {
            ModelState.AddModelError("FechaFinReserva", "La fecha de fin no puede ser en el pasado.");
        }

        if (viewModel.FechaFinReserva <= viewModel.FechaInicioReserva)
        {
            ModelState.AddModelError("FechaFinReserva", "La fecha de fin debe ser posterior a la fecha de inicio.");
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        int diasReserva = (viewModel.FechaFinReserva - viewModel.FechaInicioReserva).Days;
        decimal montoTotal = (diasReserva * habitacion.CostoDeReserva) + habitacion.CostoDeLimpieza;

        var reservacion = new Reservacion
        {
            NombreDeLaPersona = viewModel.NombreDeLaPersona,
            Identificacion = viewModel.Identificacion,
            Telefono = viewModel.Telefono,
            Correo = viewModel.Correo,
            FechaNacimiento = viewModel.FechaNacimiento,
            Direccion = viewModel.Direccion,
            MontoTotal = montoTotal,
            FechaInicioReserva = viewModel.FechaInicioReserva,
            FechaFinReserva = viewModel.FechaFinReserva,
            FechaDeRegistro = DateTime.Now,
            IdHabitacion = id
        };

        _context.Add(reservacion);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reservación realizada exitosamente.";
        return RedirectToAction(nameof(Details), new { id = reservacion.Id });
    }
}
