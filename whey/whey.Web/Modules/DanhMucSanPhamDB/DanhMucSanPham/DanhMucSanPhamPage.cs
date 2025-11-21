namespace whey.DanhMucSanPhamDB.Pages;

[PageAuthorize(typeof(DanhMucSanPhamRow))]
public class DanhMucSanPhamPage : Controller
{
    [Route("DanhMucSanPhamDB/DanhMucSanPham")]
    public ActionResult Index()
    {
        return this.GridPage<DanhMucSanPhamRow>("@/DanhMucSanPhamDB/DanhMucSanPham/DanhMucSanPhamPage");
    }
}