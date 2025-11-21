using Microsoft.AspNetCore.Mvc;
using Serenity.Data;
using whey.SanPhamDB;

namespace whey.Frontend
{
    [Route("shop")]                    // base url: /shop
    public class ShopController : Controller
    {
        private readonly ISqlConnections sqlConnections;

        public ShopController(ISqlConnections sqlConnections)
        {
            this.sqlConnections = sqlConnections;
        }

        // GET /shop
        
        [HttpGet("")]
        public IActionResult Index()
        {
            using var conn = sqlConnections.NewByKey("Default");
            var fld = SanPhamRow.Fields;

            var products = conn.List<SanPhamRow>(q => q
                .SelectTableFields()
                .Select(fld.DanhMucSanPham)
                .Where(fld.HienThi == 1)
                .OrderBy(fld.CreatedAt, desc: true));   

            return View(products);   // Views/Shop/Index.cshtml
        }
        // GET /shop/detail/1
        [HttpGet("detail/{id}")]
        public IActionResult Detail(int id)
        {
            using var conn = sqlConnections.NewByKey("Default");
            var fld = SanPhamRow.Fields;

            var product = conn.List<SanPhamRow>(q => q
                    .SelectTableFields()              
                    .Select(fld.DanhMucSanPham)       
                    .Select(fld.TenNhaCungCap)        
                    .Where(fld.MaSp == id))
                .FirstOrDefault();

            if (product == null)
                return NotFound();

            return View(product);     // Views/Shop/Detail.cshtml
        }
    }
}