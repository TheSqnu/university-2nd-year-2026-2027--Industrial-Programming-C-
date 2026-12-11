using Lab07Html.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Controllers;

public class ProductController(ShopStore shop) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Каталог";
        return View(shop.GetCatalog());
    }
}
