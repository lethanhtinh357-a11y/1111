using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models.ViewModels;

namespace SupermarketManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly SupermarketContext _context;

        public HomeController(SupermarketContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Shop");
        }
    }
}
