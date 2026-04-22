using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using SupermarketManagement.Helpers;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller

    {
        private readonly SupermarketContext _context;

        public UserController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "User";
            var users = await _context.Users.OrderBy(u => u.Role).ThenBy(u => u.Username).ToListAsync();
            return View(users);
        }

        public IActionResult Create()
        {
            ViewData["ActiveMenu"] = "User";
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            ViewData["ActiveMenu"] = "User";
            
            if (_context.Users.Any(u => u.Username == user.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
            }

            // Remove PasswordHash from ModelState since user only provides it in raw form initially, then we hash it
            ModelState.Remove("PasswordHash");

            if (ModelState.IsValid)
            {
                user.PasswordHash = PasswordHelper.Hash(Request.Form["Password"].ToString());
                
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Thêm người dùng thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            ViewData["ActiveMenu"] = "User";
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            ViewData["ActiveMenu"] = "User";
            if (id != user.UserId) return NotFound();

            ModelState.Remove("PasswordHash");
            
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users.FindAsync(id);
                if (existingUser == null) return NotFound();

                // Check username uniqueness
                if (_context.Users.Any(u => u.Username == user.Username && u.UserId != id))
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
                    return View(user);
                }

                existingUser.Username = user.Username;
                existingUser.FullName = user.FullName;
                existingUser.Email = user.Email;
                existingUser.Phone = user.Phone;
                existingUser.Role = user.Role;

                var changePassword = Request.Form["ChangePassword"] == "on";
                var newPassword = Request.Form["NewPassword"].ToString();

                if (changePassword && !string.IsNullOrEmpty(newPassword))
                {
                    existingUser.PasswordHash = PasswordHelper.Hash(newPassword);
                }

                _context.Update(existingUser);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Cập nhật người dùng thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return Json(new { success = false, message = "Không tìm thấy người dùng" });

            var currentUserIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserIdStr == id.ToString())
            {
                return Json(new { success = false, message = "Không thể xóa chính tải khoản đang đăng nhập!" });
            }

            if (user.Role == "Admin")
            {
                var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin");
                if (adminCount <= 1)
                {
                    return Json(new { success = false, message = "Không thể xóa Admin duy nhất của hệ thống!" });
                }
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return Json(new { success = false, message = "Không tìm thấy người dùng" });

            user.PasswordHash = PasswordHelper.Hash("Pass@1234");
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
