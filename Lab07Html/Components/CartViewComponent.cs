using System.Security.Claims;
using Lab07Html.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Components;

public class CartViewComponent(ShopStore shop) : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var userId = ViewContext.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var count = userId is null ? 0 : shop.GetCart(userId).Lines.Sum(line => (long)line.Quantity);
        return View("Default", count);
    }
}
