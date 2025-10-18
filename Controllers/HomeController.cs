using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        // Basit login kontrolü - gerçek uygulamada authentication kullanılmalı
        if (username == "admin" && password == "123456")
        {
            // AuthenticationService ile giriş yap
            AuthenticationService.SetLogin(HttpContext, username);
            
            return RedirectToAction("Index", "Order");
        }
        
        ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı!";
        return View();
    }

    public IActionResult Logout()
    {
        AuthenticationService.Logout(HttpContext);
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
