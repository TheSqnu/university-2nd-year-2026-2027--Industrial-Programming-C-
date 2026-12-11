using Lab07Html.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Components;

public class MenuViewComponent : ViewComponent
{
    private readonly List<MenuItem> _menuItems = new()
    {
        new() { Controller = "Home", Action = "Index", Text = "Lab 7.4" },
        new() { Controller = "Product", Action = "Index", Text = "Каталог" },
        new() { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
    };

    public IViewComponentResult Invoke()
    {
        var route = ViewContext.RouteData.Values;
        var controller = route["controller"]?.ToString();
        var action = route["action"]?.ToString();
        var page = route["page"]?.ToString();
        var area = route["area"]?.ToString() ?? "";

        foreach (var item in _menuItems)
        {
            var matchesArea = string.Equals(area, item.Area, StringComparison.OrdinalIgnoreCase);
            var matchesTarget = item.IsPage
                ? string.Equals(page, item.Page, StringComparison.OrdinalIgnoreCase)
                : string.Equals(controller, item.Controller, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(action, item.Action, StringComparison.OrdinalIgnoreCase);

            item.Active = matchesArea && matchesTarget ? "active" : "";
        }

        return View(_menuItems);
    }
}
