using Lab07Html.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab07Html.Areas.Admin.Pages;

[Authorize(Roles = DbInitializer.AdminRole)]
public class IndexModel : PageModel
{
}
