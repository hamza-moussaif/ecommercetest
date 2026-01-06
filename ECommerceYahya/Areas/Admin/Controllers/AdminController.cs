using ECommerceYahya.Data;
using ECommerceYahya.Models;
using ECommerceYahya.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceYahya.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        public AdminController(AppDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var totalOrders = await _db.Orders.CountAsync();
            var totalRevenue = await _db.Orders.SumAsync(o => o.Total);
            var totalProducts = await _db.Products.CountAsync();
            var totalUsers = await _userManager.Users.CountAsync();
            var pendingOrders = await _db.Orders.Where(o => o.Status == OrderStatus.Pending).CountAsync();
            var recentOrders = await _db.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .ToListAsync();

            var dashboard = new AdminDashboardViewModel
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                TotalProducts = totalProducts,
                TotalUsers = totalUsers,
                PendingOrders = pendingOrders,
                RecentOrders = recentOrders
            };

            return View(dashboard);
        }
    }
}
