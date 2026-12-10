using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Лабораторная работа №2";
        return View();
    }

    [HttpPost]
    [ActionName(nameof(Index))]
    [ValidateAntiForgeryToken]
    public IActionResult Submit()
    {
        return Index();
    }
}
