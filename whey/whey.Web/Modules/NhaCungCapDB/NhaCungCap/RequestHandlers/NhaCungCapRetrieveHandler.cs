using MyRow = whey.NhaCungCapDB.NhaCungCapRow;

namespace whey.NhaCungCapDB;

public interface INhaCungCapRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class NhaCungCapRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    INhaCungCapRetrieveHandler
{
}