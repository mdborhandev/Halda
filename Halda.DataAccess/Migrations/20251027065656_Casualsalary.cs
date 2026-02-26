using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Casualsalary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.CreateTable(
                name: "casualsalarysettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    excludednames = table.Column<string>(type: "text", nullable: false),
                    excludedcolumns = table.Column<string>(type: "text", nullable: false),
                    salarytype = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_casualsalarysettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_casualsalarysettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            
            migrationBuilder.CreateIndex(
                name: "ix_casualsalarysettings_companyid",
                table: "casualsalarysettings",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.DropTable(
                name: "casualsalarysettings");
        }
    }
}
