using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace hadiSor.Migrations
{
    /// <inheritdoc />
    public partial class IP_Loglama_Sistemi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KayitIP",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SonGirisIP",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SonGirisTarihi",
                table: "Kullanicilar",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KayitIP",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "SonGirisIP",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "SonGirisTarihi",
                table: "Kullanicilar");
        }
    } // <-- SINIF BURADA KAPANIYOR
} // <-- AD ALANI (NAMESPACE) BURADA KAPANIYOR