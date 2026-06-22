using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelRezervacije.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PreimenovanDatumRegistracije : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DatumRezervacije",
                table: "Korisnici",
                newName: "DatumRegistracije");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DatumKreiranja",
                table: "Rezervacije",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DatumRegistracije",
                table: "Korisnici",
                newName: "DatumRezervacije");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DatumKreiranja",
                table: "Rezervacije",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
