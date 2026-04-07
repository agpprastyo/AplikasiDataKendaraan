using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace data_kendaraan.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kendaraan",
                columns: table => new
                {
                    NomorRegistrasi = table.Column<string>(type: "TEXT", nullable: false),
                    NamaPemilik = table.Column<string>(type: "TEXT", nullable: false),
                    Alamat = table.Column<string>(type: "TEXT", nullable: true),
                    MerkKendaraan = table.Column<string>(type: "TEXT", nullable: true),
                    TahunPembuatan = table.Column<int>(type: "INTEGER", nullable: true),
                    KapasitasSilinder = table.Column<int>(type: "INTEGER", nullable: true),
                    WarnaKendaraan = table.Column<string>(type: "TEXT", nullable: true),
                    BahanBakar = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kendaraan", x => x.NomorRegistrasi);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kendaraan");
        }
    }
}
