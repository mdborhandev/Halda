using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class comweekdaysmigrationoo1byborhan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.CreateTable(
                name: "comweekdays",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    sat = table.Column<int>(type: "integer", nullable: false),
                    sun = table.Column<int>(type: "integer", nullable: false),
                    mon = table.Column<int>(type: "integer", nullable: false),
                    tue = table.Column<int>(type: "integer", nullable: false),
                    wed = table.Column<int>(type: "integer", nullable: false),
                    thu = table.Column<int>(type: "integer", nullable: false),
                    fri = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_comweekdays", x => x.id);
                    table.ForeignKey(
                        name: "fk_comweekdays_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_comweekdays_companyid",
                table: "comweekdays",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "comweekdays");

           
        }
    }
}
