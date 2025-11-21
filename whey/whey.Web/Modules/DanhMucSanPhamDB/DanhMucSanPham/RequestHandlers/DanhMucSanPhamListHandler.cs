using MyRow = whey.DanhMucSanPhamDB.DanhMucSanPhamRow;

namespace whey.DanhMucSanPhamDB;

public interface IDanhMucSanPhamListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class DanhMucSanPhamListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IDanhMucSanPhamListHandler
{
}