using MyRow = whey.KhachHangDB.KhachHangRow;

namespace whey.KhachHangDB;

public interface IKhachHangDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class KhachHangDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IKhachHangDeleteHandler
{
}