using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class appraisalcycleempscorecolumnaddmigrationscommad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_employeeholidayallowances_employees_employeeid",
                table: "employeeholidayallowances");

            migrationBuilder.DropForeignKey(
                name: "fk_employeeholidayallowances_holidayallowancesetups_holidayset~",
                table: "employeeholidayallowances");

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "projectcontributors",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "productionrecords",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "kraemps",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "kpiemployees",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "goalemps",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "empskillperformances",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "year",
                table: "employeeholidayallowances",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "totalhours",
                table: "employeeholidayallowances",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "totaldays",
                table: "employeeholidayallowances",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "month",
                table: "employeeholidayallowances",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "holidaysetupid",
                table: "employeeholidayallowances",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<decimal>(
                name: "holidayallowanceamount",
                table: "employeeholidayallowances",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "employeeid",
                table: "employeeholidayallowances",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "employeedisciplines",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "employeecompetencies",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "attendancerecords",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "empscore",
                table: "appraisaldocumentmodules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_employeeholidayallowances_employees_employeeid",
                table: "employeeholidayallowances",
                column: "employeeid",
                principalTable: "employees",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_employeeholidayallowances_holidayallowancesetups_holidayset~",
                table: "employeeholidayallowances",
                column: "holidaysetupid",
                principalTable: "holidayallowancesetups",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_employeeholidayallowances_employees_employeeid",
                table: "employeeholidayallowances");

            migrationBuilder.DropForeignKey(
                name: "fk_employeeholidayallowances_holidayallowancesetups_holidayset~",
                table: "employeeholidayallowances");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "projectcontributors");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "productionrecords");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "kraemps");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "kpiemployees");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "goalemps");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "empskillperformances");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "employeedisciplines");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "employeecompetencies");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "attendancerecords");

            migrationBuilder.DropColumn(
                name: "empscore",
                table: "appraisaldocumentmodules");

            migrationBuilder.AlterColumn<string>(
                name: "year",
                table: "employeeholidayallowances",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "totalhours",
                table: "employeeholidayallowances",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "totaldays",
                table: "employeeholidayallowances",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "month",
                table: "employeeholidayallowances",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "holidaysetupid",
                table: "employeeholidayallowances",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "holidayallowanceamount",
                table: "employeeholidayallowances",
                type: "numeric",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "employeeid",
                table: "employeeholidayallowances",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_employeeholidayallowances_employees_employeeid",
                table: "employeeholidayallowances",
                column: "employeeid",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_employeeholidayallowances_holidayallowancesetups_holidayset~",
                table: "employeeholidayallowances",
                column: "holidaysetupid",
                principalTable: "holidayallowancesetups",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
