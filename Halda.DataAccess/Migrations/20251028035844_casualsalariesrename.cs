using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class casualsalariesrename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_companys_companyid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_departments_departmentid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_designations_designationid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_floors_floorid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_lines_lineid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_sections_sectionid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_shifts_shiftid",
                table: "casualsalary");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalary_subsections_subsectionid",
                table: "casualsalary");

            migrationBuilder.DropPrimaryKey(
                name: "pk_casualsalary",
                table: "casualsalary");

            migrationBuilder.RenameTable(
                name: "casualsalary",
                newName: "casualsalaries");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_subsectionid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_subsectionid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_shiftid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_shiftid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_sectionid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_sectionid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_lineid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_lineid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_floorid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_floorid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_designationid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_designationid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_departmentid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_departmentid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalary_companyid",
                table: "casualsalaries",
                newName: "ix_casualsalaries_companyid");

            migrationBuilder.AddPrimaryKey(
                name: "pk_casualsalaries",
                table: "casualsalaries",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_companys_companyid",
                table: "casualsalaries",
                column: "companyid",
                principalTable: "companys",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_departments_departmentid",
                table: "casualsalaries",
                column: "departmentid",
                principalTable: "departments",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_designations_designationid",
                table: "casualsalaries",
                column: "designationid",
                principalTable: "designations",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_floors_floorid",
                table: "casualsalaries",
                column: "floorid",
                principalTable: "floors",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_lines_lineid",
                table: "casualsalaries",
                column: "lineid",
                principalTable: "lines",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_sections_sectionid",
                table: "casualsalaries",
                column: "sectionid",
                principalTable: "sections",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_shifts_shiftid",
                table: "casualsalaries",
                column: "shiftid",
                principalTable: "shifts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalaries_subsections_subsectionid",
                table: "casualsalaries",
                column: "subsectionid",
                principalTable: "subsections",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_companys_companyid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_departments_departmentid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_designations_designationid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_floors_floorid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_lines_lineid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_sections_sectionid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_shifts_shiftid",
                table: "casualsalaries");

            migrationBuilder.DropForeignKey(
                name: "fk_casualsalaries_subsections_subsectionid",
                table: "casualsalaries");

            migrationBuilder.DropPrimaryKey(
                name: "pk_casualsalaries",
                table: "casualsalaries");

            migrationBuilder.RenameTable(
                name: "casualsalaries",
                newName: "casualsalary");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_subsectionid",
                table: "casualsalary",
                newName: "ix_casualsalary_subsectionid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_shiftid",
                table: "casualsalary",
                newName: "ix_casualsalary_shiftid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_sectionid",
                table: "casualsalary",
                newName: "ix_casualsalary_sectionid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_lineid",
                table: "casualsalary",
                newName: "ix_casualsalary_lineid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_floorid",
                table: "casualsalary",
                newName: "ix_casualsalary_floorid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_designationid",
                table: "casualsalary",
                newName: "ix_casualsalary_designationid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_departmentid",
                table: "casualsalary",
                newName: "ix_casualsalary_departmentid");

            migrationBuilder.RenameIndex(
                name: "ix_casualsalaries_companyid",
                table: "casualsalary",
                newName: "ix_casualsalary_companyid");

            migrationBuilder.AddPrimaryKey(
                name: "pk_casualsalary",
                table: "casualsalary",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_companys_companyid",
                table: "casualsalary",
                column: "companyid",
                principalTable: "companys",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_departments_departmentid",
                table: "casualsalary",
                column: "departmentid",
                principalTable: "departments",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_designations_designationid",
                table: "casualsalary",
                column: "designationid",
                principalTable: "designations",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_floors_floorid",
                table: "casualsalary",
                column: "floorid",
                principalTable: "floors",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_lines_lineid",
                table: "casualsalary",
                column: "lineid",
                principalTable: "lines",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_sections_sectionid",
                table: "casualsalary",
                column: "sectionid",
                principalTable: "sections",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_shifts_shiftid",
                table: "casualsalary",
                column: "shiftid",
                principalTable: "shifts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_casualsalary_subsections_subsectionid",
                table: "casualsalary",
                column: "subsectionid",
                principalTable: "subsections",
                principalColumn: "id");
        }
    }
}
