using FluentMigrator;

namespace whey.Migrations.DefaultDB;
[DefaultDB, MigrationKey(20251121_1403)]
public class DefaultDB_20251121_1403_Initial : AutoReversingMigration
{
    public override void Up()
    {
        Alter.Table("SanPham")
            .AddColumn("AnhChiTiet")
                .AsString(int.MaxValue)   
                .Nullable();
    }
}