using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class SosyalMedyaDuzenleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Baslik",
                table: "Sorular");

            migrationBuilder.DropColumn(
                name: "OnayliHesap",
                table: "Kullanicilar");

            migrationBuilder.RenameColumn(
                name: "OlusturulmaTarihi",
                table: "Sorular",
                newName: "OlusturmaTarihi");

            migrationBuilder.AddColumn<int>(
                name: "AliciId",
                table: "Sorular",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BegeniSayisi",
                table: "Sorular",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Cevap",
                table: "Sorular",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Biyografi",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilResmi",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AliciId",
                table: "Sorular");

            migrationBuilder.DropColumn(
                name: "BegeniSayisi",
                table: "Sorular");

            migrationBuilder.DropColumn(
                name: "Cevap",
                table: "Sorular");

            migrationBuilder.DropColumn(
                name: "Biyografi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "ProfilResmi",
                table: "Kullanicilar");

            migrationBuilder.RenameColumn(
                name: "OlusturmaTarihi",
                table: "Sorular",
                newName: "OlusturulmaTarihi");

            migrationBuilder.AddColumn<string>(
                name: "Baslik",
                table: "Sorular",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "OnayliHesap",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
