using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class removeinstallment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "installmentno",
                table: "advancesalaries");

            migrationBuilder.DropColumn(
                name: "maxinstallments",
                table: "advancesalaries");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "installmentno",
                table: "advancesalaries",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "maxinstallments",
                table: "advancesalaries",
                type: "integer",
                nullable: true);
        }
    }
}
