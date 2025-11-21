using MyRow = whey.ShiperDB.ShippersRow;

namespace whey.ShiperDB;

public interface IShippersListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class ShippersListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IShippersListHandler
{
}