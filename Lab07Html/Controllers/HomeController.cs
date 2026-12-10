using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
