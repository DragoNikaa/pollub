using System.Diagnostics;
using _7_database_first.Areas.Identity.Data;
using _7_database_first.Data;
using Microsoft.AspNetCore.Mvc;
using _7_database_first.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace _7_database_first.Controllers;

public class HomeController(
    ILogger<HomeController> logger,
    ChinookDbContext chinook,
    UserManager<ApplicationUser> userManager) : Controller
{
    public IActionResult Index()
    {
        return View(chinook.Customers.ToList());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Authorize]
    public async Task<IActionResult> MyOrders()
    {
        var customerId = await GetCurrentUserCustomerId();

        return View(await chinook.Invoices.Where(i => i.CustomerId == customerId).ToListAsync());
    }

    [Authorize]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var invoice = chinook.Invoices
            .Include(i => i.InvoiceLines)
            .ThenInclude(il => il.Track)
            .FirstOrDefault(i => i.InvoiceId == id);

        if (invoice == null) return NotFound();

        if (invoice.CustomerId != await GetCurrentUserCustomerId()) return Forbid();

        return View(invoice);
    }

    private async Task<long?> GetCurrentUserCustomerId()
    {
        var user = await userManager.GetUserAsync(User);
        return user?.CustomerId;
    }
}