using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DometrainEFCore.Migrations
{
    /// <inheritdoc />
    public partial class DateTimeToChar8Convertor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReleaseDate",
                table: "Pictures",
                type: "char(8)",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldMaxLength: 128);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "ReleaseDate",
                table: "Pictures",
                type: "date",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(8)");
        }
    }
}
