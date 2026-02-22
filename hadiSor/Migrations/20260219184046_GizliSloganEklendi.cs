using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class GizliSloganEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GizliSlogan",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GizliSlogan",
                table: "Kullanicilar");
        }
    }
}
