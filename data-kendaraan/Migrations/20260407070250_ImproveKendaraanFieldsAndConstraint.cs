using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace data_kendaraan.Migrations
{
    /// <inheritdoc />
    public partial class ImproveKendaraanFieldsAndConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE \"Kendaraan\" SET \"BahanBakar\" = NULL WHERE \"BahanBakar\" IS NOT NULL AND \"BahanBakar\" NOT IN ('Merah', 'Hitam', 'Biru', 'Abu-abu')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Kendaraan_BahanBakar",
                table: "Kendaraan",
                sql: "\"BahanBakar\" IS NULL OR \"BahanBakar\" IN ('Merah', 'Hitam', 'Biru', 'Abu-abu')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Kendaraan_BahanBakar",
                table: "Kendaraan");
        }
    }
}
