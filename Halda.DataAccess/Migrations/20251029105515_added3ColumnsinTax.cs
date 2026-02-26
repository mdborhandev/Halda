using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class added3ColumnsinTax : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "exemptioncap",
                table: "salarytaxconfiguration",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "exemptionfraction",
                table: "salarytaxconfiguration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "includeexemption",
                table: "salarytaxconfiguration",
                type: "boolean",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "exemptioncap",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "exemptionfraction",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "includeexemption",
                table: "salarytaxconfiguration");
        }
    }
}
