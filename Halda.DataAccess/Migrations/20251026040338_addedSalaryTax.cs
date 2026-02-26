using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedSalaryTax : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "salarytaxconfiguration",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    salarytype = table.Column<int>(type: "integer", nullable: true),
                    includefestivalbonus = table.Column<bool>(type: "boolean", nullable: true),
                    includemintax = table.Column<bool>(type: "boolean", nullable: true),
                    mintaxamount = table.Column<decimal>(type: "numeric", nullable: true),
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
                    table.PrimaryKey("pk_salarytaxconfiguration", x => x.id);
                    table.ForeignKey(
                        name: "fk_salarytaxconfiguration_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_salarytaxconfiguration_companyid",
                table: "salarytaxconfiguration",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "salarytaxconfiguration");
        }
    }
}
