using MyRow = whey.SanPhamDB.SanPhamRow;

namespace whey.SanPhamDB;

public interface ISanPhamDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class SanPhamDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    ISanPhamDeleteHandler
{
}