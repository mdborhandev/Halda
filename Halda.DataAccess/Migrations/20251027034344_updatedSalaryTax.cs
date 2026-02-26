using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class updatedSalaryTax : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gender",
                table: "salarytaxconfiguration");

            migrationBuilder.AddColumn<string>(
                name: "genderid",
                table: "salarytaxconfiguration",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gendersid",
                table: "salarytaxconfiguration",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_salarytaxconfiguration_gendersid",
                table: "salarytaxconfiguration",
                column: "gendersid");

            migrationBuilder.AddForeignKey(
                name: "fk_salarytaxconfiguration_variabledata_gendersid",
                table: "salarytaxconfiguration",
                column: "gendersid",
                principalTable: "variabledata",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_salarytaxconfiguration_variabledata_gendersid",
                table: "salarytaxconfiguration");

            migrationBuilder.DropIndex(
                name: "ix_salarytaxconfiguration_gendersid",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "genderid",
                table: "salarytaxconfiguration");

            migrationBuilder.DropColumn(
                name: "gendersid",
                table: "salarytaxconfiguration");

            migrationBuilder.AddColumn<int>(
                name: "gender",
                table: "salarytaxconfiguration",
                type: "integer",
                nullable: true);
        }
    }
}
