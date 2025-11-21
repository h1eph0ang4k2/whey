import { proxyTexts } from "@serenity-is/corelib";

namespace texts {
    export declare namespace Db {
        export function asKey(): typeof Db;
        export function asTry(): typeof Db;
        namespace Administration {
            export function asKey(): typeof Administration;
            export function asTry(): typeof Administration;
            namespace Language {
                export function asKey(): typeof Language;
                export function asTry(): typeof Language;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const LanguageId: string;
                export const LanguageName: string;
            }
            namespace Role {
                export function asKey(): typeof Role;
                export function asTry(): typeof Role;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const RoleId: string;
                export const RoleName: string;
            }
            namespace RolePermission {
                export function asKey(): typeof RolePermission;
                export function asTry(): typeof RolePermission;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const PermissionKey: string;
                export const RoleId: string;
                export const RoleName: string;
                export const RolePermissionId: string;
            }
            namespace User {
                export function asKey(): typeof User;
                export function asTry(): typeof User;
                export const DisplayName: string;
                export const Email: string;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const InsertDate: string;
                export const InsertUserId: string;
                export const IsActive: string;
                export const LastDirectoryUpdate: string;
                export const Password: string;
                export const PasswordConfirm: string;
                export const PasswordHash: string;
                export const PasswordSalt: string;
                export const Roles: string;
                export const Source: string;
                export const UpdateDate: string;
                export const UpdateUserId: string;
                export const UserId: string;
                export const UserImage: string;
                export const Username: string;
            }
            namespace UserPermission {
                export function asKey(): typeof UserPermission;
                export function asTry(): typeof UserPermission;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const Granted: string;
                export const PermissionKey: string;
                export const User: string;
                export const UserId: string;
                export const UserPermissionId: string;
                export const Username: string;
            }
            namespace UserRole {
                export function asKey(): typeof UserRole;
                export function asTry(): typeof UserRole;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const RoleId: string;
                export const RoleName: string;
                export const User: string;
                export const UserId: string;
                export const UserRoleId: string;
                export const Username: string;
            }
        }
        namespace DanhMucSanPhamDB {
            export function asKey(): typeof DanhMucSanPhamDB;
            export function asTry(): typeof DanhMucSanPhamDB;
            namespace DanhMucSanPham {
                export function asKey(): typeof DanhMucSanPham;
                export function asTry(): typeof DanhMucSanPham;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const MaLoai: string;
                export const MoTa: string;
                export const TenLoai: string;
            }
        }
        namespace KhachHangDB {
            export function asKey(): typeof KhachHangDB;
            export function asTry(): typeof KhachHangDB;
            namespace KhachHang {
                export function asKey(): typeof KhachHang;
                export function asTry(): typeof KhachHang;
                export const DiaChi: string;
                export const DienThoai: string;
                export const Email: string;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const GioiTinh: string;
                export const HoTen: string;
                export const Id: string;
                export const MaBuuChinh: string;
                export const NgaySinh: string;
                export const QuanHuyen: string;
                export const TinhThanh: string;
                export const UserId: string;
            }
        }
        namespace NhaCungCapDB {
            export function asKey(): typeof NhaCungCapDB;
            export function asTry(): typeof NhaCungCapDB;
            namespace NhaCungCap {
                export function asKey(): typeof NhaCungCap;
                export function asTry(): typeof NhaCungCap;
                export const ChucDanhLienHe: string;
                export const CreatedAt: string;
                export const DiaChi: string;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const MaBuuChinh: string;
                export const MaNcc: string;
                export const MaSoThue: string;
                export const QuocGia: string;
                export const SoDienThoai: string;
                export const TenCongTy: string;
                export const TenLienHe: string;
                export const ThanhPho: string;
                export const TrangChu: string;
            }
        }
        namespace SanPhamDB {
            export function asKey(): typeof SanPhamDB;
            export function asTry(): typeof SanPhamDB;
            namespace SanPham {
                export function asKey(): typeof SanPham;
                export function asTry(): typeof SanPham;
                export const AnhChiTiet: string;
                export const AnhSp: string;
                export const CreatedAt: string;
                export const DangGiamGia: string;
                export const DanhMucSanPham: string;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const GiaBan: string;
                export const GiaKhuyenMai: string;
                export const GiamGia: string;
                export const HienThi: string;
                export const MaLoai: string;
                export const MaNcc: string;
                export const MaSp: string;
                export const MoTa: string;
                export const SoLuong: string;
                export const TenNhaCungCap: string;
                export const TenSp: string;
            }
        }
        namespace ShiperDB {
            export function asKey(): typeof ShiperDB;
            export function asTry(): typeof ShiperDB;
            namespace Shippers {
                export function asKey(): typeof Shippers;
                export function asTry(): typeof Shippers;
                export const EntityPlural: string;
                export const EntitySingular: string;
                export const MaShipper: string;
                export const MaShipperCode: string;
                export const SoDienThoai: string;
                export const TenCongTy: string;
                export const TenShipper: string;
            }
        }
    }
    export declare namespace Forms {
        export function asKey(): typeof Forms;
        export function asTry(): typeof Forms;
        namespace Membership {
            export function asKey(): typeof Membership;
            export function asTry(): typeof Membership;
            namespace Login {
                export function asKey(): typeof Login;
                export function asTry(): typeof Login;
                export const ForgotPassword: string;
                export const LoginToYourAccount: string;
                export const RememberMe: string;
                export const SignInButton: string;
                export const SignUpButton: string;
            }
            namespace SignUp {
                export function asKey(): typeof SignUp;
                export function asTry(): typeof SignUp;
                export const ActivateEmailSubject: string;
                export const ActivationCompleteMessage: string;
                export const ConfirmEmail: string;
                export const ConfirmPassword: string;
                export const DisplayName: string;
                export const Email: string;
                export const FormInfo: string;
                export const FormTitle: string;
                export const Password: string;
                export const SubmitButton: string;
                export const Success: string;
            }
        }
        export const SiteTitle: string;
    }
    export declare namespace Site {
        export function asKey(): typeof Site;
        export function asTry(): typeof Site;
        namespace AccessDenied {
            export function asKey(): typeof AccessDenied;
            export function asTry(): typeof AccessDenied;
            export const ClickToChangeUser: string;
            export const ClickToLogin: string;
            export const LackPermissions: string;
            export const NotLoggedIn: string;
            export const PageTitle: string;
        }
        namespace Layout {
            export function asKey(): typeof Layout;
            export function asTry(): typeof Layout;
            export const Language: string;
            export const Theme: string;
        }
        namespace RolePermissionDialog {
            export function asKey(): typeof RolePermissionDialog;
            export function asTry(): typeof RolePermissionDialog;
            export const DialogTitle: string;
            export const EditButton: string;
            export const SaveSuccess: string;
        }
        namespace UserDialog {
            export function asKey(): typeof UserDialog;
            export function asTry(): typeof UserDialog;
            export const EditPermissionsButton: string;
            export const EditRolesButton: string;
        }
        namespace UserPermissionDialog {
            export function asKey(): typeof UserPermissionDialog;
            export function asTry(): typeof UserPermissionDialog;
            export const DialogTitle: string;
            export const Grant: string;
            export const Permission: string;
            export const Revoke: string;
            export const SaveSuccess: string;
        }
        namespace ValidationError {
            export function asKey(): typeof ValidationError;
            export function asTry(): typeof ValidationError;
            export const Title: string;
        }
    }
    export declare namespace Validation {
        export function asKey(): typeof Validation;
        export function asTry(): typeof Validation;
        export const AuthenticationError: string;
        export const CurrentPasswordMismatch: string;
        export const DeleteForeignKeyError: string;
        export const EmailConfirm: string;
        export const EmailInUse: string;
        export const InvalidActivateToken: string;
        export const InvalidResetToken: string;
        export const MinRequiredPasswordLength: string;
        export const PasswordConfirmMismatch: string;
        export const SavePrimaryKeyError: string;
    }

}

