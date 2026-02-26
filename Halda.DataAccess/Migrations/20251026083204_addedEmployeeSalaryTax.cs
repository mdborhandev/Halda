using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedEmployeeSalaryTax : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "employeesalarytax",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    salarytaxconfigurationid = table.Column<string>(type: "text", nullable: true),
                    salarytaxamount = table.Column<decimal>(type: "numeric", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    serial = table.Column<int>(type: "integer", nullable: true),
                    createdbyuserid = table.Column<string>(type: "text", nullable: true),
                    updatebyuserid = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: false),
                    datedeleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employeesalarytax", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeesalarytax_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeesalarytax_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeesalarytax_salarytaxconfiguration_salarytaxconfigura~",
                        column: x => x.salarytaxconfigurationid,
                        principalTable: "salarytaxconfiguration",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarytax_companyid",
                table: "employeesalarytax",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarytax_employeeid",
                table: "employeesalarytax",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarytax_salarytaxconfigurationid",
                table: "employeesalarytax",
                column: "salarytaxconfigurationid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employeesalarytax");
        }
    }
}
