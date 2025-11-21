namespace whey.KhachHangDB.Pages;

[PageAuthorize(typeof(KhachHangRow))]
public class KhachHangPage : Controller
{
    [Route("KhachHangDB/KhachHang")]
    public ActionResult Index()
    {
        return this.GridPage<KhachHangRow>("@/KhachHangDB/KhachHang/KhachHangPage");
    }
}