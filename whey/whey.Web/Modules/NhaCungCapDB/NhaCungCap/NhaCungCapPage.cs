namespace whey.NhaCungCapDB.Pages;

[PageAuthorize(typeof(NhaCungCapRow))]
public class NhaCungCapPage : Controller
{
    [Route("NhaCungCapDB/NhaCungCap")]
    public ActionResult Index()
    {
        return this.GridPage<NhaCungCapRow>("@/NhaCungCapDB/NhaCungCap/NhaCungCapPage");
    }
}