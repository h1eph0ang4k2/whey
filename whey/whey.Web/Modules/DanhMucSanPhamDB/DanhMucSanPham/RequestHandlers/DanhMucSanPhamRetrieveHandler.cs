using MyRow = whey.DanhMucSanPhamDB.DanhMucSanPhamRow;

namespace whey.DanhMucSanPhamDB;

public interface IDanhMucSanPhamRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class DanhMucSanPhamRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IDanhMucSanPhamRetrieveHandler
{
}