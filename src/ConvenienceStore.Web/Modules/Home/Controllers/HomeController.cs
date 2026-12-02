using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConvenienceStore.Web.Shared.UI;

namespace ConvenienceStore.Web.Modules.Home.Controllers;

public class HomeController : Controller
{
    private const string ViewRoot = "~/Modules/Home/Views/Home/";

    public IActionResult Index() => View(ViewRoot + "Index.cshtml");

    [Authorize]
    public IActionResult Workspace() => View(ViewRoot + "Workspace.cshtml");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
