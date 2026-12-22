using BookWormWeb.Data;
using BookWormWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookWormWeb.Controllers;
public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            ViewData["Message"] = "Вы не авторизованы";
            return View();
        }

        var progress = await _context.ReadingProgress
            .Include(p => p.Book)
            .Where(p => p.UserId == user.Id)
            .ToListAsync();

        ViewBag.Progress = progress;
        return View();
    }
}
