using MyRow = whey.NhaCungCapDB.NhaCungCapRow;

namespace whey.NhaCungCapDB;

public interface INhaCungCapListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class NhaCungCapListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    INhaCungCapListHandler
{
}