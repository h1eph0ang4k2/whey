using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serenity.Data;
using System.Security.Claims;
using whey.KhachHangDB; 

namespace whey.Frontend
{
    [Route("shop/account")]
    [Authorize] 
    public class ShopAccountController : Controller
    {
        private readonly ISqlConnections sqlConnections;

        public ShopAccountController(ISqlConnections sqlConnections)
        {
            this.sqlConnections = sqlConnections;
        }

        // GET /shop/account
        [HttpGet("")]
        public IActionResult Profile()
        {
            using var conn = sqlConnections.NewByKey("Default");
            var fld = KhachHangRow.Fields;

            // Lấy UserId hiện tại từ Claims
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Redirect("~/Account/Login");

            var userId = int.Parse(userIdStr);

            // Tìm thông tin khách hàng theo UserId
            var customer = conn.List<KhachHangRow>(q => q
                    .SelectTableFields()
                    .Where(fld.UserId == userId))
                .FirstOrDefault();

            // Nếu chưa có record, tạo object trống để hiển thị form
            if (customer == null)
            {
                customer = new KhachHangRow
                {
                    UserId = userId,
                    Email = User.Identity!.Name // gợi ý email = username
                };
            }

            return View("Profile", customer); // Views/ShopAccount/Profile.cshtml
        }

        // POST /shop/account
        [HttpPost("")]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(KhachHangRow model)
        {
            using var conn = sqlConnections.NewByKey("Default");
            var fld = KhachHangRow.Fields;

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr))
                return Redirect("~/Account/Login");

            var userId = int.Parse(userIdStr);

            model.UserId = userId;

            // Kiểm tra đã có record chưa
            var old = conn.List<KhachHangRow>(q => q
                    .SelectTableFields()
                    .Where(fld.UserId == userId))
                .FirstOrDefault();

            if (old == null)
            {
                conn.Insert(model);
            }
            else
            {
                model.Id = old.Id;
                conn.UpdateById(model);
            }

            TempData["Message"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Profile");
        }
    }
}