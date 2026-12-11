
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NotifyWebApp.Models;
using NotifyWebApp.Services;

namespace NotifyWebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly EmailService _emailService;

    public HomeController(
        ILogger<HomeController> logger,
        EmailService emailService)
    {
        _logger = logger;
        _emailService = emailService;
    }

    public IActionResult Index()
    {
        return View(new Notification());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(Notification notification)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", notification);
        }

        try
        {
            await _emailService.SendEmailAsync(notification);

            TempData["SuccessMessage"] = "Письмо успешно отправлено!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при отправке электронной почты");

            TempData["ErrorMessage"] =
                "Не удалось отправить письмо. Проверьте настройки почты.";
        }

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
