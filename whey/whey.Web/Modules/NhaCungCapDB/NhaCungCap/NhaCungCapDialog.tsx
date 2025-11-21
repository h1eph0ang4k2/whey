import { EntityDialog } from '@serenity-is/corelib';
import { NhaCungCapForm, NhaCungCapRow, NhaCungCapService } from '../../ServerTypes/NhaCungCapDB';

export class NhaCungCapDialog extends EntityDialog<NhaCungCapRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("whey.NhaCungCapDB.");

    protected override getFormKey() { return NhaCungCapForm.formKey; }
    protected override getRowDefinition() { return NhaCungCapRow; }
    protected override getService() { return NhaCungCapService.baseUrl; }

    protected form = new NhaCungCapForm(this.idPrefix);
}