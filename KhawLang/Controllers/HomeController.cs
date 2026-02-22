using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KhawLang.Models;

namespace KhawLang.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        if (User.Identity.IsAuthenticated)
        {
            // ดึงอีเมลผู้ใช้ที่ล็อกอิน
            var userEmail = User.Identity.Name;

            // ตรวจสอบอีเมลผู้ใช้และตรวจสอบว่าเป็น "admin@gmail.com" หรือไม่
            if (userEmail.Equals("adminm@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                ViewData["IsAdmin"] = true;
            }
            else
            {
                ViewData["IsAdmin"] = false;
            }
        }
        else
        {
            // ถ้ายังไม่ได้ล็อกอิน
            ViewData["IsAdmin"] = false;
        }
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Plans()
    {
        return View();
    }
    public IActionResult HOWISWORKS()
    {
        return View();
    }
    public IActionResult Gift()
    {
        return View();
    }


}

