using MyRow = whey.NhaCungCapDB.NhaCungCapRow;

namespace whey.NhaCungCapDB;

public interface INhaCungCapSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class NhaCungCapSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    INhaCungCapSaveHandler
{
}