using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedSalaryTaxs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "fromamount",
                table: "salarytaxconfiguration",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "gender",
                table: "salarytaxconfiguration",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "taxpercentage",
                table: "salarytaxconfiguration",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "toamount",
                table: "salarytaxconfiguration",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fromamount",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "taxpercentage",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "toamount",
                table: "salarytaxconfiguration");
        }
    }
}
