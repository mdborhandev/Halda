using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class report : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "oldcustomvalue",
                table: "Reports");

            migrationBuilder.AddColumn<bool>(
                name: "isarchive",
                table: "Reports",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isarchive",
                table: "Reports");

            migrationBuilder.AddColumn<string>(
                name: "oldcustomvalue",
                table: "Reports",
                type: "text",
                nullable: true);
        }
    }
}
