using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<SupplyCategory> Categories => Set<SupplyCategory>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<IssueItem> IssueItems => Set<IssueItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình bảng SupplyCategories
        modelBuilder.Entity<SupplyCategory>(entity =>
        {
            entity.ToTable("SupplyCategories");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
        });

        // Cau hinh bang Supplies
        modelBuilder.Entity<Supply>(entity =>
        {
            entity.ToTable("Supplies");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Sku).IsRequired().HasMaxLength(50);
            entity.Property(s => s.Barcode).IsRequired().HasMaxLength(50).HasDefaultValue("0000000000000");
            entity.Property(s => s.Name).IsRequired().HasMaxLength(150);
            entity.Property(s => s.Supplier).HasMaxLength(150);
            entity.Property(s => s.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(s => s.Quantity).IsRequired();
            entity.Property(s => s.MinStock).IsRequired();
            
            entity.Property(s => s.RowVersion).IsRowVersion();
            entity.HasIndex(s => s.Sku).IsUnique();
            entity.HasQueryFilter(s => !s.IsDeleted);

            // Thiet lap quan he Mot-Nhieu voi danh muc Category
            entity.HasOne(s => s.Category)
                  .WithMany(c => c.Supplies)
                  .HasForeignKey(s => s.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Cau hinh bang Issues (Phieu xuat kho)
        modelBuilder.Entity<Issue>(entity =>
        {
            entity.ToTable("Issues");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.RecipientName).IsRequired().HasMaxLength(100);
            entity.Property(i => i.TotalValue).HasColumnType("decimal(18,2)");
        });

        // Cau hinh bang IssueItems (Chi tiet phieu xuat kho)
        modelBuilder.Entity<IssueItem>(entity =>
        {
            entity.ToTable("IssueItems");
            entity.HasKey(ii => ii.Id);
            entity.Property(ii => ii.UnitPrice).HasColumnType("decimal(18,2)");

            // Thiet lap cac quan he lien ket
            entity.HasOne(ii => ii.Issue)
                  .WithMany(i => i.IssueItems)
                  .HasForeignKey(ii => ii.IssueId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ii => ii.Supply)
                  .WithMany()
                  .HasForeignKey(ii => ii.SupplyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Nap du lieu mau ban dau (Seed Data)
        modelBuilder.Entity<SupplyCategory>().HasData(
            new SupplyCategory { Id = 1, Name = "Dụng cụ bảo hộ (PPE)" },
            new SupplyCategory { Id = 2, Name = "Thiết bị y tế" },
            new SupplyCategory { Id = 3, Name = "Vật tư tiêu hao" }
        );

        modelBuilder.Entity<Supply>().HasData(
            new Supply { Id = 1, Sku = "PPE-MSK-001", Barcode = "8933000100018", Name = "Khẩu trang N95", CategoryId = 1, Supplier = "3M Medical", UnitPrice = 25000, Quantity = 150, MinStock = 50, LastUpdatedAt = new DateTime(2026, 5, 20, 8, 0, 0), CreatedAt = new DateTime(2026, 5, 20, 8, 0, 0), IsDeleted = false },
            new Supply { Id = 2, Sku = "EQP-BPM-002", Barcode = "8933000100025", Name = "Máy đo huyết áp", CategoryId = 2, Supplier = "Omron Healthcare", UnitPrice = 1200000, Quantity = 4, MinStock = 5, LastUpdatedAt = new DateTime(2026, 5, 21, 9, 30, 0), CreatedAt = new DateTime(2026, 5, 21, 9, 30, 0), IsDeleted = false },
            new Supply { Id = 3, Sku = "CVS-ALC-003", Barcode = "8933000100032", Name = "Cồn y tế 70 độ", CategoryId = 3, Supplier = "Pharmacity", UnitPrice = 15000, Quantity = 0, MinStock = 20, LastUpdatedAt = new DateTime(2026, 5, 22, 10, 15, 0), CreatedAt = new DateTime(2026, 5, 22, 10, 15, 0), IsDeleted = false },
            new Supply { Id = 4, Sku = "PPE-GLV-004", Barcode = "8933000100049", Name = "Găng tay cao su", CategoryId = 1, Supplier = "VGlove", UnitPrice = 85000, Quantity = 30, MinStock = 10, LastUpdatedAt = new DateTime(2026, 5, 20, 14, 0, 0), CreatedAt = new DateTime(2026, 5, 20, 14, 0, 0), IsDeleted = false },
            new Supply { Id = 5, Sku = "CVS-SYR-005", Barcode = "8933000100056", Name = "Bơm kim tiêm 5ml", CategoryId = 3, Supplier = "Vinahook", UnitPrice = 2000, Quantity = 500, MinStock = 100, LastUpdatedAt = new DateTime(2026, 5, 19, 8, 45, 0), CreatedAt = new DateTime(2026, 5, 19, 8, 45, 0), IsDeleted = false },
            new Supply { Id = 6, Sku = "CVS-BDG-006", Barcode = "8933000100063", Name = "Băng gạc y tế", CategoryId = 3, Supplier = "BaoThach", UnitPrice = 5000, Quantity = 15, MinStock = 50, LastUpdatedAt = new DateTime(2026, 5, 22, 16, 20, 0), CreatedAt = new DateTime(2026, 5, 22, 16, 20, 0), IsDeleted = false }
        );

        modelBuilder.Entity<Issue>().HasData(
            new Issue { Id = 1, RecipientName = "Khoa Cấp cứu", IssueDate = new DateTime(2026, 6, 15, 8, 30, 0), TotalValue = 125000 }
        );

        modelBuilder.Entity<IssueItem>().HasData(
            new IssueItem { Id = 1, IssueId = 1, SupplyId = 1, Quantity = 5, UnitPrice = 25000 }
        );
    }
}
