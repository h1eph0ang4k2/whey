using MyRow = whey.SanPhamDB.SanPhamRow;

namespace whey.SanPhamDB;

public interface ISanPhamRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class SanPhamRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ISanPhamRetrieveHandler
{
}