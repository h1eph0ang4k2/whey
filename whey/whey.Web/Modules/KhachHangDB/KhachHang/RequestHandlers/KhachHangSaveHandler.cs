using MyRow = whey.KhachHangDB.KhachHangRow;

namespace whey.KhachHangDB;

public interface IKhachHangSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class KhachHangSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IKhachHangSaveHandler
{
}