using MyRow = whey.NhaCungCapDB.NhaCungCapRow;

namespace whey.NhaCungCapDB;

public interface INhaCungCapDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class NhaCungCapDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    INhaCungCapDeleteHandler
{
}