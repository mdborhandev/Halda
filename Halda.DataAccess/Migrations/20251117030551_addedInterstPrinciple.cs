using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedInterstPrinciple : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<double>(
                name: "interest",
                table: "loaninstallments",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "principle",
                table: "loaninstallments",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "interest",
                table: "loaninstallments");

            migrationBuilder.DropColumn(
                name: "principle",
                table: "loaninstallments");
        }
    }
}
