using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace QuanLyKhachSan.DAL.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(QLKhachSanDbContext db)
    {
        var target = db.Database.GetDbConnection().Database;
        if (string.IsNullOrWhiteSpace(target) ||
            new[] { "master", "model", "tempdb", "msdb" }.Contains(target, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Hãy chọn cơ sở dữ liệu riêng cho khách sạn.");

        var creator = db.GetService<IRelationalDatabaseCreator>();
        if (await creator.ExistsAsync() && await creator.HasTablesAsync())
        {
            var history = (await db.Database.GetAppliedMigrationsAsync()).ToList();
            if (history.Except(db.Database.GetMigrations()).Any())
                throw new InvalidOperationException("Database có lịch sử Migration khác phiên bản ứng dụng.");
            if (history.Count == 0) await AdoptLegacyAsync(db);
        }

        await db.Database.MigrateAsync();
        await DataSeeder.SeedAsync(db);
    }

    // Chỉ ghi nhận InitialCreate cho đúng cấu trúc cũ, không tạo lại 16 bảng đã có.
    private static async Task AdoptLegacyAsync(QLKhachSanDbContext db)
    {
        var columns = await db.Database.SqlQuery<string>($"""
            SELECT TABLE_NAME + '.' + COLUMN_NAME + ':' +
                CASE WHEN DATA_TYPE IN ('nvarchar','varchar') THEN DATA_TYPE+'('+CAST(CHARACTER_MAXIMUM_LENGTH AS varchar(10))+')'
                     WHEN DATA_TYPE='decimal' THEN 'decimal('+CAST(NUMERIC_PRECISION AS varchar(10))+','+CAST(NUMERIC_SCALE AS varchar(10))+')'
                     WHEN DATA_TYPE='datetime' THEN 'datetime2'
                     ELSE DATA_TYPE END + ':' + IS_NULLABLE AS [Value]
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME <> '__EFMigrationsHistory'
            """).ToListAsync();
        var tables = db.Model.GetRelationalModel().Tables.ToArray();
        var expected = tables.SelectMany(t => t.Columns.Select(c =>
            $"{t.Name}.{c.Name}:{c.StoreType}:{(c.IsNullable ? "YES" : "NO")}")).ToHashSet();
        const string arrival = "CTPhieuDatPhong.NgayNhanThucTe:date:YES";
        if (!columns.Contains(arrival)) expected.Remove(arrival);
        if (!expected.SetEquals(columns))
            throw new InvalidOperationException("Cấu trúc cột không khớp 16 bảng khách sạn. Không tự động chuyển đổi.");

        var keys = await db.Database.SqlQuery<string>($"""
            SELECT OBJECT_NAME(i.object_id)+'.'+COL_NAME(i.object_id,c.column_id)+':'+CAST(c.key_ordinal AS varchar(5)) AS [Value]
            FROM sys.indexes i JOIN sys.index_columns c ON i.object_id=c.object_id AND i.index_id=c.index_id
            WHERE i.is_primary_key=1 AND OBJECT_SCHEMA_NAME(i.object_id)='dbo' AND OBJECT_NAME(i.object_id)<>'__EFMigrationsHistory'
            UNION ALL
            SELECT OBJECT_NAME(f.parent_object_id)+'.'+COL_NAME(f.parent_object_id,f.parent_column_id)+'->'+
                OBJECT_NAME(f.referenced_object_id)+'.'+COL_NAME(f.referenced_object_id,f.referenced_column_id)
            FROM sys.foreign_key_columns f JOIN sys.foreign_keys k ON k.object_id=f.constraint_object_id
            WHERE OBJECT_SCHEMA_NAME(f.parent_object_id)='dbo' AND k.is_disabled=0 AND k.delete_referential_action=0
            """).ToListAsync();
        var primary = tables.SelectMany(t => t.PrimaryKey!.Columns.Select((c,i) => $"{t.Name}.{c.Name}:{i+1}"));
        var foreign = tables.SelectMany(t => t.ForeignKeyConstraints.SelectMany(f => f.Columns.Select((c,i) =>
            $"{t.Name}.{c.Name}->{f.PrincipalTable.Name}.{f.PrincipalColumns[i].Name}")));
        if (!primary.Concat(foreign).Order().SequenceEqual(keys.Order()))
            throw new InvalidOperationException("Khóa chính hoặc khóa ngoại không khớp. Không tự động chuyển đổi.");

        var history = db.GetService<IHistoryRepository>();
        using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(history.GetCreateIfNotExistsScript());
        await db.Database.ExecuteSqlRawAsync(history.GetInsertScript(new HistoryRow("20261220162525_InitialCreate", "8.0.34")));
        await tx.CommitAsync();
    }
}
