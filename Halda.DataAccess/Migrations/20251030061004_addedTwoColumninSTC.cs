using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedTwoColumninSTC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "includeinvestrebate",
                table: "salarytaxconfiguration",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "investrebatepercent",
                table: "salarytaxconfiguration",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "includeinvestrebate",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "investrebatepercent",
                table: "salarytaxconfiguration");
        }
    }
}
