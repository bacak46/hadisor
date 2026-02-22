using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class MaviTikVeGizlilikEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMaviTik",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMaviTik",
                table: "Kullanicilar");
        }
    }
}
