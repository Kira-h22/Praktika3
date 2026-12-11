using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NotifyWebApp.Models;
using NotifyWebApp.Services;

namespace NotifyWebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly EmailService _emailService;
    private readonly NotificationLogService _logService;

    public HomeController(
        ILogger<HomeController> logger,
        EmailService emailService,
        NotificationLogService logService)
    {
        _logger = logger;
        _emailService = emailService;
        _logService = logService;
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

        bool success;

        try
        {
            await _emailService.SendEmailAsync(notification);
            success = true;
            TempData["SuccessMessage"] = "Письмо успешно отправлено!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при отправке электронной почты");
            success = false;
            TempData["ErrorMessage"] =
                "Не удалось отправить письмо. Проверьте настройки почты.";
        }

        await _logService.AddAsync(new NotificationLog
        {
            DateTime = DateTime.Now,
            Channel = "Email",
            Recipient = notification.RecipientEmail,
            Result = success ? "Успешно" : "Ошибка"
        });

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> History()
    {
        var logs = await _logService.GetAllAsync();
        return View(logs.OrderByDescending(x => x.DateTime).ToList());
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