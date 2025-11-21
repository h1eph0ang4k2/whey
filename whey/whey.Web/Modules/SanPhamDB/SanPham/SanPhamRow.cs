namespace whey.SanPhamDB;

[ConnectionKey("Default"), Module("SanPhamDB"), TableName("SanPham")]
[DisplayName("San Pham"), InstanceName("San Pham")]
[ReadPermission("Administration:General")]
[ModifyPermission("Administration:General")]
[ServiceLookupPermission("Administration:General")]
[LookupScript]
public sealed class SanPhamRow : Row<SanPhamRow.RowFields>, IIdRow, INameRow
{
    [DisplayName("Ma Sp"), Identity, IdProperty]
    public int? MaSp { get => fields.MaSp[this]; set => fields.MaSp[this] = value; }

    [DisplayName("Ten Sp"), Size(150), NotNull, QuickSearch, NameProperty]
    public string TenSp { get => fields.TenSp[this]; set => fields.TenSp[this] = value; }

    [DisplayName("Gia Ban"), Size(18), NotNull]

    public decimal? GiaBan { get => fields.GiaBan[this]; set => fields.GiaBan[this] = value; }

    [DisplayName("So Luong"), NotNull]
    public int? SoLuong { get => fields.SoLuong[this]; set => fields.SoLuong[this] = value; }

    [DisplayName("Mo Ta")]
    public string MoTa { get => fields.MoTa[this]; set => fields.MoTa[this] = value; }

    [DisplayName("DanhMucSanPham"),
    ForeignKey(typeof(whey.DanhMucSanPhamDB.DanhMucSanPhamRow)),
    LeftJoin("jLoai"),
    LookupEditor(typeof(whey.DanhMucSanPhamDB.DanhMucSanPhamRow)),
    QuickFilter] 
    public int? MaLoai
    {
        get => fields.MaLoai[this];
        set => fields.MaLoai[this] = value;
    }

    [DisplayName("NhaCungCap"),
    ForeignKey(typeof(whey.NhaCungCapDB.NhaCungCapRow)),
    LeftJoin("jNcc"),
    LookupEditor(typeof(whey.NhaCungCapDB.NhaCungCapRow)),
    QuickFilter] 
    public int? MaNcc
    {
        get => fields.MaNcc[this];
        set => fields.MaNcc[this] = value;
    }

    [DisplayName("Anh Sp"),
    ImageUploadEditor(FilenameFormat ="SanPhamDB/SanPham/AnhSP/~")]
    
    public string AnhSp { get => fields.AnhSp[this]; set => fields.AnhSp[this] = value; }

    [DisplayName("Giảm Giá (%)"), Size(5), Scale(2), NotNull,
    Serenity.ComponentModel.DecimalEditor(MinValue = 0, MaxValue = 100, Decimals = 0)]
    public decimal? GiamGia
    {
        get => fields.GiamGia[this];
        set => fields.GiamGia[this] = value;
    }

    [DisplayName("Gia Khuyen Mai"), Size(18)]
    public decimal? GiaKhuyenMai { get => fields.GiaKhuyenMai[this]; set => fields.GiaKhuyenMai[this] = value; }

    [DisplayName("Hien Thi"), NotNull]
    public bool? HienThi { get => fields.HienThi[this]; set => fields.HienThi[this] = value; }

    [DisplayName("Created At"), NotNull]
    public DateTime? CreatedAt { get => fields.CreatedAt[this]; set => fields.CreatedAt[this] = value; }
    [DisplayName("Danh Mục"), Expression("jLoai.TenLoai")]
    public string DanhMucSanPham
    {
        get => fields.DanhMucSanPham[this];
        set => fields.DanhMucSanPham[this] = value;
    }

    [DisplayName("Nhà Cung Cấp"), Expression("jNcc.TenCongTy")]
    public string TenNhaCungCap
    {
        get => fields.TenNhaCungCap[this];
        set => fields.TenNhaCungCap[this] = value;
    }
    [DisplayName("Trạng Thái"),
    Expression("case when T0.GiamGia > 0 then 1 else 0 end"),
    QuickFilter]
    public bool? DangGiamGia
    {
        get => fields.DangGiamGia[this];
        set => fields.DangGiamGia[this] = value;
    }

    [DisplayName("Ảnh Chi Tiết"),
    MultipleImageUploadEditor(FilenameFormat = "SanPhamDB/SanPham/ChiTiet/~")]
    public string AnhChiTiet
    {
        get => fields.AnhChiTiet[this];
        set => fields.AnhChiTiet[this] = value;
    }


    public class RowFields : RowFieldsBase
    {
        public Int32Field MaSp;
        public StringField TenSp;
        public DecimalField GiaBan;
        public Int32Field SoLuong;
        public StringField MoTa;
        public Int32Field MaLoai;
        public Int32Field MaNcc;
        public StringField AnhSp;
        public DecimalField GiamGia;
        public DecimalField GiaKhuyenMai;
        public BooleanField HienThi;
        public DateTimeField CreatedAt;
        public StringField DanhMucSanPham;
        public StringField TenNhaCungCap;
        public BooleanField DangGiamGia;
        public StringField AnhChiTiet;



    }
}