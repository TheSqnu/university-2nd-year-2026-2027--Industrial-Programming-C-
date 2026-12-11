using System.Security.Claims;
using Lab07Html.Models;
using Lab07Html.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class CartController(ShopStore shop) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) is not { } userId)
        {
            return Forbid();
        }

        ViewData["Title"] = "Корзина";
        return View(shop.GetCart(userId));
    }

    [HttpPost]
    public IActionResult Checkout(Guid cartVersion)
    {
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) is not { } userId)
        {
            return Forbid();
        }

        if (!ModelState.IsValid || cartVersion == Guid.Empty)
        {
            return BadRequest();
        }

        var order = shop.Checkout(userId, User.Identity?.Name ?? userId, cartVersion);
        if (order is null)
        {
            TempData["CheckoutError"] = "Корзина изменилась. Проверьте её перед оформлением.";
        }
        else
        {
            TempData["OrderNumber"] = order.Id;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(
        int id, bool packInBag, bool giveNapkin, PickupTime? pickup, string? customerName, string? orderNote)
    {
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) is not { } userId)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        shop.Remove(userId, id, new CartOptions(packInBag, giveNapkin, pickup, customerName, orderNote));
        return RedirectToAction(nameof(Index));
    }
}
