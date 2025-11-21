import { BooleanEditor, DateEditor, DecimalEditor, ImageUploadEditor, initFormType, IntegerEditor, LookupEditor, MultipleImageUploadEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface SanPhamForm {
    TenSp: StringEditor;
    GiaBan: DecimalEditor;
    SoLuong: IntegerEditor;
    MoTa: StringEditor;
    MaLoai: LookupEditor;
    MaNcc: LookupEditor;
    AnhSp: ImageUploadEditor;
    GiamGia: DecimalEditor;
    GiaKhuyenMai: DecimalEditor;
    HienThi: BooleanEditor;
    CreatedAt: DateEditor;
    AnhChiTiet: MultipleImageUploadEditor;
}

export class SanPhamForm extends PrefixedContext {
    static readonly formKey = 'SanPhamDB.SanPham';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!SanPhamForm.init) {
            SanPhamForm.init = true;

            var w0 = StringEditor;
            var w1 = DecimalEditor;
            var w2 = IntegerEditor;
            var w3 = LookupEditor;
            var w4 = ImageUploadEditor;
            var w5 = BooleanEditor;
            var w6 = DateEditor;
            var w7 = MultipleImageUploadEditor;

            initFormType(SanPhamForm, [
                'TenSp', w0,
                'GiaBan', w1,
                'SoLuong', w2,
                'MoTa', w0,
                'MaLoai', w3,
                'MaNcc', w3,
                'AnhSp', w4,
                'GiamGia', w1,
                'GiaKhuyenMai', w1,
                'HienThi', w5,
                'CreatedAt', w6,
                'AnhChiTiet', w7
            ]);
        }
    }
}