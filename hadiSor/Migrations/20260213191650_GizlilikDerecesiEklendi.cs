using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class GizlilikDerecesiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilGizli",
                table: "Kullanicilar");

            migrationBuilder.AddColumn<int>(
                name: "GizlilikDerecesi",
                table: "Kullanicilar",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GizlilikDerecesi",
                table: "Kullanicilar");

            migrationBuilder.AddColumn<bool>(
                name: "ProfilGizli",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
