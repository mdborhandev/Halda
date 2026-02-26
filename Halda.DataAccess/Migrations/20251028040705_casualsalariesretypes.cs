using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class casualsalariesretypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "employeecode",
                table: "casualsalaries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "emptype",
                table: "casualsalaries",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "employeecode",
                table: "casualsalaries");

            migrationBuilder.DropColumn(
                name: "emptype",
                table: "casualsalaries");
        }
    }
}
