using HotelLosPatitos.Data;
using HotelLosPatitos.Helpers;
using HotelLosPatitos.Models;
using HotelLosPatitos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelLosPatitos.Controllers;

public class HabitacionesController : Controller
{
    private readonly HotelContext _context;

    public HabitacionesController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var habitaciones = await _context.Habitaciones
            .OrderBy(h => h.NombreDeHabitacion)
            .ToListAsync();
        return View(habitaciones);
    }

    public IActionResult Create()
    {
        return View(BuildCreateViewModel(new HabitacionFormViewModel { Estado = true }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HabitacionFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(BuildCreateViewModel(viewModel));
        }

        var habitacion = new Habitacion
        {
            CodigoDeHabitacion = viewModel.CodigoDeHabitacion,
            NombreDeHabitacion = viewModel.NombreDeHabitacion,
            CantidadDeHuespedesPermitidos = viewModel.CantidadDeHuespedesPermitidos,
            CantidadDeCamas = viewModel.CantidadDeCamas,
            CantidadDeBanos = viewModel.CantidadDeBanos,
            Ubicacion = viewModel.Ubicacion,
            EncargadoDeLimpieza = viewModel.EncargadoDeLimpieza,
            TipoDeHabitacion = viewModel.TipoDeHabitacion,
            CostoDeLimpieza = viewModel.CostoDeLimpieza,
            CostoDeReserva = viewModel.CostoDeReserva,
            Estado = viewModel.Estado,
            FechaDeRegistro = DateTime.Now
        };

        _context.Add(habitacion);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Habitación registrada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var habitacion = await _context.Habitaciones.FindAsync(id);
        if (habitacion is null)
        {
            return NotFound();
        }

        return View(BuildEditViewModel(habitacion));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HabitacionEditViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(BuildEditViewModel(viewModel));
        }

        var habitacionDb = await _context.Habitaciones.FindAsync(id);
        if (habitacionDb is null)
        {
            return NotFound();
        }

        habitacionDb.CantidadDeHuespedesPermitidos = viewModel.CantidadDeHuespedesPermitidos;
        habitacionDb.CantidadDeCamas = viewModel.CantidadDeCamas;
        habitacionDb.EncargadoDeLimpieza = viewModel.EncargadoDeLimpieza;
        habitacionDb.TipoDeHabitacion = viewModel.TipoDeHabitacion;
        habitacionDb.CostoDeLimpieza = viewModel.CostoDeLimpieza;
        habitacionDb.CostoDeReserva = viewModel.CostoDeReserva;
        habitacionDb.Estado = viewModel.Estado;
        habitacionDb.FechaDeModificacion = DateTime.Now;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Habitación actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> VerReservas(int? id)
    {
        string? nombreHabitacion = null;
        List<Reservacion> reservaciones;

        if (id.HasValue)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id.Value);
            nombreHabitacion = habitacion?.NombreDeHabitacion;
            reservaciones = await _context.Reservaciones
                .Where(r => r.IdHabitacion == id.Value)
                .OrderByDescending(r => r.FechaDeRegistro)
                .ToListAsync();
        }
        else
        {
            reservaciones = await _context.Reservaciones
                .OrderByDescending(r => r.FechaDeRegistro)
                .ToListAsync();
        }

        var viewModel = new VerReservasViewModel
        {
            Reservaciones = reservaciones,
            IdHabitacion = id,
            NombreHabitacion = nombreHabitacion
        };

        return View(viewModel);
    }

    private HabitacionFormViewModel BuildCreateViewModel(HabitacionFormViewModel viewModel)
    {
        viewModel.TiposDeHabitacion = TipoHabitacionHelper.ObtenerLista();
        return viewModel;
    }

    private HabitacionEditViewModel BuildEditViewModel(Habitacion habitacion)
    {
        return new HabitacionEditViewModel
        {
            Id = habitacion.Id,
            CodigoDeHabitacion = habitacion.CodigoDeHabitacion,
            NombreDeHabitacion = habitacion.NombreDeHabitacion,
            CantidadDeBanos = habitacion.CantidadDeBanos,
            Ubicacion = habitacion.Ubicacion,
            CantidadDeHuespedesPermitidos = habitacion.CantidadDeHuespedesPermitidos,
            CantidadDeCamas = habitacion.CantidadDeCamas,
            EncargadoDeLimpieza = habitacion.EncargadoDeLimpieza,
            TipoDeHabitacion = habitacion.TipoDeHabitacion,
            CostoDeLimpieza = habitacion.CostoDeLimpieza,
            CostoDeReserva = habitacion.CostoDeReserva,
            Estado = habitacion.Estado,
            TiposDeHabitacion = TipoHabitacionHelper.ObtenerLista()
        };
    }

    private HabitacionEditViewModel BuildEditViewModel(HabitacionEditViewModel viewModel)
    {
        viewModel.TiposDeHabitacion = TipoHabitacionHelper.ObtenerLista();
        return viewModel;
    }
}
