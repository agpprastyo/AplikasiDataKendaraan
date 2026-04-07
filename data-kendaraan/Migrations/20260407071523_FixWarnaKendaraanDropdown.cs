using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace data_kendaraan.Migrations
{
    /// <inheritdoc />
    public partial class FixWarnaKendaraanDropdown : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Kendaraan_BahanBakar",
                table: "Kendaraan");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Kendaraan_WarnaKendaraan",
                table: "Kendaraan",
                sql: "\"WarnaKendaraan\" IS NULL OR \"WarnaKendaraan\" IN ('Merah', 'Hitam', 'Biru', 'Abu-Abu')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Kendaraan_WarnaKendaraan",
                table: "Kendaraan");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Kendaraan_BahanBakar",
                table: "Kendaraan",
                sql: "\"BahanBakar\" IS NULL OR \"BahanBakar\" IN ('Merah', 'Hitam', 'Biru', 'Abu-abu')");
        }
    }
}
