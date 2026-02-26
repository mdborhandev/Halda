using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class rptarchive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "reportarchives",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    reportid = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    groupid = table.Column<string>(type: "text", nullable: true),
                    customvaluearchive = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_reportarchives", x => x.id);
                    table.ForeignKey(
                        name: "fk_reportarchives_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_reportarchives_reportgroup_groupid",
                        column: x => x.groupid,
                        principalTable: "ReportGroup",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_reportarchives_companyid",
                table: "reportarchives",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reportarchives_groupid",
                table: "reportarchives",
                column: "groupid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reportarchives");
        }
    }
}
