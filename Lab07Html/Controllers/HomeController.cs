using Lab07Html.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab07Html.Controllers;

public class HomeController : Controller
{
    private readonly List<ListDemo> _listDemo = new()
    {
        new() { ListItemValue = 1, ListItemText = "Батон" },
        new() { ListItemValue = 2, ListItemText = "Два батона" },
        new() { ListItemValue = 3, ListItemText = "Батон по ГОСТу" }
    };

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Лабораторная работа №2";
        ViewData["Lst"] = new SelectList(_listDemo, nameof(ListDemo.ListItemValue), nameof(ListDemo.ListItemText));
        return View();
    }

    [HttpPost]
    [ActionName(nameof(Index))]
    [ValidateAntiForgeryToken]
    public IActionResult Submit()
    {
        ViewData["Submitted"] = true;
        return Index();
    }
}
