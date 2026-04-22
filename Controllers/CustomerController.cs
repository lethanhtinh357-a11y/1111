using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace SupermarketManagement.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly SupermarketContext _context;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(SupermarketContext context, ILogger<CustomerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? search)
        {
            ViewData["ActiveMenu"] = "Customer";

            var query = _context.Customers
                .Include(c => c.Orders)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    (c.CustomerName ?? "").Contains(search) ||
                    (c.Phone ?? "").Contains(search));
            }

            var list = await query
                .OrderBy(c => c.CustomerName)
                .ToListAsync();

            var result = list.Select(c => new CustomerListItem
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                Phone = c.Phone,
                Email = c.Email,
                Address = c.Address,
                OrderCount = c.Orders.Count,
                TotalSpent = c.Orders.Sum(o => o.TotalAmount)
            }).ToList();

            ViewBag.Search = search;
            return View(result);
        }

        public IActionResult Create()
        {
            ViewData["ActiveMenu"] = "Customer";
            return View(new Customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer model)
        {
            ViewData["ActiveMenu"] = "Customer";
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                model.CreatedAt = DateTime.Now;
                _context.Customers.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm khách hàng thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo khách hàng");
                TempData["Error"] = "Đã xảy ra lỗi khi lưu khách hàng.";
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewData["ActiveMenu"] = "Customer";
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer model)
        {
            ViewData["ActiveMenu"] = "Customer";
            if (id != model.CustomerId) return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var customer = await _context.Customers.FindAsync(id);
                if (customer == null) return NotFound();

                customer.CustomerName = model.CustomerName;
                customer.Phone = model.Phone;
                customer.Email = model.Email;
                customer.Address = model.Address;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật khách hàng thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật khách hàng");
                TempData["Error"] = "Đã xảy ra lỗi khi lưu khách hàng.";
                return View(model);
            }
        }

        public async Task<IActionResult> Detail(int id)
        {
            ViewData["ActiveMenu"] = "Customer";

            var customer = await _context.Customers
                .Include(c => c.Orders)
                    .ThenInclude(o => o.OrderDetails)
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null) return NotFound();

            var totalSpent = customer.Orders.Sum(o => o.TotalAmount);

            ViewBag.TotalSpent = totalSpent;
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var customer = await _context.Customers
                    .Include(c => c.Orders)
                    .FirstOrDefaultAsync(c => c.CustomerId == id);

                if (customer == null) return NotFound();

                if (customer.Orders.Any())
                {
                    TempData["Error"] = "Không thể xóa khách hàng đã có đơn hàng.";
                }
                else
                {
                    _context.Customers.Remove(customer);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Xóa khách hàng thành công.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa khách hàng");
                TempData["Error"] = "Đã xảy ra lỗi khi xóa khách hàng.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    public class CustomerListItem
    {
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}