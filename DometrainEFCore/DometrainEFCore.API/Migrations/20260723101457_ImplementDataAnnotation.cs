using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DometrainEFCore.Migrations
{
    /// <inheritdoc />
    public partial class ImplementDataAnnotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Movies",
                table: "Movies");

            migrationBuilder.RenameTable(
                name: "Movies",
                newName: "Pictures");

            migrationBuilder.RenameColumn(
                name: "Synopsis",
                table: "Pictures",
                newName: "Plot");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Pictures",
                newName: "Identifier");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Pictures",
                type: "varchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Plot",
                table: "Pictures",
                type: "varchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pictures",
                table: "Pictures",
                column: "Identifier");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Pictures",
                table: "Pictures");

            migrationBuilder.RenameTable(
                name: "Pictures",
                newName: "Movies");

            migrationBuilder.RenameColumn(
                name: "Plot",
                table: "Movies",
                newName: "Synopsis");

            migrationBuilder.RenameColumn(
                name: "Identifier",
                table: "Movies",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Synopsis",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movies",
                table: "Movies",
                column: "Id");
        }
    }
}
