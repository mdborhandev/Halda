using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Needtoprocesstbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "needtoprocess",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    dtdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    flag = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    flagid = table.Column<int>(type: "integer", nullable: false),
                    isprocessed = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_needtoprocess", x => x.id);
                    table.ForeignKey(
                        name: "fk_needtoprocess_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_needtoprocess_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_needtoprocess_companyid",
                table: "needtoprocess",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_needtoprocess_empid",
                table: "needtoprocess",
                column: "empid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "needtoprocess");
        }
    }
}
