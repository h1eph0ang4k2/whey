using MyRow = whey.KhachHangDB.KhachHangRow;

namespace whey.KhachHangDB;

public interface IKhachHangListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class KhachHangListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IKhachHangListHandler
{
}