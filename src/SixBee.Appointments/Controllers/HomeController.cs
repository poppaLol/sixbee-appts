using Microsoft.AspNetCore.Mvc;
using SixBee.Appointments.Data;
using SixBee.Appointments.Models;
using SixBee.Appointments.Utils;

namespace SixBee.Appointments.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        var nowUk = DateTimeHelper.UtcToUkLocal(DateTime.UtcNow);

        // Round to next 60 minutes
        var rounded = new DateTime(
            nowUk.Year,
            nowUk.Month,
            nowUk.Day,
            nowUk.Hour,
            nowUk.Minute / 15 * 15,
            0
        ).AddMinutes(60);
        
        return View(new Appointment {
            AppointmentDateTime = rounded
        });
    }

    [HttpPost("/appointments")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAppointment(Appointment model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var utcAppointmentTime = DateTimeHelper.UkLocalToUtc(model.AppointmentDateTime);
        var nowUtc = DateTime.UtcNow;

        var appointment = new Appointment
        {
            Name = model.Name,
            AppointmentDateTime = utcAppointmentTime,
            Description = model.Description,
            ContactNumber = model.ContactNumber,
            Email = model.Email,
            Approved = false,
            CreatedAt = nowUtc,
            UpdatedAt = nowUtc
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        appointment.AppointmentReference = AppointmentReferenceGenerator.Generate(DateTime.UtcNow, appointment.Id);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Confirmation), new { id = appointment.Id });
    }

    [HttpGet("/appointments/confirmation/{id:long}")]
    public async Task<IActionResult> Confirmation(long id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}