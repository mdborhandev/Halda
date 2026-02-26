using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedEHATable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.CreateTable(
                name: "employeeholidayallowances",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    holidaysetupid = table.Column<string>(type: "text", nullable: false),
                    holidayallowanceamount = table.Column<decimal>(type: "numeric", nullable: false),
                    month = table.Column<string>(type: "text", nullable: false),
                    year = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_employeeholidayallowances", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeeholidayallowances_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeeholidayallowances_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeeholidayallowances_holidayallowancesetups_holidayset~",
                        column: x => x.holidaysetupid,
                        principalTable: "holidayallowancesetups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_employeeholidayallowances_companyid",
                table: "employeeholidayallowances",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeholidayallowances_employeeid",
                table: "employeeholidayallowances",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeholidayallowances_holidaysetupid",
                table: "employeeholidayallowances",
                column: "holidaysetupid");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.DropTable(
                name: "employeeholidayallowances");

         

           
        }
    }
}
