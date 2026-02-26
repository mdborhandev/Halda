using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Casualsalaryupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "excludednames",
                table: "casualsalarysettings",
                newName: "includednames");

            migrationBuilder.RenameColumn(
                name: "excludedcolumns",
                table: "casualsalarysettings",
                newName: "includedcolumns");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "includednames",
                table: "casualsalarysettings",
                newName: "excludednames");

            migrationBuilder.RenameColumn(
                name: "includedcolumns",
                table: "casualsalarysettings",
                newName: "excludedcolumns");
        }
    }
}
