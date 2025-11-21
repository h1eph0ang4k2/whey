using MyRow = whey.DanhMucSanPhamDB.DanhMucSanPhamRow;

namespace whey.DanhMucSanPhamDB;

public interface IDanhMucSanPhamSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class DanhMucSanPhamSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IDanhMucSanPhamSaveHandler
{
}