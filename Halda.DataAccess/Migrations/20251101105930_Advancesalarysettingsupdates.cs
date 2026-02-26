using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Advancesalarysettingsupdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "advancesalaries",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    workingdays = table.Column<int>(type: "integer", nullable: true),
                    paydays = table.Column<int>(type: "integer", nullable: true),
                    emptype = table.Column<string>(type: "text", nullable: true),
                    employeecode = table.Column<string>(type: "text", nullable: true),
                    companyname = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: false),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    sectionid = table.Column<string>(type: "text", nullable: true),
                    lineid = table.Column<string>(type: "text", nullable: true),
                    floorid = table.Column<string>(type: "text", nullable: true),
                    shiftid = table.Column<string>(type: "text", nullable: true),
                    subsectionid = table.Column<string>(type: "text", nullable: true),
                    @base = table.Column<double>(name: "base", type: "double precision", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    paysource = table.Column<string>(type: "text", nullable: true),
                    earn1 = table.Column<double>(type: "double precision", nullable: true),
                    earn2 = table.Column<double>(type: "double precision", nullable: true),
                    earn3 = table.Column<double>(type: "double precision", nullable: true),
                    earn4 = table.Column<double>(type: "double precision", nullable: true),
                    earn5 = table.Column<double>(type: "double precision", nullable: true),
                    earn6 = table.Column<double>(type: "double precision", nullable: true),
                    earn7 = table.Column<double>(type: "double precision", nullable: true),
                    earn8 = table.Column<double>(type: "double precision", nullable: true),
                    earn9 = table.Column<double>(type: "double precision", nullable: true),
                    earn10 = table.Column<double>(type: "double precision", nullable: true),
                    earn11 = table.Column<double>(type: "double precision", nullable: true),
                    earn12 = table.Column<double>(type: "double precision", nullable: true),
                    earn13 = table.Column<double>(type: "double precision", nullable: true),
                    earn14 = table.Column<double>(type: "double precision", nullable: true),
                    earn15 = table.Column<double>(type: "double precision", nullable: true),
                    earn16 = table.Column<double>(type: "double precision", nullable: true),
                    earn17 = table.Column<double>(type: "double precision", nullable: true),
                    earn18 = table.Column<double>(type: "double precision", nullable: true),
                    earn19 = table.Column<double>(type: "double precision", nullable: true),
                    earn20 = table.Column<double>(type: "double precision", nullable: true),
                    earn21 = table.Column<double>(type: "double precision", nullable: true),
                    earn22 = table.Column<double>(type: "double precision", nullable: true),
                    earn23 = table.Column<double>(type: "double precision", nullable: true),
                    earn24 = table.Column<double>(type: "double precision", nullable: true),
                    earn25 = table.Column<double>(type: "double precision", nullable: true),
                    maxearning = table.Column<double>(type: "double precision", nullable: true),
                    add1 = table.Column<double>(type: "double precision", nullable: true),
                    add2 = table.Column<double>(type: "double precision", nullable: true),
                    add3 = table.Column<double>(type: "double precision", nullable: true),
                    add4 = table.Column<double>(type: "double precision", nullable: true),
                    add5 = table.Column<double>(type: "double precision", nullable: true),
                    add6 = table.Column<double>(type: "double precision", nullable: true),
                    add7 = table.Column<double>(type: "double precision", nullable: true),
                    add8 = table.Column<double>(type: "double precision", nullable: true),
                    add9 = table.Column<double>(type: "double precision", nullable: true),
                    add10 = table.Column<double>(type: "double precision", nullable: true),
                    add11 = table.Column<double>(type: "double precision", nullable: true),
                    add12 = table.Column<double>(type: "double precision", nullable: true),
                    add13 = table.Column<double>(type: "double precision", nullable: true),
                    add14 = table.Column<double>(type: "double precision", nullable: true),
                    add15 = table.Column<double>(type: "double precision", nullable: true),
                    add16 = table.Column<double>(type: "double precision", nullable: true),
                    add17 = table.Column<double>(type: "double precision", nullable: true),
                    add18 = table.Column<double>(type: "double precision", nullable: true),
                    add19 = table.Column<double>(type: "double precision", nullable: true),
                    add20 = table.Column<double>(type: "double precision", nullable: true),
                    add21 = table.Column<double>(type: "double precision", nullable: true),
                    add22 = table.Column<double>(type: "double precision", nullable: true),
                    add23 = table.Column<double>(type: "double precision", nullable: true),
                    add24 = table.Column<double>(type: "double precision", nullable: true),
                    add25 = table.Column<double>(type: "double precision", nullable: true),
                    ded1 = table.Column<double>(type: "double precision", nullable: true),
                    ded2 = table.Column<double>(type: "double precision", nullable: true),
                    ded3 = table.Column<double>(type: "double precision", nullable: true),
                    ded4 = table.Column<double>(type: "double precision", nullable: true),
                    ded5 = table.Column<double>(type: "double precision", nullable: true),
                    ded6 = table.Column<double>(type: "double precision", nullable: true),
                    ded7 = table.Column<double>(type: "double precision", nullable: true),
                    ded8 = table.Column<double>(type: "double precision", nullable: true),
                    ded9 = table.Column<double>(type: "double precision", nullable: true),
                    ded10 = table.Column<double>(type: "double precision", nullable: true),
                    ded11 = table.Column<double>(type: "double precision", nullable: true),
                    ded12 = table.Column<double>(type: "double precision", nullable: true),
                    ded13 = table.Column<double>(type: "double precision", nullable: true),
                    ded14 = table.Column<double>(type: "double precision", nullable: true),
                    ded15 = table.Column<double>(type: "double precision", nullable: true),
                    ded16 = table.Column<double>(type: "double precision", nullable: true),
                    ded17 = table.Column<double>(type: "double precision", nullable: true),
                    ded18 = table.Column<double>(type: "double precision", nullable: true),
                    ded19 = table.Column<double>(type: "double precision", nullable: true),
                    ded20 = table.Column<double>(type: "double precision", nullable: true),
                    ded21 = table.Column<double>(type: "double precision", nullable: true),
                    ded22 = table.Column<double>(type: "double precision", nullable: true),
                    ded23 = table.Column<double>(type: "double precision", nullable: true),
                    ded24 = table.Column<double>(type: "double precision", nullable: true),
                    ded25 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd1 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd2 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd3 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd4 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd5 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd6 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd7 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd8 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd9 = table.Column<double>(type: "double precision", nullable: true),
                    allowadd10 = table.Column<double>(type: "double precision", nullable: true),
                    allowded1 = table.Column<double>(type: "double precision", nullable: true),
                    allowded2 = table.Column<double>(type: "double precision", nullable: true),
                    allowded3 = table.Column<double>(type: "double precision", nullable: true),
                    allowded4 = table.Column<double>(type: "double precision", nullable: true),
                    allowded5 = table.Column<double>(type: "double precision", nullable: true),
                    allowded6 = table.Column<double>(type: "double precision", nullable: true),
                    allowded7 = table.Column<double>(type: "double precision", nullable: true),
                    allowded8 = table.Column<double>(type: "double precision", nullable: true),
                    allowded9 = table.Column<double>(type: "double precision", nullable: true),
                    allowded10 = table.Column<double>(type: "double precision", nullable: true),
                    attn1 = table.Column<int>(type: "integer", nullable: true),
                    attn2 = table.Column<int>(type: "integer", nullable: true),
                    attn3 = table.Column<int>(type: "integer", nullable: true),
                    attn4 = table.Column<int>(type: "integer", nullable: true),
                    attn5 = table.Column<int>(type: "integer", nullable: true),
                    attn6 = table.Column<int>(type: "integer", nullable: true),
                    attn7 = table.Column<int>(type: "integer", nullable: true),
                    attn8 = table.Column<int>(type: "integer", nullable: true),
                    attn9 = table.Column<int>(type: "integer", nullable: true),
                    attn10 = table.Column<int>(type: "integer", nullable: true),
                    attn11 = table.Column<int>(type: "integer", nullable: true),
                    attn12 = table.Column<int>(type: "integer", nullable: true),
                    attn13 = table.Column<int>(type: "integer", nullable: true),
                    attn14 = table.Column<int>(type: "integer", nullable: true),
                    attn15 = table.Column<int>(type: "integer", nullable: true),
                    attncount1 = table.Column<double>(type: "double precision", nullable: true),
                    attncount2 = table.Column<double>(type: "double precision", nullable: true),
                    attncount3 = table.Column<double>(type: "double precision", nullable: true),
                    attncount4 = table.Column<double>(type: "double precision", nullable: true),
                    attncount5 = table.Column<double>(type: "double precision", nullable: true),
                    attncount6 = table.Column<double>(type: "double precision", nullable: true),
                    attncount7 = table.Column<double>(type: "double precision", nullable: true),
                    attncount8 = table.Column<double>(type: "double precision", nullable: true),
                    attncount9 = table.Column<double>(type: "double precision", nullable: true),
                    attncount10 = table.Column<double>(type: "double precision", nullable: true),
                    attncount11 = table.Column<double>(type: "double precision", nullable: true),
                    attncount12 = table.Column<double>(type: "double precision", nullable: true),
                    attncount13 = table.Column<double>(type: "double precision", nullable: true),
                    attncount14 = table.Column<double>(type: "double precision", nullable: true),
                    attncount15 = table.Column<double>(type: "double precision", nullable: true),
                    attncount16 = table.Column<double>(type: "double precision", nullable: true),
                    attncount17 = table.Column<double>(type: "double precision", nullable: true),
                    attncount18 = table.Column<double>(type: "double precision", nullable: true),
                    attncount19 = table.Column<double>(type: "double precision", nullable: true),
                    attncount20 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow1 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow2 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow3 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow4 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow5 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow6 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow7 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow8 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow9 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow10 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow11 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow12 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow13 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow14 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow15 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow16 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow17 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow18 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow19 = table.Column<double>(type: "double precision", nullable: true),
                    attnallow20 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd1 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd2 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd3 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd4 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd5 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd6 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd7 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd8 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd9 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowadd10 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded1 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded2 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded3 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded4 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded5 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded6 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded7 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded8 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded9 = table.Column<double>(type: "double precision", nullable: true),
                    attnallowded10 = table.Column<double>(type: "double precision", nullable: true),
                    payrollvalue = table.Column<double>(type: "double precision", nullable: true),
                    totalothours = table.Column<double>(type: "double precision", nullable: true),
                    otrate = table.Column<double>(type: "double precision", nullable: true),
                    totalotamount = table.Column<double>(type: "double precision", nullable: true),
                    attendancebonus = table.Column<double>(type: "double precision", nullable: true),
                    loan = table.Column<double>(type: "double precision", nullable: true),
                    absentdeduction = table.Column<double>(type: "double precision", nullable: true),
                    latededuction = table.Column<double>(type: "double precision", nullable: true),
                    totaladdition = table.Column<double>(type: "double precision", nullable: true),
                    totaldeduction = table.Column<double>(type: "double precision", nullable: true),
                    netpayable = table.Column<double>(type: "double precision", nullable: true),
                    present = table.Column<int>(type: "integer", nullable: true),
                    absent = table.Column<int>(type: "integer", nullable: true),
                    late = table.Column<int>(type: "integer", nullable: true),
                    bankprc = table.Column<double>(type: "double precision", nullable: true),
                    cashprc = table.Column<double>(type: "double precision", nullable: true),
                    bankpay = table.Column<double>(type: "double precision", nullable: true),
                    cashpay = table.Column<double>(type: "double precision", nullable: true),
                    paymode = table.Column<string>(type: "text", nullable: true),
                    dday = table.Column<double>(type: "double precision", nullable: true),
                    empstatus = table.Column<string>(type: "text", nullable: true),
                    deductionbasedon = table.Column<string>(type: "text", nullable: true),
                    isvisible = table.Column<bool>(type: "boolean", nullable: true),
                    advancetype = table.Column<string>(type: "text", nullable: true),
                    advancebasis = table.Column<string>(type: "text", nullable: true),
                    advancepercentage = table.Column<double>(type: "double precision", nullable: true),
                    advancefixedamount = table.Column<double>(type: "double precision", nullable: true),
                    advanceamount = table.Column<double>(type: "double precision", nullable: true),
                    maxinstallments = table.Column<int>(type: "integer", nullable: true),
                    installmentno = table.Column<int>(type: "integer", nullable: true),
                    processedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    paymentdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_advancesalaries", x => x.id);
                    table.ForeignKey(
                        name: "fk_advancesalaries_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_floors_floorid",
                        column: x => x.floorid,
                        principalTable: "floors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_lines_lineid",
                        column: x => x.lineid,
                        principalTable: "lines",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_shifts_shiftid",
                        column: x => x.shiftid,
                        principalTable: "shifts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_advancesalaries_subsections_subsectionid",
                        column: x => x.subsectionid,
                        principalTable: "subsections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "advancesalarysettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    advancetype = table.Column<string>(type: "text", nullable: false),
                    advancebasis = table.Column<string>(type: "text", nullable: false),
                    percentage = table.Column<double>(type: "double precision", nullable: true),
                    fixedamount = table.Column<double>(type: "double precision", nullable: true),
                    maxinstallments = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_advancesalarysettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_advancesalarysettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_companyid",
                table: "advancesalaries",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_departmentid",
                table: "advancesalaries",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_designationid",
                table: "advancesalaries",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_floorid",
                table: "advancesalaries",
                column: "floorid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_lineid",
                table: "advancesalaries",
                column: "lineid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_sectionid",
                table: "advancesalaries",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_shiftid",
                table: "advancesalaries",
                column: "shiftid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalaries_subsectionid",
                table: "advancesalaries",
                column: "subsectionid");

            migrationBuilder.CreateIndex(
                name: "ix_advancesalarysettings_companyid",
                table: "advancesalarysettings",
                column: "companyid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "advancesalaries");

            migrationBuilder.DropTable(
                name: "advancesalarysettings");
        }
    }
}
