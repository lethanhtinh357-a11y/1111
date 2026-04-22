using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Helpers;
using SupermarketManagement.Models;
using SupermarketManagement.Models.ViewModels;

namespace SupermarketManagement.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerScheme")]
    public class CheckoutController : Controller
    {
        private readonly SupermarketContext _context;
        private readonly VnPayHelper _vnPay;
        private const string CartKey = "ShoppingCart";

        public CheckoutController(SupermarketContext context, VnPayHelper vnPay)
        {
            _context = context;
            _vnPay = vnPay;
        }

        private List<CartItemViewModel> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            return string.IsNullOrEmpty(json)
                ? new List<CartItemViewModel>()
                : JsonSerializer.Deserialize<List<CartItemViewModel>>(json) ?? new();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Cart");

            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var customer = await _context.Customers.FindAsync(customerId);

            var vm = new CheckoutViewModel
            {
                Items = cart,
                FullName = customer?.CustomerName,
                Phone = customer?.Phone,
                Address = customer?.Address
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index", "Cart");

            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer != null)
            {
                customer.CustomerName = model.FullName;
                customer.Phone = model.Phone;
                customer.Address = model.Address;
            }

            // Validate stock
            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = $"Sản phẩm \"{item.ProductName}\" không đủ hàng.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(i => i.Subtotal),
                PaymentMethod = model.PaymentMethod,
                Status = model.PaymentMethod == "VNPay" ? "PendingPayment" : "Pending"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                _context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    Total = item.Subtotal
                });
                product!.StockQuantity -= item.Quantity;
                _context.InventoryLogs.Add(new InventoryLog
                {
                    ProductId = item.ProductId,
                    LogType = "Sale",
                    ChangeQuantity = -item.Quantity,
                    Note = $"Đơn hàng online #{order.OrderId}",
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            HttpContext.Session.Remove(CartKey);

            if (model.PaymentMethod == "VNPay")
            {
                var ipAddr = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
                var returnUrl = Url.Action("VnPayReturn", "Checkout", null, Request.Scheme)!;
                var payUrl = _vnPay.CreatePaymentUrl(order.OrderId, order.TotalAmount,
                    $"Thanh toan don hang #{order.OrderId}", returnUrl, ipAddr);
                return Redirect(payUrl);
            }

            return RedirectToAction("Success", new { id = order.OrderId });
        }

        [AllowAnonymous]
        public async Task<IActionResult> VnPayReturn()
        {
            var isValid = _vnPay.ValidateCallback(Request.Query);
            var orderId = int.TryParse(Request.Query["vnp_TxnRef"], out var oid) ? oid : 0;
            var responseCode = Request.Query["vnp_ResponseCode"].ToString();

            if (isValid && responseCode == "00" && orderId > 0)
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order != null && order.Status == "PendingPayment")
                {
                    order.Status = "Completed";
                    _context.Payments.Add(new Payment
                    {
                        OrderId = orderId,
                        Amount = order.TotalAmount,
                        PaymentMethod = "VNPay",
                        PaymentDate = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("Success", new { id = orderId });
            }

            TempData["Error"] = "Thanh toán VNPay thất bại hoặc bị hủy.";
            return RedirectToAction("Index", "Shop");
        }

        [AllowAnonymous]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();
            return View(order);
        }
    }
}
