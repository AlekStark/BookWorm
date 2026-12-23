using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookWormWeb.Controllers;

[AllowAnonymous]
public class UnderDevelopmentController : Controller
{
    public IActionResult Index()
    {
        Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        return View();
    }
    public IActionResult Error()
    {
        return View("Index");
    }
}
