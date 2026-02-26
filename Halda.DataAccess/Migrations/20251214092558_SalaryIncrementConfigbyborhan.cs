using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SalaryIncrementConfigbyborhan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "salaryincrementconfigs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    minscore = table.Column<double>(type: "double precision", nullable: false),
                    maxscore = table.Column<double>(type: "double precision", nullable: false),
                    incrementtype = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<decimal>(type: "numeric", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salaryincrementconfigs", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryincrementconfigs_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryincrementconfigs_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementconfigs_appraisalcycleid",
                table: "salaryincrementconfigs",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementconfigs_companyid",
                table: "salaryincrementconfigs",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "salaryincrementconfigs");
        }
    }
}
