import { EntityDialog } from '@serenity-is/corelib';
import { DanhMucSanPhamForm, DanhMucSanPhamRow, DanhMucSanPhamService } from '../../ServerTypes/DanhMucSanPhamDB';

export class DanhMucSanPhamDialog extends EntityDialog<DanhMucSanPhamRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("whey.DanhMucSanPhamDB.");

    protected override getFormKey() { return DanhMucSanPhamForm.formKey; }
    protected override getRowDefinition() { return DanhMucSanPhamRow; }
    protected override getService() { return DanhMucSanPhamService.baseUrl; }

    protected form = new DanhMucSanPhamForm(this.idPrefix);
}