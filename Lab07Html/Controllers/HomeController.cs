using System.Security.Claims;
using Lab07Html.Models;
using Lab07Html.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab07Html.Controllers;

public class HomeController(ShopStore shop) : Controller
{
    [HttpGet]
    public IActionResult Index(int? item = null)
    {
        ViewData["Title"] = "Лабораторная работа №7.4";
        var options = shop.GetCatalog().Select(offer => new ListDemo
        {
            ListItemValue = offer.Id,
            ListItemText = offer.Name
        });
        ViewData["Lst"] = new SelectList(options, nameof(ListDemo.ListItemValue), nameof(ListDemo.ListItemText), item);
        return View();
    }

    [HttpPost]
    [ActionName(nameof(Index))]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(
        int? item, string? chk1, string? chk2, PickupTime? radio, string? customerName, string? orderNote)
    {
        if (item is not { } offerId || !CatalogOffer.All.Any(offer => offer.Id == offerId))
        {
            ModelState.AddModelError(string.Empty, "Выберите предложение из списка.");
            return Index(item);
        }

        if (User.Identity?.IsAuthenticated != true ||
            User.FindFirstValue(ClaimTypes.NameIdentifier) is not { } userId)
        {
            ViewData["SignInRequired"] = true;
            return Index(item);
        }

        if (!ModelState.IsValid)
        {
            return Index(item);
        }

        var options = new CartOptions(chk1 == "on", chk2 == "on", radio, customerName?.Trim(), orderNote?.Trim());
        if (!shop.TryAdd(userId, offerId, options))
        {
            ModelState.AddModelError(string.Empty, "Это предложение сейчас скрыто с витрины.");
            return Index();
        }
        ViewData["Submitted"] = true;
        return Index(item);
    }
}
