using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using SupermarketManagement.Models.ViewModels;
using SupermarketManagement.Helpers;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class PosController : Controller
    {
        private readonly SupermarketContext _context;

        public PosController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "Pos";
            
            var model = new PosViewModel
            {
                Categories = await _context.Categories.ToListAsync(),
                Customers = await _context.Customers.ToListAsync()
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(string? search, int? categoryId)
        {
            var query = _context.Products.Where(p => p.StockQuantity > 0);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.ProductName.Contains(search) || p.Barcode == search);
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await query.Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Price,
                p.StockQuantity,
                p.ImageUrl,
                StockDisplay = UnitConversionHelper.GetStockDisplay(p.StockQuantity, p.ConversionRatio, p.SmallUnit, p.LargeUnit),
                SmallUnit = p.SmallUnit,
                LargeUnit = p.LargeUnit,
                ConversionRatio = p.ConversionRatio
            }).ToListAsync();

            return Json(products);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Checkout([FromBody] PosOrderRequest request)
        {
            try
            {
                if (request == null || request.Items == null || !request.Items.Any())
                {
                    return Json(new { success = false, message = "Giỏ hàng trống" });
                }

                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? userId = null;
                if (int.TryParse(userIdStr, out int uid))
                {
                    userId = uid;
                }

                decimal subtotal = 0;
                var orderDetails = new List<OrderDetail>();

                using var transaction = await _context.Database.BeginTransactionAsync();

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return Json(new { success = false, message = $"Sản phẩm ID {item.ProductId} không tồn tại" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return Json(new { success = false, message = $"Sản phẩm {product.ProductName} không đủ tồn kho" });
                    }

                    product.StockQuantity -= item.Quantity;
                    
                    var detailTotal = item.Quantity * product.Price;
                    subtotal += detailTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = product.Price,
                        Total = detailTotal
                    });

                    _context.InventoryLogs.Add(new InventoryLog
                    {
                        ProductId = product.ProductId,
                        ChangeQuantity = item.Quantity,
                        LogType = "Export",
                        Note = "Xuất bán hàng POS",
                        CreatedAt = DateTime.Now
                    });
                }

                // Xử lý giá
                decimal discountAmount = 0;
                if (!string.IsNullOrEmpty(request.DiscountType) && request.DiscountType != "none" && request.DiscountValue > 0)
                {
                    if (request.DiscountType == "percent")
                    {
                        discountAmount = subtotal * (request.DiscountValue / 100);
                    }
                    else if (request.DiscountType == "fixed")
                    {
                        discountAmount = Math.Min(request.DiscountValue, subtotal);
                    }
                }

                decimal totalAmount = subtotal - discountAmount;

                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    CustomerId = request.CustomerId > 0 ? request.CustomerId : null,
                    UserId = userId,
                    TotalAmount = totalAmount,
                    Subtotal = subtotal,
                    DiscountAmount = discountAmount,
                    DiscountType = request.DiscountType,
                    DiscountValue = request.DiscountValue,
                    DiscountNote = request.DiscountNote,
                    PaymentMethod = request.PaymentMethod,
                    Status = "Completed",
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                
                // X lý thanh toán - có th là thanh toán ket hp
                if (request.PaymentMethod == "Split" && request.PrimaryPaid > 0)
                {
                    // Thanh toán phng thc chính
                    var primaryPayment = new Payment
                    {
                        OrderId = order.OrderId,
                        Amount = request.PrimaryPaid,
                        PaymentMethod = request.PrimaryPaymentMethod ?? "Cash",
                        PaymentDate = DateTime.Now
                    };
                    _context.Payments.Add(primaryPayment);
                    
                    // Thanh toán phng thc ph (n c)
                    if (request.SecondaryPaid > 0 && !string.IsNullOrEmpty(request.SecondaryPaymentMethod))
                    {
                        var secondaryPayment = new Payment
                        {
                            OrderId = order.OrderId,
                            Amount = request.SecondaryPaid,
                            PaymentMethod = request.SecondaryPaymentMethod,
                            PaymentDate = DateTime.Now
                        };
                        _context.Payments.Add(secondaryPayment);
                    }
                }
                else
                {
                    // Thanh toán n phng thc
                    var payment = new Payment
                    {
                        OrderId = order.OrderId,
                        Amount = request.Paid > 0 ? request.Paid : totalAmount,
                        PaymentMethod = request.PaymentMethod,
                        PaymentDate = DateTime.Now
                    };
                    _context.Payments.Add(payment);
                }
                
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Json(new 
                { 
                    success = true, 
                    orderId = order.OrderId, 
                    total = totalAmount, 
                    change = request.Paid - totalAmount 
                });

            }
            catch (Exception ex)
            {
                // In production, log this error
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}
