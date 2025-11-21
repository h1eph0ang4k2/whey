namespace whey.ShiperDB.Pages;

[PageAuthorize(typeof(ShippersRow))]
public class ShippersPage : Controller
{
    [Route("ShiperDB/Shippers")]
    public ActionResult Index()
    {
        return this.GridPage<ShippersRow>("@/ShiperDB/Shippers/ShippersPage");
    }
}