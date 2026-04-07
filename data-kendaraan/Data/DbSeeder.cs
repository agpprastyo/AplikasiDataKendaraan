using data_kendaraan.Models;
using Microsoft.EntityFrameworkCore;

namespace data_kendaraan.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var enabled = configuration.GetValue<bool>("SeedData:Enabled");
        if (!enabled)
        {
            return;
        }

        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Kendaraan.AnyAsync())
        {
            return;
        }

        context.Kendaraan.AddRange(
            new Kendaraan
            {
                NomorRegistrasi = "B-1234-ABC",
                NamaPemilik = "Andi Pratama",
                Alamat = "Jakarta",
                MerkKendaraan = "Honda",
                TahunPembuatan = 2020,
                KapasitasSilinder = 150,
                WarnaKendaraan = "Hitam",
                BahanBakar = "Bensin"
            },
            new Kendaraan
            {
                NomorRegistrasi = "D-5678-XYZ",
                NamaPemilik = "Siti Nurhaliza",
                Alamat = "Bandung",
                MerkKendaraan = "Yamaha",
                TahunPembuatan = 2021,
                KapasitasSilinder = 155,
                WarnaKendaraan = "Merah",
                BahanBakar = "Solar"
            });

        await context.SaveChangesAsync();
    }
}

