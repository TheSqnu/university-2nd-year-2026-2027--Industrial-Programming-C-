using Microsoft.AspNetCore.Mvc;

namespace Lab07Html.Components;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
