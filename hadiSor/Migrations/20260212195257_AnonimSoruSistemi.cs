using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class AnonimSoruSistemi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BegeniSayisi",
                table: "Sorular",
                newName: "SoranId");

            migrationBuilder.AddColumn<bool>(
                name: "IsAnonim",
                table: "Sorular",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAnonim",
                table: "Sorular");

            migrationBuilder.RenameColumn(
                name: "SoranId",
                table: "Sorular",
                newName: "BegeniSayisi");
        }
    }
}
