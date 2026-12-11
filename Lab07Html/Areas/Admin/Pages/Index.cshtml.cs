using Lab07Html.Models;
using Lab07Html.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab07Html.Areas.Admin.Pages;

[Authorize(Roles = DbInitializer.AdminRole)]
public class IndexModel(ShopStore shop) : PageModel
{
    public IReadOnlyList<ShopOrder> Orders { get; private set; } = Array.Empty<ShopOrder>();
    public IReadOnlyList<CatalogEntry> Inventory { get; private set; } = Array.Empty<CatalogEntry>();

    public void OnGet()
    {
        Orders = shop.GetOrders();
        Inventory = shop.GetInventory();
    }

    public IActionResult OnPostAdvanceOrder(int id, OrderStatus? status)
    {
        if (!ModelState.IsValid || status is null)
        {
            return BadRequest();
        }

        shop.AdvanceOrder(id, status.Value);
        return RedirectToPage();
    }

    public IActionResult OnPostVisibility(int id, bool? visible)
    {
        if (!ModelState.IsValid || visible is null)
        {
            return BadRequest();
        }

        return shop.SetOfferVisibility(id, visible.Value) ? RedirectToPage() : NotFound();
    }
}
