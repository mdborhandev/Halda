using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBankAddPaymodeType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_stamps_banks_bankcodeid",
                table: "stamps");

            migrationBuilder.DropIndex(
                name: "ix_stamps_bankcodeid",
                table: "stamps");

            migrationBuilder.DropColumn(
                name: "bankcodeid",
                table: "stamps");

            migrationBuilder.AddColumn<int>(
                name: "paymodetype",
                table: "stamps",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "paymodetype",
                table: "stamps");

            migrationBuilder.AddColumn<string>(
                name: "bankcodeid",
                table: "stamps",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_stamps_bankcodeid",
                table: "stamps",
                column: "bankcodeid");

            migrationBuilder.AddForeignKey(
                name: "fk_stamps_banks_bankcodeid",
                table: "stamps",
                column: "bankcodeid",
                principalTable: "banks",
                principalColumn: "id");
        }
    }
}
