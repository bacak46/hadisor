using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class AddProfilePrivacyColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProfilGizliligi",
                table: "Kullanicilar",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilGizliligi",
                table: "Kullanicilar");
        }
    }
}
