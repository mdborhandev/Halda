using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddSalaryIncrementTemplatebyborhan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "salaryincrementconfigs");

            migrationBuilder.CreateTable(
                name: "salaryincrementtemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    isdefault = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_salaryincrementtemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryincrementtemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salaryincrementtemplateassignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salaryincrementtemplateassignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryincrementtemplateassignments_appraisalcycles_appraisa~",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryincrementtemplateassignments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryincrementtemplateassignments_salaryincrementtemplates~",
                        column: x => x.templateid,
                        principalTable: "salaryincrementtemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "salaryincrementtemplaterules",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: false),
                    minscore = table.Column<double>(type: "double precision", nullable: false),
                    maxscore = table.Column<double>(type: "double precision", nullable: false),
                    incrementtype = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<decimal>(type: "numeric", nullable: false),
                    displayorder = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salaryincrementtemplaterules", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryincrementtemplaterules_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryincrementtemplaterules_salaryincrementtemplates_templ~",
                        column: x => x.templateid,
                        principalTable: "salaryincrementtemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementtemplateassignments_appraisalcycleid",
                table: "salaryincrementtemplateassignments",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementtemplateassignments_companyid",
                table: "salaryincrementtemplateassignments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementtemplateassignments_templateid",
                table: "salaryincrementtemplateassignments",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementtemplaterules_companyid",
                table: "salaryincrementtemplaterules",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementtemplaterules_templateid",
                table: "salaryincrementtemplaterules",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryincrementtemplates_companyid",
                table: "salaryincrementtemplates",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "salaryincrementtemplateassignments");

            migrationBuilder.DropTable(
                name: "salaryincrementtemplaterules");

            migrationBuilder.DropTable(
                name: "salaryincrementtemplates");

            migrationBuilder.CreateTable(
                name: "salaryincrementconfigs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    createdbyuserid = table.Column<string>(type: "text", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    datedeleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    incrementtype = table.Column<string>(type: "text", nullable: false),
                    isdelete = table.Column<bool>(type: "boolean", nullable: false),
                    maxscore = table.Column<double>(type: "double precision", nullable: false),
                    minscore = table.Column<double>(type: "double precision", nullable: false),
                    serial = table.Column<int>(type: "integer", nullable: true),
                    updatebyuserid = table.Column<string>(type: "text", nullable: true),
                    value = table.Column<decimal>(type: "numeric", nullable: false)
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
    }
}
