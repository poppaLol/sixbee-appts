using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using SixBee.Appointments.Data;
using SixBee.Appointments.Models;

namespace SixBee.Appointments.Controllers;

public class AdminController : Controller
{
    private readonly SixBeeDb _db;

    public AdminController(SixBeeDb db)
    {
        _db = db;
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

        AdminUser? user = null;

        await using var conn = _db.OpenConnection();
        await using var cmd = new NpgsqlCommand(
            "SELECT id, email, password_hash FROM admin_users WHERE email = @email LIMIT 1",
            conn
        );
        cmd.Parameters.AddWithValue("email", model.Email);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            user = new AdminUser
            {
                Id = reader.GetInt64(0),
                Email = reader.GetString(1),
                PasswordHash = reader.GetString(2)
            };
        }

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
        var appointments = new List<Appointment>();

        await using var conn = _db.OpenConnection();

        await using var cmd = new NpgsqlCommand(@"
        SELECT 
            id,
            name,
            appointment_datetime,
            description,
            contact_number,
            email,
            approved,
            approved_at,
            approved_by,
            created_at,
            updated_at
        FROM appointments
        ORDER BY appointment_datetime ASC
    ", conn);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            appointments.Add(new Appointment
            {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1),
                AppointmentDateTime = reader.GetDateTime(2),
                Description = reader.GetString(3),
                ContactNumber = reader.GetString(4),
                Email = reader.GetString(5),
                Approved = reader.GetBoolean(6),
                ApprovedAt = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                ApprovedBy = reader.IsDBNull(8) ? null : reader.GetInt64(8),
                CreatedAt = reader.GetDateTime(9),
                UpdatedAt = reader.GetDateTime(10)
            });
        }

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
}