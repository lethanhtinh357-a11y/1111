using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Helpers;
using SupermarketManagement.Models.ViewModels;

namespace SupermarketManagement.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerScheme")]
    public class ProfileController : Controller
    {
        private readonly SupermarketContext _context;

        public ProfileController(SupermarketContext context)
        {
            _context = context;
        }

        private int GetCustomerId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private async Task LoadNavAsync()
        {
            ViewBag.NavCategories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await LoadNavAsync();
            var customer = await _context.Customers.FindAsync(GetCustomerId());
            if (customer == null) return NotFound();

            var vm = new ProfileViewModel
            {
                FullName = customer.CustomerName,
                Phone = customer.Phone,
                Email = customer.Email,
                Address = customer.Address
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            await LoadNavAsync();
            var customer = await _context.Customers.FindAsync(GetCustomerId());
            if (customer == null) return NotFound();

            customer.CustomerName = model.FullName;
            customer.Phone = model.Phone;
            customer.Email = model.Email;
            customer.Address = model.Address;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thông tin thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            await LoadNavAsync();
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            await LoadNavAsync();
            if (!ModelState.IsValid) return View(model);

            var customer = await _context.Customers.FindAsync(GetCustomerId());
            if (customer == null) return NotFound();

            if (!PasswordHelper.Verify(model.CurrentPassword, customer.PasswordHash ?? ""))
            {
                ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không đúng.");
                return View(model);
            }

            customer.PasswordHash = PasswordHelper.Hash(model.NewPassword);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
