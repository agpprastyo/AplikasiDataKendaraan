using data_kendaraan.Models;
using Microsoft.EntityFrameworkCore;

namespace data_kendaraan.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Kendaraan> Kendaraan => Set<Kendaraan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kendaraan>(entity =>
        {
            entity.Property(e => e.NomorRegistrasi).HasMaxLength(20);
            entity.Property(e => e.NamaPemilik).HasMaxLength(100);
            entity.Property(e => e.Alamat).HasMaxLength(250);
            entity.Property(e => e.MerkKendaraan).HasMaxLength(100);
            entity.Property(e => e.WarnaKendaraan).HasMaxLength(50);
            entity.Property(e => e.BahanBakar).HasMaxLength(20);
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Kendaraan_WarnaKendaraan",
                "\"WarnaKendaraan\" IS NULL OR \"WarnaKendaraan\" IN ('Merah', 'Hitam', 'Biru', 'Abu-Abu')"));
        });
    }
}

