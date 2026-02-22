using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class OnaySistemi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOnayli",
                table: "Takipler",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOnayli",
                table: "Takipler");
        }
    }
}
