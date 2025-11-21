declare const Serenity: any;

import { EntityGrid } from '@serenity-is/corelib';
import { SanPhamColumns, SanPhamRow, SanPhamService } from '../../ServerTypes/SanPhamDB';
import { SanPhamDialog } from './SanPhamDialog';

export class SanPhamGrid extends EntityGrid<SanPhamRow> {
    static override[Symbol.typeInfo] = this.registerClass("whey.SanPhamDB.SanPhamGrid");

    protected override getColumnsKey() { return SanPhamColumns.columnsKey; }
    protected override getDialogType() { return SanPhamDialog; }
    protected override getRowDefinition() { return SanPhamRow; }
    protected override getService() { return SanPhamService.baseUrl; }

    protected override createQuickFilters(): void {
        super.createQuickFilters();

        const fld = SanPhamRow.Fields;

        // --- Giá từ ---
        this.addQuickFilter({
            field: "GiaBanFrom",
            title: "Giá từ",
            type: Serenity.IntegerEditor,   // 👈 đổi ở đây
            handler: h => {
                if (!h.active || h.value == null)
                    return;

                const fld = SanPhamRow.Fields;
                const c = [[fld.GiaBan], '>=', h.value];
                h.request.Criteria = Serenity.Criteria.and(h.request.Criteria, c);
            }
        });

        // --- Giá đến ---
        this.addQuickFilter({
            field: "GiaBanTo",
            title: "Giá đến",
            type: Serenity.IntegerEditor,   // 👈 đổi ở đây
            handler: h => {
                if (!h.active || h.value == null)
                    return;

                const fld = SanPhamRow.Fields;
                const c = [[fld.GiaBan], '<=', h.value];
                h.request.Criteria = Serenity.Criteria.and(h.request.Criteria, c);
            }
        });
    }
}