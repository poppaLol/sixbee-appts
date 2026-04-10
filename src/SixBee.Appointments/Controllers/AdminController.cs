using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixBee.Appointments.Data;
using SixBee.Appointments.Models;
using SixBee.Appointments.Utils;

namespace SixBee.Appointments.Controllers;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/admin/login")]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(Dashboard));
        }

        return View(new LoginViewModel());
    }

    [HttpPost("/admin/login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _context.AdminUsers
            .FirstOrDefaultAsync(x => x.Email == model.Email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            model.ErrorMessage = "Invalid email or password.";
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    [HttpGet("/admin")]
    public async Task<IActionResult> Dashboard()
    {
        var appointments = await _context.Appointments
            .OrderBy(x => x.AppointmentDateTime)
            .ToListAsync();

        return View(appointments);
    }

    [Authorize]
    [HttpPost("/admin/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
    [Authorize]
    [HttpPost("/admin/appointments/approve/{id:long}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(long id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        appointment.Approved = true;
        appointment.ApprovedAt = DateTime.UtcNow;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (long.TryParse(userIdClaim, out var userId))
        {
            appointment.ApprovedBy = userId;
        }

        appointment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    [HttpPost("/admin/appointments/delete/{id:long}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    [HttpGet("/admin/appointments/edit/{id:long}")]
    public async Task<IActionResult> Edit(long id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    [Authorize]
    [HttpPost("/admin/appointments/edit/{id:long}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Appointment model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        appointment.Name = model.Name;
        appointment.AppointmentDateTime = DateTimeHelper.UkLocalToUtc(model.AppointmentDateTime);
        appointment.Description = model.Description;
        appointment.ContactNumber = model.ContactNumber;
        appointment.Email = model.Email;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Dashboard));
    }
}