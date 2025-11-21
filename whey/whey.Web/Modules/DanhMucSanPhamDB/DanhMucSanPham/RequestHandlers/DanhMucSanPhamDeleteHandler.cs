using MyRow = whey.DanhMucSanPhamDB.DanhMucSanPhamRow;

namespace whey.DanhMucSanPhamDB;

public interface IDanhMucSanPhamDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class DanhMucSanPhamDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IDanhMucSanPhamDeleteHandler
{
}