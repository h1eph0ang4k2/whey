using MyRow = whey.KhachHangDB.KhachHangRow;

namespace whey.KhachHangDB;

public interface IKhachHangRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class KhachHangRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IKhachHangRetrieveHandler
{
}