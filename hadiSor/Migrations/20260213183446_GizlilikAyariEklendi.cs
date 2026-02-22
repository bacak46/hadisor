using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class GizlilikAyariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilGizliligi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "TakipciSayisi",
                table: "Kullanicilar");

            migrationBuilder.AddColumn<bool>(
                name: "ProfilGizli",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilGizli",
                table: "Kullanicilar");

            migrationBuilder.AddColumn<int>(
                name: "ProfilGizliligi",
                table: "Kullanicilar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TakipciSayisi",
                table: "Kullanicilar",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
