using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addingLoanPolicy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "compound",
                table: "loansetups");

            migrationBuilder.AddColumn<int>(
                name: "loanpolicy",
                table: "loansetups",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "maxamount",
                table: "loansetups",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "maxinstallment",
                table: "loansetups",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "minamount",
                table: "loansetups",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "mininstallment",
                table: "loansetups",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "loanpolicy",
                table: "loansetups");

            migrationBuilder.DropColumn(
                name: "maxamount",
                table: "loansetups");

            migrationBuilder.DropColumn(
                name: "maxinstallment",
                table: "loansetups");

            migrationBuilder.DropColumn(
                name: "minamount",
                table: "loansetups");

            migrationBuilder.DropColumn(
                name: "mininstallment",
                table: "loansetups");

            migrationBuilder.AddColumn<int>(
                name: "compound",
                table: "loansetups",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
