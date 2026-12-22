using Microsoft.EntityFrameworkCore;

namespace Lab04.Models;

public class QuanLySinhVienDbContext : DbContext
{
    public DbSet<SinhVien> SinhViens { get; set; } = null!;
    public DbSet<Khoa> Khoas { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Máy này đang chạy SQL Server Express (MSSQL$SQLEXPRESS) với SQLBrowser đang tắt,
        // dùng tiền tố lpc: (Shared Memory) để kết nối trực tiếp ổn định không phụ thuộc tên máy.
        // Nếu chạy trên máy khác dùng LocalDB, đổi Server thành (localdb)\mssqllocaldb
        optionsBuilder.UseSqlServer(
            @"Server=lpc:.\SQLEXPRESS;Database=Lab04_QuanLySV;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SinhVien>()
            .HasOne(sv => sv.Khoa)
            .WithMany(k => k.SinhViens)
            .HasForeignKey(sv => sv.KhoaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SinhVien>()
            .HasIndex(sv => sv.MaSV)
            .IsUnique();

        modelBuilder.Entity<Khoa>()
            .HasIndex(k => k.TenKhoa)
            .IsUnique();
    }
}
