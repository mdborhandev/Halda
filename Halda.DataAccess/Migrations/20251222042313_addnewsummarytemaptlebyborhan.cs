using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addnewsummarytemaptlebyborhan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pmsquestionnairetemplates",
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
                    table.PrimaryKey("pk_pmsquestionnairetemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "pmsquestionnairetemplateassignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_pmsquestionnairetemplateassignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplateassignments_appraisalcycles_apprais~",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplateassignments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplateassignments_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplateassignments_designations_designatio~",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplateassignments_pmsquestionnairetemplat~",
                        column: x => x.templateid,
                        principalTable: "pmsquestionnairetemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pmsquestionnairetemplatequestions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: false),
                    questionid = table.Column<string>(type: "text", nullable: false),
                    displayorder = table.Column<int>(type: "integer", nullable: false),
                    ismandatory = table.Column<bool>(type: "boolean", nullable: false),
                    isemployee = table.Column<bool>(type: "boolean", nullable: false),
                    isviewer = table.Column<bool>(type: "boolean", nullable: false),
                    isfeedback = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_pmsquestionnairetemplatequestions", x => x.id);
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplatequestions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplatequestions_pmsquestionnairetemplates~",
                        column: x => x.templateid,
                        principalTable: "pmsquestionnairetemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_pmsquestionnairetemplatequestions_summaryquestions_question~",
                        column: x => x.questionid,
                        principalTable: "summaryquestions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplateassignments_appraisalcycleid",
                table: "pmsquestionnairetemplateassignments",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplateassignments_companyid",
                table: "pmsquestionnairetemplateassignments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplateassignments_departmentid",
                table: "pmsquestionnairetemplateassignments",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplateassignments_designationid",
                table: "pmsquestionnairetemplateassignments",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplateassignments_templateid",
                table: "pmsquestionnairetemplateassignments",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplatequestions_companyid",
                table: "pmsquestionnairetemplatequestions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplatequestions_questionid",
                table: "pmsquestionnairetemplatequestions",
                column: "questionid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplatequestions_templateid",
                table: "pmsquestionnairetemplatequestions",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_pmsquestionnairetemplates_companyid",
                table: "pmsquestionnairetemplates",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pmsquestionnairetemplateassignments");

            migrationBuilder.DropTable(
                name: "pmsquestionnairetemplatequestions");

            migrationBuilder.DropTable(
                name: "pmsquestionnairetemplates");
        }
    }
}
