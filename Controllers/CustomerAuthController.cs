using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Helpers;
using SupermarketManagement.Models;
using SupermarketManagement.Models.ViewModels;

namespace SupermarketManagement.Controllers
{
    public class CustomerAuthController : Controller
    {
        private readonly SupermarketContext _context;

        public CustomerAuthController(SupermarketContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Username == username);

            if (customer == null || string.IsNullOrEmpty(customer.PasswordHash)
                || !PasswordHelper.Verify(password, customer.PasswordHash))
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            await SignInCustomer(customer);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Shop");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CustomerRegisterViewModel model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View(model);
            }

            var exists = await _context.Customers.AnyAsync(c => c.Username == model.Username);
            if (exists)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại.";
                return View(model);
            }

            var customer = new Customer
            {
                Username = model.Username,
                PasswordHash = PasswordHelper.Hash(model.Password),
                CustomerName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                CreatedAt = DateTime.Now
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            await SignInCustomer(customer);
            return RedirectToAction("Index", "Shop");
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string usernameOrEmail)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Username == usernameOrEmail || c.Email == usernameOrEmail);

            // Always show success to prevent user enumeration
            ViewBag.Success = customer != null
                ? "Yêu cầu đã được ghi nhận. Vui lòng liên hệ nhân viên cửa hàng để được hỗ trợ đặt lại mật khẩu."
                : "Nếu tài khoản tồn tại, chúng tôi đã ghi nhận yêu cầu. Vui lòng liên hệ cửa hàng để được hỗ trợ.";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CustomerScheme");
            return RedirectToAction("Login");
        }

        private async Task SignInCustomer(Customer customer)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, customer.CustomerId.ToString()),
                new Claim(ClaimTypes.Name, customer.Username ?? customer.CustomerName ?? ""),
                new Claim("FullName", customer.CustomerName ?? customer.Username ?? ""),
                new Claim(ClaimTypes.Role, "Customer")
            };

            var identity = new ClaimsIdentity(claims, "CustomerScheme");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CustomerScheme", principal,
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });
        }
    }
}
