import { fieldsProxy } from "@serenity-is/corelib";

export interface ShippersRow {
    MaShipper?: number;
    MaShipperCode?: string;
    TenCongTy?: string;
    TenShipper?: string;
    SoDienThoai?: string;
}

export abstract class ShippersRow {
    static readonly idProperty = 'MaShipper';
    static readonly nameProperty = 'MaShipperCode';
    static readonly localTextPrefix = 'ShiperDB.Shippers';
    static readonly deletePermission = 'Administration:General';
    static readonly insertPermission = 'Administration:General';
    static readonly readPermission = 'Administration:General';
    static readonly updatePermission = 'Administration:General';

    static readonly Fields = fieldsProxy<ShippersRow>();
}