const Texts: typeof texts = proxyTexts({}, '', {
    Db: {
        Administration: {
            Language: {},
            Role: {},
            RolePermission: {},
            User: {},
            UserPermission: {},
            UserRole: {}
        },
        DanhMucSanPhamDB: {
            DanhMucSanPham: {}
        },
        KhachHangDB: {
            KhachHang: {}
        },
        NhaCungCapDB: {
            NhaCungCap: {}
        },
        SanPhamDB: {
            SanPham: {}
        },
        ShiperDB: {
            Shippers: {}
        }
    },
    Forms: {
        Membership: {
            Login: {},
            SignUp: {}
        }
    },
    Site: {
        AccessDenied: {},
        Layout: {},
        RolePermissionDialog: {},
        UserDialog: {},
        UserPermissionDialog: {},
        ValidationError: {}
    },
    Validation: {}
}) as any;

export const AccessDeniedViewTexts = Texts.Site.AccessDenied;
export const LoginFormTexts = Texts.Forms.Membership.Login;
export const MembershipValidationTexts = Texts.Validation;
export const RolePermissionDialogTexts = Texts.Site.RolePermissionDialog;
export const SignUpFormTexts = Texts.Forms.Membership.SignUp;
export const SiteFormTexts = Texts.Forms;
export const SiteLayoutTexts = Texts.Site.Layout;
export const SqlExceptionHelperTexts = Texts.Validation;
export const UserDialogTexts = Texts.Site.UserDialog;
export const UserPermissionDialogTexts = Texts.Site.UserPermissionDialog;
export const ValidationErrorViewTexts = Texts.Site.ValidationError;