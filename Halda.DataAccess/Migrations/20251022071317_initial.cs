using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Halda.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "countries",
                columns: table => new
                {
                    countryid = table.Column<string>(type: "text", nullable: false),
                    countrycode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    dialcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    countryname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    countryshortname = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cultureinfo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    currencyname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    currencysymbol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    currencyshortname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    flagclass = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    serial = table.Column<int>(type: "integer", nullable: true),
                    id = table.Column<string>(type: "text", nullable: false),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_countries", x => x.countryid);
                });

            migrationBuilder.CreateTable(
                name: "doctype",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    doctype = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    slno = table.Column<int>(type: "integer", nullable: false),
                    docfor = table.Column<string>(type: "text", nullable: true),
                    doctypevalue = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_doctype", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dyvariable",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    variablename = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    variablevalue = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    variablefor = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    classname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    icons = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    order = table.Column<int>(type: "integer", nullable: false),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dyvariable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixedcomponents",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    componentname = table.Column<string>(type: "text", nullable: true),
                    componenttype = table.Column<string>(type: "text", nullable: true),
                    settlementprocesstype = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fixedcomponents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "salarycolumns",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    colname = table.Column<string>(type: "text", nullable: false),
                    componenttype = table.Column<int>(type: "integer", nullable: true),
                    isused = table.Column<bool>(type: "boolean", nullable: false),
                    isallowance = table.Column<bool>(type: "boolean", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_salarycolumns", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "variabledata",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    value1 = table.Column<string>(type: "text", nullable: false),
                    value2 = table.Column<string>(type: "text", nullable: false),
                    value3 = table.Column<string>(type: "text", nullable: false),
                    value4 = table.Column<string>(type: "text", nullable: false),
                    value5 = table.Column<string>(type: "text", nullable: false),
                    value6 = table.Column<string>(type: "text", nullable: false),
                    value7 = table.Column<string>(type: "text", nullable: false),
                    value8 = table.Column<string>(type: "text", nullable: false),
                    localname = table.Column<string>(type: "text", nullable: true),
                    order = table.Column<int>(type: "integer", nullable: false),
                    countryid = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_variabledata", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "companys",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    companysecretcode = table.Column<string>(type: "text", nullable: true),
                    appkey = table.Column<string>(type: "text", nullable: true),
                    companycode = table.Column<string>(type: "text", nullable: true),
                    companyname = table.Column<string>(type: "text", nullable: true),
                    companynamebangla = table.Column<string>(type: "text", nullable: true),
                    companyshortname = table.Column<string>(type: "text", nullable: true),
                    primaryaddress = table.Column<string>(type: "text", nullable: true),
                    companyaddressbangla = table.Column<string>(type: "text", nullable: true),
                    secoundaryaddress = table.Column<string>(type: "text", nullable: true),
                    comphone = table.Column<string>(type: "text", nullable: true),
                    comphone2 = table.Column<string>(type: "text", nullable: true),
                    comfax = table.Column<string>(type: "text", nullable: true),
                    comemail = table.Column<string>(type: "text", nullable: true),
                    comweb = table.Column<string>(type: "text", nullable: true),
                    basecomid = table.Column<string>(type: "text", nullable: true),
                    countryid = table.Column<string>(type: "text", nullable: true),
                    decimalfield = table.Column<int>(type: "integer", nullable: true),
                    contperson = table.Column<string>(type: "text", nullable: true),
                    contdesig = table.Column<string>(type: "text", nullable: true),
                    rawdays = table.Column<string>(type: "text", nullable: true),
                    businesstype = table.Column<string>(type: "text", nullable: true),
                    vouchernocreated = table.Column<string>(type: "text", nullable: true),
                    isshowcurrencysymbol = table.Column<bool>(type: "boolean", nullable: true),
                    isinactive = table.Column<bool>(type: "boolean", nullable: true),
                    isgroup = table.Column<bool>(type: "boolean", nullable: true),
                    isdoller = table.Column<bool>(type: "boolean", nullable: true),
                    isbarcode = table.Column<bool>(type: "boolean", nullable: true),
                    isproduct = table.Column<bool>(type: "boolean", nullable: true),
                    iscorporate = table.Column<bool>(type: "boolean", nullable: true),
                    isposprint = table.Column<bool>(type: "boolean", nullable: true),
                    isservice = table.Column<bool>(type: "boolean", nullable: true),
                    isolddue = table.Column<bool>(type: "boolean", nullable: true),
                    isshortcutsale = table.Column<bool>(type: "boolean", nullable: true),
                    isrestaurantsale = table.Column<bool>(type: "boolean", nullable: true),
                    istouch = table.Column<bool>(type: "boolean", nullable: true),
                    isshoesale = table.Column<bool>(type: "boolean", nullable: true),
                    isimeisale = table.Column<bool>(type: "boolean", nullable: true),
                    ismultiplewh = table.Column<bool>(type: "boolean", nullable: true),
                    ismulticurrency = table.Column<bool>(type: "boolean", nullable: true),
                    ismultidebitcredit = table.Column<bool>(type: "boolean", nullable: true),
                    isvoucherdistributionentry = table.Column<bool>(type: "boolean", nullable: true),
                    ischequedetails = table.Column<bool>(type: "boolean", nullable: true),
                    comimageheader = table.Column<byte[]>(type: "bytea", nullable: true),
                    headerimagepath = table.Column<string>(type: "text", nullable: true),
                    headerfileextension = table.Column<string>(type: "text", nullable: true),
                    comlogo = table.Column<byte[]>(type: "bytea", nullable: true),
                    logoimagepath = table.Column<string>(type: "text", nullable: true),
                    logofileextension = table.Column<string>(type: "text", nullable: true),
                    comsign = table.Column<byte[]>(type: "bytea", nullable: true),
                    signimagepath = table.Column<string>(type: "text", nullable: true),
                    signfileextension = table.Column<string>(type: "text", nullable: true),
                    addvertise = table.Column<string>(type: "text", nullable: true),
                    employeesize = table.Column<string>(type: "text", nullable: true),
                    companytype = table.Column<string>(type: "text", nullable: true),
                    probationmonth = table.Column<string>(type: "text", nullable: true),
                    isepz = table.Column<bool>(type: "boolean", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_companys", x => x.id);
                    table.ForeignKey(
                        name: "fk_companys_countries_countryid",
                        column: x => x.countryid,
                        principalTable: "countries",
                        principalColumn: "countryid");
                });

            migrationBuilder.CreateTable(
                name: "states",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    stateid = table.Column<string>(type: "text", nullable: false),
                    statecode = table.Column<string>(type: "text", nullable: false),
                    countryid = table.Column<string>(type: "text", nullable: false),
                    statename = table.Column<string>(type: "text", nullable: false),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_states", x => x.id);
                    table.ForeignKey(
                        name: "fk_states_countries_countryid",
                        column: x => x.countryid,
                        principalTable: "countries",
                        principalColumn: "countryid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "absentdeductions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empstatus = table.Column<string>(type: "text", nullable: true),
                    deductionbasedon = table.Column<string>(type: "text", nullable: true),
                    deductionbasedoncolumn = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_absentdeductions", x => x.id);
                    table.ForeignKey(
                        name: "fk_absentdeductions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "allowancevariables",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    shortname = table.Column<string>(type: "text", nullable: false),
                    atype = table.Column<int>(type: "integer", nullable: true),
                    basedon = table.Column<int>(type: "integer", nullable: true),
                    columnname = table.Column<string>(type: "text", nullable: true),
                    intime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    outtime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    isexcludeholiday = table.Column<bool>(type: "boolean", nullable: true),
                    isexcludeweeklyoff = table.Column<bool>(type: "boolean", nullable: true),
                    isrequiredoutpunch = table.Column<bool>(type: "boolean", nullable: true),
                    isexcludeleave = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_allowancevariables", x => x.id);
                    table.ForeignKey(
                        name: "fk_allowancevariables_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalcycles",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    cyclename = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    startperiod = table.Column<DateOnly>(type: "date", nullable: true),
                    endperiod = table.Column<DateOnly>(type: "date", nullable: true),
                    reviewstartdate = table.Column<DateOnly>(type: "date", nullable: true),
                    reviewenddate = table.Column<DateOnly>(type: "date", nullable: true),
                    noticedate = table.Column<DateOnly>(type: "date", nullable: true),
                    document = table.Column<string>(type: "text", nullable: true),
                    ishitsalary = table.Column<bool>(type: "boolean", nullable: false),
                    hittype = table.Column<string>(type: "text", nullable: true),
                    hitamount = table.Column<decimal>(type: "numeric", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    isselfreviewers = table.Column<bool>(type: "boolean", nullable: true),
                    cyclecode = table.Column<string>(type: "text", nullable: true),
                    visibilitystartdate = table.Column<DateOnly>(type: "date", nullable: true),
                    visibilityenddate = table.Column<DateOnly>(type: "date", nullable: true),
                    closedon = table.Column<DateOnly>(type: "date", nullable: true),
                    closedby = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_appraisalcycles", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalcycles_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalemployeemodulescores",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    modulename = table.Column<int>(type: "integer", nullable: false),
                    averagescore = table.Column<double>(type: "double precision", nullable: true),
                    totalweightage = table.Column<decimal>(type: "numeric", nullable: true),
                    reviewerempid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_appraisalemployeemodulescores", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalemployeemodulescores_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalemployeescores",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    overallaveragescore = table.Column<double>(type: "double precision", nullable: true),
                    datecalculated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_appraisalemployeescores", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalemployeescores_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "approvaldatas",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    approvaltype = table.Column<string>(type: "text", nullable: true),
                    approvaerid = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    tblvalueid = table.Column<string>(type: "text", nullable: true),
                    levelorder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_approvaldatas", x => x.id);
                    table.ForeignKey(
                        name: "fk_approvaldatas_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "assessments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    guid = table.Column<string>(type: "text", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    material_id = table.Column<string>(type: "text", nullable: false),
                    module_id = table.Column<string>(type: "text", nullable: false),
                    question_type = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    option_1 = table.Column<string>(type: "text", nullable: false),
                    option_2 = table.Column<string>(type: "text", nullable: false),
                    option_3 = table.Column<string>(type: "text", nullable: false),
                    option_4 = table.Column<string>(type: "text", nullable: false),
                    correct_ans = table.Column<string>(type: "text", nullable: false),
                    question_image = table.Column<string>(type: "text", nullable: false),
                    answer_image_1 = table.Column<string>(type: "text", nullable: false),
                    answer_image_2 = table.Column<string>(type: "text", nullable: false),
                    answer_image_3 = table.Column<string>(type: "text", nullable: false),
                    answer_image_4 = table.Column<string>(type: "text", nullable: false),
                    point = table.Column<int>(type: "integer", nullable: false),
                    pass_mark = table.Column<int>(type: "integer", nullable: false),
                    time = table.Column<int>(type: "integer", nullable: false),
                    question_serial = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_assessments", x => x.id);
                    table.ForeignKey(
                        name: "fk_assessments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "attendanceandleavesetups",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    iselallowed = table.Column<bool>(type: "boolean", nullable: false),
                    countactivedays = table.Column<bool>(type: "boolean", nullable: false),
                    eligibility = table.Column<string>(type: "text", nullable: true),
                    customeldate = table.Column<int>(type: "integer", nullable: true),
                    elemployeetype = table.Column<string>(type: "text", nullable: true),
                    eltimeframe = table.Column<int>(type: "integer", nullable: true),
                    ismlallowed = table.Column<bool>(type: "boolean", nullable: false),
                    mltimeframe = table.Column<int>(type: "integer", nullable: true),
                    ispaid = table.Column<bool>(type: "boolean", nullable: true),
                    isfestivebonusallowed = table.Column<bool>(type: "boolean", nullable: true),
                    isholidaysexcluded = table.Column<bool>(type: "boolean", nullable: false),
                    isoffdaysexcluded = table.Column<bool>(type: "boolean", nullable: false),
                    absentbeforeafter = table.Column<bool>(type: "boolean", nullable: false),
                    continuouslatedays = table.Column<int>(type: "integer", nullable: false),
                    continuousabsentdays = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_attendanceandleavesetups", x => x.id);
                    table.ForeignKey(
                        name: "fk_attendanceandleavesetups_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "attendancebonussettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    condition1 = table.Column<string>(type: "text", nullable: false),
                    condition2 = table.Column<string>(type: "text", nullable: true),
                    condition3 = table.Column<string>(type: "text", nullable: true),
                    condition4 = table.Column<string>(type: "text", nullable: true),
                    condition5 = table.Column<string>(type: "text", nullable: true),
                    conditioncolumn = table.Column<string>(type: "text", nullable: true),
                    bonusamount = table.Column<double>(type: "double precision", nullable: false),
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
                    table.PrimaryKey("pk_attendancebonussettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_attendancebonussettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "banks",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    bankname = table.Column<string>(type: "text", nullable: false),
                    bankcode = table.Column<string>(type: "text", nullable: true),
                    bankaddress = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_banks", x => x.id);
                    table.ForeignKey(
                        name: "fk_banks_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "busstops",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    busstopname = table.Column<string>(type: "text", nullable: true),
                    rate = table.Column<string>(type: "text", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    isinactive = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_busstops", x => x.id);
                    table.ForeignKey(
                        name: "fk_busstops_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "buyerotsettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    excludednames = table.Column<string>(type: "text", nullable: true),
                    excludedcolumns = table.Column<string>(type: "text", nullable: true),
                    othours = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_buyerotsettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_buyerotsettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "columnfilter",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    listname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    keyvalue = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_columnfilter", x => x.id);
                    table.ForeignKey(
                        name: "fk_columnfilter_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "course",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    designation_id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    main_description = table.Column<string>(type: "text", nullable: false),
                    completed = table.Column<int>(type: "integer", nullable: false),
                    course_type = table.Column<string>(type: "text", nullable: false),
                    fee = table.Column<decimal>(type: "numeric", nullable: false),
                    currency = table.Column<string>(type: "text", nullable: false),
                    number_of_module = table.Column<int>(type: "integer", nullable: false),
                    rating = table.Column<decimal>(type: "numeric", nullable: false),
                    number_of_review = table.Column<int>(type: "integer", nullable: false),
                    number_of_assessment = table.Column<int>(type: "integer", nullable: false),
                    duration = table.Column<float>(type: "real", nullable: false),
                    duration_unit = table.Column<string>(type: "text", nullable: false),
                    about = table.Column<string>(type: "text", nullable: false),
                    assessment = table.Column<string>(type: "text", nullable: false),
                    course_outline = table.Column<string>(type: "text", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: false),
                    platform_type = table.Column<string>(type: "text", nullable: false),
                    resource = table.Column<string>(type: "text", nullable: false),
                    orgname = table.Column<string>(type: "text", nullable: false),
                    link = table.Column<string>(type: "text", nullable: false),
                    course_image = table.Column<string>(type: "text", nullable: false),
                    requested = table.Column<bool>(type: "boolean", nullable: false),
                    certificate = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_course", x => x.id);
                    table.ForeignKey(
                        name: "fk_course_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "courseinstructors",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    instructor_id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    profilelink = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_courseinstructors", x => x.id);
                    table.ForeignKey(
                        name: "fk_courseinstructors_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "coursematerials",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    i_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    material_type = table.Column<string>(type: "text", nullable: false),
                    module_id = table.Column<string>(type: "text", nullable: false),
                    material_duration_in_minute = table.Column<int>(type: "integer", nullable: false),
                    video_link = table.Column<string>(type: "text", nullable: false),
                    file = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_coursematerials", x => x.id);
                    table.ForeignKey(
                        name: "fk_coursematerials_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "coursemodule",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    serial = table.Column<int>(type: "integer", nullable: false),
                    duration = table.Column<int>(type: "integer", nullable: false),
                    number_of_video = table.Column<int>(type: "integer", nullable: false),
                    number_of_reading = table.Column<int>(type: "integer", nullable: false),
                    number_of_quizze = table.Column<int>(type: "integer", nullable: false),
                    number_of_assignment = table.Column<int>(type: "integer", nullable: false),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    createdbyuserid = table.Column<string>(type: "text", nullable: true),
                    updatebyuserid = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: false),
                    datedeleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_coursemodule", x => x.id);
                    table.ForeignKey(
                        name: "fk_coursemodule_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dashboardlayoutorder",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    dashid = table.Column<string>(type: "text", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_dashboardlayoutorder", x => x.id);
                    table.ForeignKey(
                        name: "fk_dashboardlayoutorder_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    deptname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    deptcode = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    order = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    depthodid = table.Column<string>(type: "text", nullable: true),
                    parentdepartmentid = table.Column<string>(type: "text", nullable: true),
                    isroot = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_departments", x => x.id);
                    table.ForeignKey(
                        name: "fk_departments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "districts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    localname = table.Column<string>(type: "text", nullable: true),
                    shortname = table.Column<string>(type: "text", nullable: true),
                    order = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_districts", x => x.id);
                    table.ForeignKey(
                        name: "fk_districts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "docprefix",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    doctypeid = table.Column<string>(type: "text", nullable: false),
                    docprefix = table.Column<string>(type: "text", nullable: true),
                    lastdocno = table.Column<int>(type: "integer", nullable: false),
                    firstdocno = table.Column<int>(type: "integer", nullable: false),
                    yearsuffix = table.Column<bool>(type: "boolean", nullable: false),
                    monthsuffix = table.Column<bool>(type: "boolean", nullable: false),
                    datesuffix = table.Column<bool>(type: "boolean", nullable: false),
                    lastgeneratedcode = table.Column<string>(type: "text", nullable: true),
                    format = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_docprefix", x => x.id);
                    table.ForeignKey(
                        name: "fk_docprefix_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_docprefix_doctype_doctypeid",
                        column: x => x.doctypeid,
                        principalTable: "doctype",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dydashboard",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    charttype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    charttitle = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    grouptitle = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    groupby = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    groupfiltervalue = table.Column<string>(type: "text", nullable: true),
                    additionalfiltertitle = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    additionalfilter = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    additionalfiltervalue = table.Column<string>(type: "text", nullable: true),
                    timepriod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    timepriodvalue = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stockcaption = table.Column<string>(type: "text", nullable: true),
                    captionvalue = table.Column<int>(type: "integer", nullable: true),
                    ispublic = table.Column<bool>(type: "boolean", nullable: true),
                    oder = table.Column<int>(type: "integer", nullable: false),
                    isvisible = table.Column<bool>(type: "boolean", nullable: false),
                    issystem = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_dydashboard", x => x.id);
                    table.ForeignKey(
                        name: "fk_dydashboard_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "earnedleavesettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    eldivisor = table.Column<int>(type: "integer", nullable: false),
                    carryforwardunusedel = table.Column<bool>(type: "boolean", nullable: false),
                    multiplierenabled = table.Column<bool>(type: "boolean", nullable: false),
                    multiplierfactor = table.Column<int>(type: "integer", nullable: true),
                    multiplierserviceyears = table.Column<int>(type: "integer", nullable: true),
                    paymentpolicy = table.Column<string>(type: "text", nullable: false),
                    customsplitpercentage = table.Column<decimal>(type: "numeric", nullable: true),
                    processingmode = table.Column<bool>(type: "boolean", nullable: false),
                    attendancestatuses = table.Column<string>(type: "text", nullable: false),
                    daterange = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_earnedleavesettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_earnedleavesettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "emailconfigs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    senderaddress = table.Column<string>(type: "text", nullable: false),
                    senderdisplayname = table.Column<string>(type: "text", nullable: false),
                    username = table.Column<string>(type: "text", nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    host = table.Column<string>(type: "text", nullable: false),
                    port = table.Column<int>(type: "integer", nullable: false),
                    enablessl = table.Column<bool>(type: "boolean", nullable: false),
                    usedefaultcredentials = table.Column<bool>(type: "boolean", nullable: false),
                    isbodyhtml = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_emailconfigs", x => x.id);
                    table.ForeignKey(
                        name: "fk_emailconfigs_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "emp_sal_calculations",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    @base = table.Column<double>(name: "base", type: "double precision", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_emp_sal_calculations", x => x.id);
                    table.ForeignKey(
                        name: "fk_emp_sal_calculations_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empexpenses",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    title = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    amount = table.Column<string>(type: "text", nullable: true),
                    imagepath = table.Column<string>(type: "text", nullable: true),
                    isapproval = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_empexpenses", x => x.id);
                    table.ForeignKey(
                        name: "fk_empexpenses_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empleavebalances_dev",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    leavetypeid = table.Column<string>(type: "text", nullable: false),
                    available = table.Column<double>(type: "double precision", nullable: false),
                    used = table.Column<double>(type: "double precision", nullable: false),
                    balance = table.Column<double>(type: "double precision", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    ismanualentry = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_empleavebalances_dev", x => x.id);
                    table.ForeignKey(
                        name: "fk_empleavebalances_dev_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeecourse",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    employee_id = table.Column<string>(type: "text", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    progress = table.Column<decimal>(type: "numeric", nullable: false),
                    certificate_file = table.Column<string>(type: "text", nullable: false),
                    final_assessment_result = table.Column<float>(type: "real", nullable: false),
                    rating = table.Column<decimal>(type: "numeric", nullable: false),
                    review = table.Column<string>(type: "text", nullable: false),
                    profile_link = table.Column<string>(type: "text", nullable: false),
                    completion_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    request_status = table.Column<string>(type: "text", nullable: false),
                    remark = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    qrpath = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_employeecourse", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeecourse_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeecoursematerials",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    employee_id = table.Column<string>(type: "text", nullable: false),
                    material_id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    grade = table.Column<float>(type: "real", nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false),
                    reviews = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_employeecoursematerials", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeecoursematerials_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeecoursemodules",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employee_id = table.Column<string>(type: "text", nullable: false),
                    course_module_id = table.Column<string>(type: "text", nullable: false),
                    progress = table.Column<decimal>(type: "numeric", nullable: false),
                    certificate_file = table.Column<string>(type: "text", nullable: false),
                    final_assessment_result = table.Column<float>(type: "real", nullable: false),
                    rating = table.Column<decimal>(type: "numeric", nullable: false),
                    review = table.Column<string>(type: "text", nullable: false),
                    profile_link = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_employeecoursemodules", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeecoursemodules_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empskills",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    skillname = table.Column<string>(type: "text", nullable: true),
                    shortname = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empskills", x => x.id);
                    table.ForeignKey(
                        name: "fk_empskills_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "expertreview",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employee_id = table.Column<string>(type: "text", nullable: false),
                    rating = table.Column<float>(type: "real", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    reviewtext = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_expertreview", x => x.id);
                    table.ForeignKey(
                        name: "fk_expertreview_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "faq",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    answer = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_faq", x => x.id);
                    table.ForeignKey(
                        name: "fk_faq_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "fiscaldays",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    startday = table.Column<int>(type: "integer", nullable: false),
                    endday = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_fiscaldays", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiscaldays_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "fiscalmonths",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    startmonth = table.Column<string>(type: "text", nullable: true),
                    endmonth = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_fiscalmonths", x => x.id);
                    table.ForeignKey(
                        name: "fk_fiscalmonths_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "floors",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    floorname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    floorcode = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    order = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_floors", x => x.id);
                    table.ForeignKey(
                        name: "fk_floors_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "forecastings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    batchid = table.Column<string>(type: "text", nullable: false),
                    deptid = table.Column<string>(type: "text", nullable: false),
                    desgid = table.Column<string>(type: "text", nullable: false),
                    growth = table.Column<int>(type: "integer", nullable: false),
                    fiscalyear = table.Column<string>(type: "text", nullable: false),
                    frequency = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    dept_type = table.Column<string>(type: "text", nullable: false),
                    chart_type = table.Column<string>(type: "text", nullable: false),
                    currentmanpower = table.Column<int>(type: "integer", nullable: false),
                    currentsalary = table.Column<double>(type: "double precision", nullable: false),
                    forecastedmanpower = table.Column<int>(type: "integer", nullable: false),
                    forecastedsalary = table.Column<double>(type: "double precision", nullable: false),
                    minimumsalary = table.Column<double>(type: "double precision", nullable: true),
                    maximumsalary = table.Column<double>(type: "double precision", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    approved_by = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_forecastings", x => x.id);
                    table.ForeignKey(
                        name: "fk_forecastings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "formlabels",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    formname = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_formlabels", x => x.id);
                    table.ForeignKey(
                        name: "fk_formlabels_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "grades",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    gradename = table.Column<string>(type: "text", nullable: false),
                    localname = table.Column<string>(type: "text", nullable: true),
                    minimumgs = table.Column<int>(type: "integer", nullable: true),
                    totalmanpower = table.Column<int>(type: "integer", nullable: true),
                    salaryrange = table.Column<string>(type: "text", nullable: true),
                    order = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_grades", x => x.id);
                    table.ForeignKey(
                        name: "fk_grades_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "helplinks",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    pagename = table.Column<string>(type: "text", nullable: true),
                    pagelink = table.Column<string>(type: "text", nullable: true),
                    pageinfo = table.Column<string>(type: "text", nullable: true),
                    pagekey = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    pageurl = table.Column<string>(type: "text", nullable: true),
                    videourl = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_helplinks", x => x.id);
                    table.ForeignKey(
                        name: "fk_helplinks_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "hiringbudgettemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    designation = table.Column<string>(type: "text", nullable: false),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    totalbudget = table.Column<decimal>(type: "numeric", nullable: false),
                    totaldurationhours = table.Column<decimal>(type: "numeric", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_hiringbudgettemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_hiringbudgettemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "holidayallowancesetups",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    withsalary = table.Column<bool>(type: "boolean", nullable: false),
                    holidayallowanceperiod = table.Column<int>(type: "integer", nullable: true),
                    holidayallowancetype = table.Column<int>(type: "integer", nullable: false),
                    employeetypeid = table.Column<string>(type: "text", nullable: false),
                    holidayallowanceday = table.Column<int>(type: "integer", nullable: false),
                    salarytype = table.Column<int>(type: "integer", nullable: true),
                    rate = table.Column<decimal>(type: "numeric", nullable: true),
                    minsalary = table.Column<decimal>(type: "numeric", nullable: true),
                    maxsalary = table.Column<decimal>(type: "numeric", nullable: true),
                    percentage = table.Column<decimal>(type: "numeric", nullable: true),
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
                    table.PrimaryKey("pk_holidayallowancesetups", x => x.id);
                    table.ForeignKey(
                        name: "fk_holidayallowancesetups_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "holidays",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    holidaysname = table.Column<string>(type: "text", nullable: false),
                    fromdate = table.Column<DateOnly>(type: "date", nullable: false),
                    todate = table.Column<DateOnly>(type: "date", nullable: false),
                    day = table.Column<int>(type: "integer", nullable: false),
                    holidaytype = table.Column<string>(type: "text", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_holidays", x => x.id);
                    table.ForeignKey(
                        name: "fk_holidays_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "kpimasters",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_kpimasters", x => x.id);
                    table.ForeignKey(
                        name: "fk_kpimasters_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "kramasters",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_kramasters", x => x.id);
                    table.ForeignKey(
                        name: "fk_kramasters_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "latedeductions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    islatededuct = table.Column<bool>(type: "boolean", nullable: true),
                    latecountasabsent = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_latedeductions", x => x.id);
                    table.ForeignKey(
                        name: "fk_latedeductions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "leaves",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    leavename = table.Column<string>(type: "text", nullable: false),
                    employeetype = table.Column<string>(type: "text", nullable: false),
                    employeestatus = table.Column<string>(type: "text", nullable: true),
                    displayname = table.Column<string>(type: "text", nullable: false),
                    definition = table.Column<string>(type: "text", nullable: false),
                    color = table.Column<string>(type: "text", nullable: false),
                    leaveperperiod = table.Column<int>(type: "integer", nullable: false),
                    employeepreapply = table.Column<bool>(type: "boolean", nullable: false),
                    maximumday = table.Column<int>(type: "integer", nullable: false),
                    futureadjustable = table.Column<bool>(type: "boolean", nullable: false),
                    percentageleavecarriedforward = table.Column<float>(type: "real", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    eligibleafterconfirmation = table.Column<bool>(type: "boolean", nullable: false),
                    daysforeligibility = table.Column<int>(type: "integer", nullable: true),
                    adminassigntoemployee = table.Column<bool>(type: "boolean", nullable: false),
                    gender = table.Column<string>(type: "text", nullable: false),
                    hasseparatepayment = table.Column<bool>(type: "boolean", nullable: false),
                    leaveoptions = table.Column<string>(type: "text", nullable: true),
                    isfullday = table.Column<bool>(type: "boolean", nullable: false),
                    ishalfday = table.Column<bool>(type: "boolean", nullable: false),
                    ishourly = table.Column<bool>(type: "boolean", nullable: false),
                    paidtimeoff = table.Column<bool>(type: "boolean", nullable: false),
                    withindays = table.Column<int>(type: "integer", nullable: false),
                    maximumhours = table.Column<int>(type: "integer", nullable: true),
                    allowedfor = table.Column<string>(type: "text", nullable: true),
                    proportionately = table.Column<bool>(type: "boolean", nullable: true),
                    islieutype = table.Column<bool>(type: "boolean", nullable: false),
                    hasprobationsetup = table.Column<bool>(type: "boolean", nullable: false),
                    proportionately2 = table.Column<bool>(type: "boolean", nullable: false),
                    leaveperperiod2 = table.Column<int>(type: "integer", nullable: true),
                    autoprobationbalance = table.Column<bool>(type: "boolean", nullable: false),
                    probationdaysperbalance = table.Column<double>(type: "double precision", nullable: true),
                    balancetoassign = table.Column<double>(type: "double precision", nullable: true),
                    probationdaysforeligibility = table.Column<int>(type: "integer", nullable: true),
                    iseltype = table.Column<bool>(type: "boolean", nullable: false),
                    isafterconfirmation = table.Column<bool>(type: "boolean", nullable: false),
                    attendancestatuses = table.Column<string>(type: "text", nullable: true),
                    eligibilitytimeframe = table.Column<int>(type: "integer", nullable: true),
                    elbalance = table.Column<float>(type: "real", nullable: true),
                    autoassignbalace = table.Column<bool>(type: "boolean", nullable: false),
                    countactivedays = table.Column<bool>(type: "boolean", nullable: false),
                    activedays = table.Column<int>(type: "integer", nullable: true),
                    countmonthonly = table.Column<bool>(type: "boolean", nullable: false),
                    elsalaryformula = table.Column<string>(type: "text", nullable: true),
                    elsalarycolumnformula = table.Column<string>(type: "text", nullable: true),
                    isfixedelpayment = table.Column<bool>(type: "boolean", nullable: false),
                    elfixedamount = table.Column<double>(type: "double precision", nullable: true),
                    elemployeetype = table.Column<string>(type: "text", nullable: true),
                    calculatefromjoiningyear = table.Column<bool>(type: "boolean", nullable: false),
                    applicableyearforel = table.Column<int>(type: "integer", nullable: true),
                    proportionateelbalance = table.Column<bool>(type: "boolean", nullable: false),
                    hasfixedfiscalyearcalculation = table.Column<bool>(type: "boolean", nullable: false),
                    frommonth1 = table.Column<int>(type: "integer", nullable: true),
                    tomonth1 = table.Column<int>(type: "integer", nullable: true),
                    balance1 = table.Column<int>(type: "integer", nullable: true),
                    frommonth2 = table.Column<int>(type: "integer", nullable: true),
                    tomonth2 = table.Column<int>(type: "integer", nullable: true),
                    balance2 = table.Column<int>(type: "integer", nullable: true),
                    frommonth3 = table.Column<int>(type: "integer", nullable: true),
                    tomonth3 = table.Column<int>(type: "integer", nullable: true),
                    balance3 = table.Column<int>(type: "integer", nullable: true),
                    frommonth4 = table.Column<int>(type: "integer", nullable: true),
                    tomonth4 = table.Column<int>(type: "integer", nullable: true),
                    balance4 = table.Column<int>(type: "integer", nullable: true),
                    frommonth5 = table.Column<int>(type: "integer", nullable: true),
                    tomonth5 = table.Column<int>(type: "integer", nullable: true),
                    balance5 = table.Column<int>(type: "integer", nullable: true),
                    frommonth6 = table.Column<int>(type: "integer", nullable: true),
                    tomonth6 = table.Column<int>(type: "integer", nullable: true),
                    balance6 = table.Column<int>(type: "integer", nullable: true),
                    isparentaltype = table.Column<bool>(type: "boolean", nullable: false),
                    pltimeframe = table.Column<int>(type: "integer", nullable: true),
                    isfestivebonusallowed = table.Column<bool>(type: "boolean", nullable: false),
                    plsalaryformula = table.Column<string>(type: "text", nullable: true),
                    plsalarycolumnformula = table.Column<string>(type: "text", nullable: true),
                    isfixedplpayment = table.Column<bool>(type: "boolean", nullable: false),
                    plfixedamount = table.Column<double>(type: "double precision", nullable: true),
                    ispaid = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_leaves", x => x.id);
                    table.ForeignKey(
                        name: "fk_leaves_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "leaves_dev",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    leavename = table.Column<string>(type: "text", nullable: false),
                    plsalaryformula = table.Column<string>(type: "text", nullable: true),
                    leaveperperiod = table.Column<int>(type: "integer", nullable: false),
                    employeepreapply = table.Column<bool>(type: "boolean", nullable: false),
                    maximumday = table.Column<int>(type: "integer", nullable: false),
                    futureadjustable = table.Column<bool>(type: "boolean", nullable: false),
                    percentageleavecarriedforward = table.Column<float>(type: "real", nullable: false),
                    adminassigntoemployee = table.Column<bool>(type: "boolean", nullable: false),
                    leaveoptions = table.Column<string>(type: "text", nullable: true),
                    paidtimeoff = table.Column<bool>(type: "boolean", nullable: false),
                    withindays = table.Column<int>(type: "integer", nullable: false),
                    maximumhours = table.Column<int>(type: "integer", nullable: true),
                    allowedfor = table.Column<string>(type: "text", nullable: true),
                    color = table.Column<string>(type: "text", nullable: false),
                    definition = table.Column<string>(type: "text", nullable: false),
                    displayname = table.Column<string>(type: "text", nullable: false),
                    proportionately = table.Column<bool>(type: "boolean", nullable: true),
                    isparentaltype = table.Column<bool>(type: "boolean", nullable: false),
                    employeetype = table.Column<string>(type: "text", nullable: false),
                    isfullday = table.Column<bool>(type: "boolean", nullable: false),
                    ishalfday = table.Column<bool>(type: "boolean", nullable: false),
                    ishourly = table.Column<bool>(type: "boolean", nullable: false),
                    daysforeligibility = table.Column<int>(type: "integer", nullable: true),
                    eligibleafterconfirmation = table.Column<bool>(type: "boolean", nullable: false),
                    activedays = table.Column<int>(type: "integer", nullable: true),
                    autoassignbalance = table.Column<bool>(type: "boolean", nullable: false),
                    countactivedays = table.Column<bool>(type: "boolean", nullable: false),
                    elbalance = table.Column<double>(type: "double precision", nullable: true),
                    elemployeetype = table.Column<string>(type: "text", nullable: true),
                    elfixedamount = table.Column<double>(type: "double precision", nullable: true),
                    attendancestatuses = table.Column<string>(type: "text", nullable: true),
                    eligibilitytimeframe = table.Column<int>(type: "integer", nullable: true),
                    elsalarycolumnformula = table.Column<string>(type: "text", nullable: true),
                    elsalaryformula = table.Column<string>(type: "text", nullable: true),
                    gender = table.Column<string>(type: "text", nullable: false),
                    hasseparatepayment = table.Column<bool>(type: "boolean", nullable: false),
                    isafterconfirmation = table.Column<bool>(type: "boolean", nullable: false),
                    iseltype = table.Column<bool>(type: "boolean", nullable: false),
                    isfestivebonusallowed = table.Column<bool>(type: "boolean", nullable: false),
                    islieutype = table.Column<bool>(type: "boolean", nullable: false),
                    plfixedamount = table.Column<double>(type: "double precision", nullable: true),
                    plsalarycolumnformula = table.Column<string>(type: "text", nullable: true),
                    pltimeframe = table.Column<int>(type: "integer", nullable: true),
                    employeestatus = table.Column<string>(type: "text", nullable: true),
                    ispaid = table.Column<bool>(type: "boolean", nullable: false),
                    applicableyearforel = table.Column<int>(type: "integer", nullable: true),
                    balance1 = table.Column<int>(type: "integer", nullable: true),
                    balance2 = table.Column<int>(type: "integer", nullable: true),
                    balance3 = table.Column<int>(type: "integer", nullable: true),
                    balance4 = table.Column<int>(type: "integer", nullable: true),
                    balance5 = table.Column<int>(type: "integer", nullable: true),
                    balance6 = table.Column<int>(type: "integer", nullable: true),
                    frommonth1 = table.Column<int>(type: "integer", nullable: true),
                    frommonth2 = table.Column<int>(type: "integer", nullable: true),
                    frommonth3 = table.Column<int>(type: "integer", nullable: true),
                    frommonth4 = table.Column<int>(type: "integer", nullable: true),
                    frommonth5 = table.Column<int>(type: "integer", nullable: true),
                    frommonth6 = table.Column<int>(type: "integer", nullable: true),
                    hasfixedfiscalyearcalculation = table.Column<bool>(type: "boolean", nullable: false),
                    isfixedelpayment = table.Column<bool>(type: "boolean", nullable: false),
                    proportionateelbalance = table.Column<bool>(type: "boolean", nullable: false),
                    tomonth1 = table.Column<int>(type: "integer", nullable: true),
                    tomonth2 = table.Column<int>(type: "integer", nullable: true),
                    tomonth3 = table.Column<int>(type: "integer", nullable: true),
                    tomonth4 = table.Column<int>(type: "integer", nullable: true),
                    tomonth5 = table.Column<int>(type: "integer", nullable: true),
                    tomonth6 = table.Column<int>(type: "integer", nullable: true),
                    isfixedplpayment = table.Column<bool>(type: "boolean", nullable: false),
                    autoprobationbalance = table.Column<bool>(type: "boolean", nullable: false),
                    balancetoassign = table.Column<double>(type: "double precision", nullable: true),
                    countmonthonly = table.Column<bool>(type: "boolean", nullable: false),
                    hasprobationsetup = table.Column<bool>(type: "boolean", nullable: false),
                    leaveperperiod2 = table.Column<int>(type: "integer", nullable: true),
                    probationdaysforeligibility = table.Column<int>(type: "integer", nullable: true),
                    probationdaysperbalance = table.Column<double>(type: "double precision", nullable: true),
                    proportionately2 = table.Column<bool>(type: "boolean", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    prorated1 = table.Column<bool>(type: "boolean", nullable: true),
                    prorated2 = table.Column<bool>(type: "boolean", nullable: true),
                    adjustafterconfirmation = table.Column<bool>(type: "boolean", nullable: true),
                    proratedannually1 = table.Column<bool>(type: "boolean", nullable: true),
                    proratedannually2 = table.Column<bool>(type: "boolean", nullable: true),
                    activedays2 = table.Column<int>(type: "integer", nullable: true),
                    elbalance2 = table.Column<double>(type: "double precision", nullable: true),
                    percentageleavecarriedforward2 = table.Column<double>(type: "double precision", nullable: true),
                    carryforward = table.Column<bool>(type: "boolean", nullable: true),
                    ppb2 = table.Column<decimal>(type: "numeric", nullable: true),
                    ppb1 = table.Column<decimal>(type: "numeric", nullable: true),
                    countmonthonly2 = table.Column<bool>(type: "boolean", nullable: true),
                    daysforeligibility2 = table.Column<int>(type: "integer", nullable: true),
                    eligiblefrom = table.Column<string>(type: "text", nullable: true),
                    calculatefromjoiningyear = table.Column<string>(type: "text", nullable: true),
                    calculatebasedonprorated = table.Column<string>(type: "text", nullable: true),
                    servicedays = table.Column<decimal>(type: "numeric", nullable: true),
                    carryforward2 = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_leaves_dev", x => x.id);
                    table.ForeignKey(
                        name: "fk_leaves_dev_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lines",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    linename = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    linecode = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    order = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_lines_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "loansetups",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: true),
                    loantype = table.Column<string>(type: "text", nullable: true),
                    installment = table.Column<string>(type: "text", nullable: true),
                    formula = table.Column<string>(type: "text", nullable: true),
                    jobduration = table.Column<int>(type: "integer", nullable: true),
                    minsalary = table.Column<string>(type: "text", nullable: true),
                    interestrate = table.Column<double>(type: "double precision", nullable: true),
                    payperinstallment = table.Column<double>(type: "double precision", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    newloanpermission = table.Column<bool>(type: "boolean", nullable: true),
                    multipletimeapproval = table.Column<bool>(type: "boolean", nullable: true),
                    enableoverduepenalty = table.Column<bool>(type: "boolean", nullable: true),
                    permissionforedit = table.Column<bool>(type: "boolean", nullable: true),
                    penaltycost = table.Column<double>(type: "double precision", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
                    processingtime = table.Column<int>(type: "integer", nullable: true),
                    loansecurity = table.Column<string>(type: "text", nullable: true),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    compound = table.Column<int>(type: "integer", nullable: false),
                    calculationtype = table.Column<int>(type: "integer", nullable: false),
                    loantypes = table.Column<int>(type: "integer", nullable: false),
                    loanperiod = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_loansetups", x => x.id);
                    table.ForeignKey(
                        name: "fk_loansetups_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "maternityleavesettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    salaryperiodmonths = table.Column<int>(type: "integer", nullable: false),
                    salarytype = table.Column<int>(type: "integer", nullable: false),
                    allowedleavedays = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_maternityleavesettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_maternityleavesettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "organizationhierarchy",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    recognizingid = table.Column<string>(type: "text", nullable: false),
                    parentid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_organizationhierarchy", x => x.id);
                    table.ForeignKey(
                        name: "fk_organizationhierarchy_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "overtimesettings",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    isminute = table.Column<bool>(type: "boolean", nullable: false),
                    gracefrom = table.Column<int>(type: "integer", nullable: true),
                    graceto = table.Column<int>(type: "integer", nullable: true),
                    ismanual = table.Column<bool>(type: "boolean", nullable: true),
                    fromtime1 = table.Column<int>(type: "integer", nullable: true),
                    totime1 = table.Column<int>(type: "integer", nullable: true),
                    ottime1 = table.Column<float>(type: "real", nullable: true),
                    fromtime2 = table.Column<int>(type: "integer", nullable: true),
                    totime2 = table.Column<int>(type: "integer", nullable: true),
                    ottime2 = table.Column<float>(type: "real", nullable: true),
                    fromtime3 = table.Column<int>(type: "integer", nullable: true),
                    totime3 = table.Column<int>(type: "integer", nullable: true),
                    ottime3 = table.Column<float>(type: "real", nullable: true),
                    fromtime4 = table.Column<int>(type: "integer", nullable: true),
                    totime4 = table.Column<int>(type: "integer", nullable: true),
                    ottime4 = table.Column<float>(type: "real", nullable: true),
                    fromtime5 = table.Column<int>(type: "integer", nullable: true),
                    totime5 = table.Column<int>(type: "integer", nullable: true),
                    ottime5 = table.Column<float>(type: "real", nullable: true),
                    isfixed = table.Column<bool>(type: "boolean", nullable: true),
                    otamount = table.Column<double>(type: "double precision", nullable: true),
                    otformula = table.Column<string>(type: "text", nullable: true),
                    otcolumnformula = table.Column<string>(type: "text", nullable: true),
                    otstart = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_overtimesettings", x => x.id);
                    table.ForeignKey(
                        name: "fk_overtimesettings_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "performanceboxsetups",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    boxcount = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_performanceboxsetups", x => x.id);
                    table.ForeignKey(
                        name: "fk_performanceboxsetups_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "preonboardingquizzes",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    questiontype = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    option_1 = table.Column<string>(type: "text", nullable: false),
                    option_2 = table.Column<string>(type: "text", nullable: false),
                    option_3 = table.Column<string>(type: "text", nullable: false),
                    option_4 = table.Column<string>(type: "text", nullable: false),
                    correctans = table.Column<string>(type: "text", nullable: false),
                    questionimage = table.Column<string>(type: "text", nullable: false),
                    answerimage1 = table.Column<string>(type: "text", nullable: false),
                    answerimage2 = table.Column<string>(type: "text", nullable: false),
                    answerimage3 = table.Column<string>(type: "text", nullable: false),
                    answerimage4 = table.Column<string>(type: "text", nullable: false),
                    point = table.Column<int>(type: "integer", nullable: false),
                    passmark = table.Column<int>(type: "integer", nullable: false),
                    time = table.Column<int>(type: "integer", nullable: false),
                    questionserial = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_preonboardingquizzes", x => x.id);
                    table.ForeignKey(
                        name: "fk_preonboardingquizzes_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "preprocesschecklists",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    menu = table.Column<string>(type: "text", nullable: false),
                    checklist = table.Column<string>(type: "text", nullable: false),
                    skip = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_preprocesschecklists", x => x.id);
                    table.ForeignKey(
                        name: "fk_preprocesschecklists_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "processlocks",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    locktype = table.Column<string>(type: "text", nullable: true),
                    lockdate = table.Column<DateOnly>(type: "date", nullable: true),
                    islock = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_processlocks", x => x.id);
                    table.ForeignKey(
                        name: "fk_processlocks_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "projecthierarchy",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    projectname = table.Column<string>(type: "text", nullable: false),
                    projectid = table.Column<string>(type: "text", nullable: false),
                    modulename = table.Column<string>(type: "text", nullable: true),
                    moduleid = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    parentid = table.Column<string>(type: "text", nullable: true),
                    estimation_duration = table.Column<float>(type: "real", nullable: false),
                    estimation_duration_unit = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_projecthierarchy", x => x.id);
                    table.ForeignKey(
                        name: "fk_projecthierarchy_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "queryprocesshistories",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateOnly>(type: "date", nullable: false),
                    enddate = table.Column<DateOnly>(type: "date", nullable: false),
                    requestdate = table.Column<DateOnly>(type: "date", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    query = table.Column<string>(type: "text", nullable: false),
                    querytype = table.Column<string>(type: "text", nullable: false),
                    querystarttime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    queryendtime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_queryprocesshistories", x => x.id);
                    table.ForeignKey(
                        name: "fk_queryprocesshistories_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "recruitmentvariables",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    defaulttype = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_recruitmentvariables", x => x.id);
                    table.ForeignKey(
                        name: "fk_recruitmentvariables_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "reocurrence",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    everyvalue = table.Column<int>(type: "integer", nullable: false),
                    everyunit = table.Column<string>(type: "text", nullable: false),
                    repeaton = table.Column<string>(type: "text", nullable: true),
                    repeatdate = table.Column<string>(type: "text", nullable: true),
                    repeatday = table.Column<string>(type: "text", nullable: true),
                    repeatvalue = table.Column<int>(type: "integer", nullable: true),
                    startfrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    endtype = table.Column<string>(type: "text", nullable: false),
                    ondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    aftertimes = table.Column<string>(type: "text", nullable: false),
                    typefor = table.Column<string>(type: "text", nullable: false),
                    refid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_reocurrence", x => x.id);
                    table.ForeignKey(
                        name: "fk_reocurrence_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ReportGroup",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    reportgroupname = table.Column<string>(type: "text", nullable: false),
                    filename = table.Column<string>(type: "text", nullable: true),
                    iconclass = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_reportgroup", x => x.id);
                    table.ForeignKey(
                        name: "fk_reportgroup_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "requisitionquestiontemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_requisitionquestiontemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_requisitionquestiontemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "requisitions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    forecastid = table.Column<string>(type: "text", nullable: true),
                    hiringbudgettemplateid = table.Column<string>(type: "text", nullable: true),
                    jobtitle = table.Column<string>(type: "text", nullable: false),
                    jobdescription = table.Column<string>(type: "text", nullable: false),
                    positionid = table.Column<string>(type: "text", nullable: false),
                    position = table.Column<string>(type: "text", nullable: false),
                    departmentid = table.Column<string>(type: "text", nullable: false),
                    department = table.Column<string>(type: "text", nullable: false),
                    vacancy = table.Column<int>(type: "integer", nullable: false),
                    contracttype = table.Column<string>(type: "text", nullable: false),
                    hiringprocess = table.Column<string>(type: "text", nullable: false),
                    proposedrole = table.Column<string>(type: "text", nullable: false),
                    minimumsalary = table.Column<decimal>(type: "numeric", nullable: false),
                    maximumsalary = table.Column<decimal>(type: "numeric", nullable: false),
                    salaryestimate = table.Column<decimal>(type: "numeric", nullable: true),
                    budgetestimate = table.Column<decimal>(type: "numeric", nullable: true),
                    costperhire = table.Column<decimal>(type: "numeric", nullable: true),
                    fiscalyear = table.Column<string>(type: "text", nullable: false),
                    estimatedenddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    duration = table.Column<string>(type: "text", nullable: false),
                    averagetimetohire = table.Column<decimal>(type: "numeric", nullable: true),
                    channel = table.Column<List<string>>(type: "text[]", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_requisitions", x => x.id);
                    table.ForeignKey(
                        name: "fk_requisitions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salarycomponents",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    salarycomponentname = table.Column<string>(type: "text", nullable: false),
                    salarycomponentshortname = table.Column<string>(type: "text", nullable: false),
                    columnname = table.Column<string>(type: "text", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    ctype = table.Column<int>(type: "integer", nullable: false),
                    isfixed = table.Column<bool>(type: "boolean", nullable: true),
                    condition = table.Column<string>(type: "text", nullable: true),
                    legalreference = table.Column<string>(type: "text", nullable: true),
                    financeaccountcode = table.Column<string>(type: "text", nullable: true),
                    costcentercode = table.Column<string>(type: "text", nullable: true),
                    ispf = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_salarycomponents", x => x.id);
                    table.ForeignKey(
                        name: "fk_salarycomponents_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salarytemplatenames",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_salarytemplatenames", x => x.id);
                    table.ForeignKey(
                        name: "fk_salarytemplatenames_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "settlement_setup_tests",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    processtype = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_settlement_setup_tests", x => x.id);
                    table.ForeignKey(
                        name: "fk_settlement_setup_tests_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    shiftname = table.Column<string>(type: "text", nullable: false),
                    shifttype = table.Column<string>(type: "text", nullable: false),
                    shiftin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    shiftout = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    earlyentrymargintime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    shiftlate = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    lateentrymargintime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    breakduration = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    breakin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    breakout = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    secondbreakduration = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    secondbreakin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    secondbreakout = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    thirdbreakduration = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    thirdbreakin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    thirdbreakout = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    dinnerbreakduration = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    dinnerbreakin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    dinnerbreakout = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    earlyexitmargintime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    lateexitmargintime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    nightcross = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    weekendallowtime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    totalhour = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    location = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_shifts", x => x.id);
                    table.ForeignKey(
                        name: "fk_shifts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "skillmasters",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    color = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_skillmasters", x => x.id);
                    table.ForeignKey(
                        name: "fk_skillmasters_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "subapprovallevels",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    approvaltype = table.Column<string>(type: "text", nullable: true),
                    approverid = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    levelorder = table.Column<int>(type: "integer", nullable: false),
                    associatedtype = table.Column<string>(type: "text", nullable: true),
                    approvalstepname = table.Column<string>(type: "text", nullable: true),
                    associatedid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_subapprovallevels", x => x.id);
                    table.ForeignKey(
                        name: "fk_subapprovallevels_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "summaryquestions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    questiontext = table.Column<string>(type: "text", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    createdby = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_summaryquestions", x => x.id);
                    table.ForeignKey(
                        name: "fk_summaryquestions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "supervisorreviews",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    guid = table.Column<string>(type: "text", nullable: false),
                    l_id = table.Column<int>(type: "integer", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    supervisor_employee_id = table.Column<string>(type: "text", nullable: false),
                    learner_employee_id = table.Column<string>(type: "text", nullable: false),
                    course_id = table.Column<string>(type: "text", nullable: false),
                    review = table.Column<string>(type: "text", nullable: false),
                    decision = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_supervisorreviews", x => x.id);
                    table.ForeignKey(
                        name: "fk_supervisorreviews_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "teamhierarchy",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    team_name = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    parentid = table.Column<string>(type: "text", nullable: false),
                    project_name = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_teamhierarchy", x => x.id);
                    table.ForeignKey(
                        name: "fk_teamhierarchy_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "training",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    trainingtitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    purpose = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    duration = table.Column<int>(type: "integer", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    instructor = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    designation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    message = table.Column<string>(type: "character varying(800)", maxLength: 800, nullable: true),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    imgpath = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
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
                    table.PrimaryKey("pk_training", x => x.id);
                    table.ForeignKey(
                        name: "fk_training_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "units",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    unitname = table.Column<string>(type: "text", nullable: false),
                    shortname = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "text", nullable: true),
                    sl = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_units", x => x.id);
                    table.ForeignKey(
                        name: "fk_units_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "verifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_verifications", x => x.id);
                    table.ForeignKey(
                        name: "fk_verifications_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "citys",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    cityid = table.Column<string>(type: "text", nullable: false),
                    citycode = table.Column<string>(type: "text", nullable: false),
                    stateid = table.Column<string>(type: "text", nullable: false),
                    cityname = table.Column<string>(type: "text", nullable: false),
                    countryid = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_citys", x => x.id);
                    table.ForeignKey(
                        name: "fk_citys_countries_countryid",
                        column: x => x.countryid,
                        principalTable: "countries",
                        principalColumn: "countryid");
                    table.ForeignKey(
                        name: "fk_citys_states_stateid",
                        column: x => x.stateid,
                        principalTable: "states",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "allowancetemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: false),
                    allowanceid = table.Column<string>(type: "text", nullable: false),
                    isfixed = table.Column<bool>(type: "boolean", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: true),
                    formula = table.Column<string>(type: "text", nullable: true),
                    columnformula = table.Column<string>(type: "text", nullable: true),
                    istemplateactive = table.Column<bool>(type: "boolean", nullable: false),
                    hasallowance = table.Column<bool>(type: "boolean", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_allowancetemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_allowancetemplates_allowancevariables_allowanceid",
                        column: x => x.allowanceid,
                        principalTable: "allowancevariables",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_allowancetemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalcycledocuments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    documentname = table.Column<string>(type: "text", nullable: true),
                    documentpath = table.Column<string>(type: "text", nullable: true),
                    isvisibletoadmin = table.Column<bool>(type: "boolean", nullable: false),
                    isvisibletoreviewer = table.Column<bool>(type: "boolean", nullable: false),
                    isvisibletoemployee = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_appraisalcycledocuments", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalcycledocuments_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalcycledocuments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalcyclemoduleconfigs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    module = table.Column<int>(type: "integer", nullable: true),
                    weightage = table.Column<double>(type: "double precision", nullable: true),
                    isinclude = table.Column<bool>(type: "boolean", nullable: true),
                    isscore = table.Column<bool>(type: "boolean", nullable: true),
                    displayname = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_appraisalcyclemoduleconfigs", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalcyclemoduleconfigs_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalcyclemoduleconfigs_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "projectappraisals",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    projectname = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    projectdocuments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_projectappraisals", x => x.id);
                    table.ForeignKey(
                        name: "fk_projectappraisals_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_projectappraisals_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "bankbranches",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    branchname = table.Column<string>(type: "text", nullable: false),
                    branchcode = table.Column<string>(type: "text", nullable: true),
                    swiftcode = table.Column<string>(type: "text", nullable: true),
                    routingnumber = table.Column<string>(type: "text", nullable: true),
                    branchaddress = table.Column<string>(type: "text", nullable: true),
                    city = table.Column<string>(type: "text", nullable: true),
                    region = table.Column<string>(type: "text", nullable: true),
                    postalcode = table.Column<string>(type: "text", nullable: true),
                    country = table.Column<string>(type: "text", nullable: true),
                    bankid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_bankbranches", x => x.id);
                    table.ForeignKey(
                        name: "fk_bankbranches_banks_bankid",
                        column: x => x.bankid,
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_bankbranches_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "stamps",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    stampname = table.Column<string>(type: "text", nullable: false),
                    salaryrangefrom = table.Column<decimal>(type: "numeric", nullable: true),
                    salaryrangeto = table.Column<decimal>(type: "numeric", nullable: true),
                    isstampactive = table.Column<bool>(type: "boolean", nullable: true),
                    bankcodeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_stamps", x => x.id);
                    table.ForeignKey(
                        name: "fk_stamps_banks_bankcodeid",
                        column: x => x.bankcodeid,
                        principalTable: "banks",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_stamps_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sections",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    secname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seccode = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    order = table.Column<int>(type: "integer", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    sectionhod = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_sections", x => x.id);
                    table.ForeignKey(
                        name: "fk_sections_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_sections_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "policestations",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    localname = table.Column<string>(type: "text", nullable: true),
                    districtid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_policestations", x => x.id);
                    table.ForeignKey(
                        name: "fk_policestations_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_policestations_districts_districtid",
                        column: x => x.districtid,
                        principalTable: "districts",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "labelinfo",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    formid = table.Column<string>(type: "text", nullable: false),
                    formlabelsid = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    forattribute = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    customname = table.Column<string>(type: "text", nullable: true),
                    isshown = table.Column<bool>(type: "boolean", nullable: false),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
                    isreadonly = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_labelinfo", x => x.id);
                    table.ForeignKey(
                        name: "fk_labelinfo_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_labelinfo_formlabels_formlabelsid",
                        column: x => x.formlabelsid,
                        principalTable: "formlabels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "designations",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designame = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    desigcode = table.Column<string>(type: "text", nullable: true),
                    localname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    order = table.Column<int>(type: "integer", nullable: false),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    gradeid = table.Column<string>(type: "text", nullable: true),
                    parentdesignationid = table.Column<string>(type: "text", nullable: true),
                    maxemployee = table.Column<string>(type: "text", nullable: true),
                    isroot = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_designations", x => x.id);
                    table.ForeignKey(
                        name: "fk_designations_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_designations_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_designations_grades_gradeid",
                        column: x => x.gradeid,
                        principalTable: "grades",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "hiringbudgetstages",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    hiringbudgettemplateid = table.Column<string>(type: "text", nullable: false),
                    stagetype = table.Column<string>(type: "text", nullable: false),
                    totalamount = table.Column<decimal>(type: "numeric", nullable: false),
                    totaldurationhours = table.Column<decimal>(type: "numeric", nullable: false),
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
                    table.PrimaryKey("pk_hiringbudgetstages", x => x.id);
                    table.ForeignKey(
                        name: "fk_hiringbudgetstages_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_hiringbudgetstages_hiringbudgettemplates_hiringbudgettempla~",
                        column: x => x.hiringbudgettemplateid,
                        principalTable: "hiringbudgettemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "loaninterestupdates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    loansetupid = table.Column<string>(type: "text", nullable: false),
                    newinterestrate = table.Column<double>(type: "double precision", nullable: false),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("pk_loaninterestupdates", x => x.id);
                    table.ForeignKey(
                        name: "fk_loaninterestupdates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loaninterestupdates_loansetups_loansetupid",
                        column: x => x.loansetupid,
                        principalTable: "loansetups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "performanceboxconfigs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    boxname = table.Column<string>(type: "text", nullable: true),
                    boxcolorcode = table.Column<string>(type: "text", nullable: true),
                    startvalue = table.Column<double>(type: "double precision", nullable: true),
                    endvalue = table.Column<double>(type: "double precision", nullable: true),
                    boxdescription = table.Column<string>(type: "text", nullable: true),
                    setupid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_performanceboxconfigs", x => x.id);
                    table.ForeignKey(
                        name: "fk_performanceboxconfigs_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_performanceboxconfigs_performanceboxsetups_setupid",
                        column: x => x.setupid,
                        principalTable: "performanceboxsetups",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "reportpermissions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    reportid = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    groupid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_reportpermissions", x => x.id);
                    table.ForeignKey(
                        name: "fk_reportpermissions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_reportpermissions_reportgroup_groupid",
                        column: x => x.groupid,
                        principalTable: "ReportGroup",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    reportname = table.Column<string>(type: "text", nullable: false),
                    reportlink = table.Column<string>(type: "text", nullable: false),
                    groupid = table.Column<string>(type: "text", nullable: true),
                    inactive = table.Column<bool>(type: "boolean", nullable: false),
                    isnew = table.Column<bool>(type: "boolean", nullable: false),
                    ismanagement = table.Column<bool>(type: "boolean", nullable: false),
                    category = table.Column<int>(type: "integer", nullable: false),
                    customvalue = table.Column<string>(type: "text", nullable: true),
                    reportquery = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    parentid = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_reports", x => x.id);
                    table.ForeignKey(
                        name: "fk_reports_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_reports_reportgroup_groupid",
                        column: x => x.groupid,
                        principalTable: "ReportGroup",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "reporttempletes",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: false),
                    reporttype = table.Column<string>(type: "text", nullable: false),
                    templatecode = table.Column<string>(type: "text", nullable: false),
                    groupid = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    pagesetting = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_reporttempletes", x => x.id);
                    table.ForeignKey(
                        name: "fk_reporttempletes_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_reporttempletes_reportgroup_groupid",
                        column: x => x.groupid,
                        principalTable: "ReportGroup",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "requisitiontemplatequestions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    answer = table.Column<string>(type: "text", nullable: true),
                    defaulttype = table.Column<bool>(type: "boolean", nullable: false),
                    serialno = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_requisitiontemplatequestions", x => x.id);
                    table.ForeignKey(
                        name: "fk_requisitiontemplatequestions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_requisitiontemplatequestions_requisitionquestiontemplates_t~",
                        column: x => x.templateid,
                        principalTable: "requisitionquestiontemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hiringbudget",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    requisitionid = table.Column<string>(type: "text", nullable: false),
                    internalbudget = table.Column<decimal>(type: "numeric", nullable: false),
                    externalbudget = table.Column<decimal>(type: "numeric", nullable: false),
                    eventbudget = table.Column<decimal>(type: "numeric", nullable: false),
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
                    table.PrimaryKey("pk_hiringbudget", x => x.id);
                    table.ForeignKey(
                        name: "fk_hiringbudget_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_hiringbudget_requisitions_requisitionid",
                        column: x => x.requisitionid,
                        principalTable: "requisitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "newcomponents",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    componentname = table.Column<string>(type: "text", nullable: true),
                    columnname = table.Column<string>(type: "text", nullable: true),
                    finalsettlementtemplatetype = table.Column<int>(type: "integer", nullable: false),
                    salarycomponentid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_newcomponents", x => x.id);
                    table.ForeignKey(
                        name: "fk_newcomponents_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_newcomponents_salarycomponents_salarycomponentid",
                        column: x => x.salarycomponentid,
                        principalTable: "salarycomponents",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salarytemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatenameid = table.Column<string>(type: "text", nullable: false),
                    cashpercentage = table.Column<int>(type: "integer", nullable: false),
                    bankpercentage = table.Column<int>(type: "integer", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    activationeffectivedate = table.Column<DateOnly>(type: "date", nullable: true),
                    deactivationeffectivedate = table.Column<DateOnly>(type: "date", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    activationremarks = table.Column<string>(type: "text", nullable: true),
                    deactivationremarks = table.Column<string>(type: "text", nullable: true),
                    activationreference = table.Column<string>(type: "text", nullable: true),
                    deactivationreference = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salarytemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_salarytemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salarytemplates_salarytemplatenames_templatenameid",
                        column: x => x.templatenameid,
                        principalTable: "salarytemplatenames",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trainingmodule",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    trainingid = table.Column<string>(type: "text", nullable: false),
                    modulename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    duration = table.Column<int>(type: "integer", nullable: false),
                    serialno = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_trainingmodule", x => x.id);
                    table.ForeignKey(
                        name: "fk_trainingmodule_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_trainingmodule_training_trainingid",
                        column: x => x.trainingid,
                        principalTable: "training",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "subsections",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    subsectionname = table.Column<string>(type: "text", nullable: false),
                    localname = table.Column<string>(type: "text", nullable: true),
                    slno = table.Column<int>(type: "integer", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    sectionid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_subsections", x => x.id);
                    table.ForeignKey(
                        name: "fk_subsections_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_subsections_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_subsections_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "postoffices",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    localname = table.Column<string>(type: "text", nullable: true),
                    postcode = table.Column<string>(type: "text", nullable: true),
                    districtid = table.Column<string>(type: "text", nullable: true),
                    policestationid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_postoffices", x => x.id);
                    table.ForeignKey(
                        name: "fk_postoffices_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_postoffices_districts_districtid",
                        column: x => x.districtid,
                        principalTable: "districts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_postoffices_policestations_policestationid",
                        column: x => x.policestationid,
                        principalTable: "policestations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "budgets",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    deptid = table.Column<string>(type: "text", nullable: false),
                    desgid = table.Column<string>(type: "text", nullable: false),
                    fiscalyear = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    duration = table.Column<string>(type: "text", nullable: true),
                    currentmanpower = table.Column<int>(type: "integer", nullable: false),
                    manpowerrequested = table.Column<int>(type: "integer", nullable: false),
                    estimatedcost = table.Column<double>(type: "double precision", nullable: false),
                    realcost = table.Column<double>(type: "double precision", nullable: true),
                    requisitionid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_budgets", x => x.id);
                    table.ForeignKey(
                        name: "fk_budgets_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_budgets_departments_deptid",
                        column: x => x.deptid,
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_budgets_designations_desgid",
                        column: x => x.desgid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "careerpath",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    estimatedtime = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_careerpath", x => x.id);
                    table.ForeignKey(
                        name: "fk_careerpath_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_careerpath_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "competenciestemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    competencyname = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: false),
                    expectedlevel = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    adminremarks = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tempdesc = table.Column<string>(type: "text", nullable: true),
                    statusreason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_competenciestemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_competenciestemplates_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_competenciestemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_competenciestemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "disciplinetemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    disciplinename = table.Column<string>(type: "text", nullable: false),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tempdesc = table.Column<string>(type: "text", nullable: true),
                    statusreason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_disciplinetemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_disciplinetemplates_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_disciplinetemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_disciplinetemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documenttemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    documentname = table.Column<string>(type: "text", nullable: true),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_documenttemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_documenttemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_documenttemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeechecklistadmins",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    indays = table.Column<int>(type: "integer", nullable: true),
                    task = table.Column<string>(type: "text", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    pointofcontact = table.Column<string>(type: "text", nullable: true),
                    pocemail = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    attachment = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateOnly>(type: "date", nullable: true),
                    effectivedate = table.Column<DateOnly>(type: "date", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    activetobe = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_employeechecklistadmins", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeechecklistadmins_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeechecklistadmins_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "exitinterviewtemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    questiontype = table.Column<int>(type: "integer", nullable: false),
                    options = table.Column<List<string>>(type: "text[]", nullable: false),
                    iscopy = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_exitinterviewtemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_exitinterviewtemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_exitinterviewtemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "expatdocumenttemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    documentname = table.Column<string>(type: "text", nullable: true),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_expatdocumenttemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_expatdocumenttemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_expatdocumenttemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobdescriptiontemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    job_title = table.Column<string>(type: "text", nullable: true),
                    skills = table.Column<string[]>(type: "text[]", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    responsibility = table.Column<string[]>(type: "text[]", nullable: true),
                    qulifications = table.Column<string[]>(type: "text[]", nullable: true),
                    benefits = table.Column<string[]>(type: "text[]", nullable: true),
                    otherinfo = table.Column<string[]>(type: "text[]", nullable: true),
                    defaulttype = table.Column<int>(type: "integer", nullable: true),
                    documents = table.Column<string>(type: "text", nullable: true),
                    optionaldocs = table.Column<string>(type: "text", nullable: true),
                    jobtypes = table.Column<string[]>(type: "text[]", nullable: true),
                    jobtags = table.Column<string[]>(type: "text[]", nullable: true),
                    salarymin = table.Column<string>(type: "text", nullable: true),
                    salarymax = table.Column<string>(type: "text", nullable: true),
                    location = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    attachment = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateOnly>(type: "date", nullable: true),
                    effectivedate = table.Column<DateOnly>(type: "date", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    activetobe = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_jobdescriptiontemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobdescriptiontemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobdescriptiontemplates_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobdescriptiontemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobposts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    jobtypes = table.Column<string[]>(type: "text[]", nullable: true),
                    jobtags = table.Column<string[]>(type: "text[]", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    lastdate = table.Column<DateOnly>(type: "date", nullable: true),
                    salarymin = table.Column<string>(type: "text", nullable: true),
                    salarymax = table.Column<string>(type: "text", nullable: true),
                    location = table.Column<string>(type: "text", nullable: true),
                    responsibilities = table.Column<string[]>(type: "text[]", nullable: true),
                    qualifications = table.Column<string[]>(type: "text[]", nullable: true),
                    benefits = table.Column<string[]>(type: "text[]", nullable: true),
                    otherinformation = table.Column<string[]>(type: "text[]", nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    publishdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    skills = table.Column<string[]>(type: "text[]", nullable: true),
                    iscompleted = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    secondarylogo = table.Column<string>(type: "text", nullable: true),
                    documents = table.Column<string>(type: "text", nullable: true),
                    optionaldocuments = table.Column<string>(type: "text", nullable: true),
                    jobid = table.Column<double>(type: "double precision", nullable: true),
                    jobid1 = table.Column<string>(type: "text", nullable: true),
                    qrcodepath = table.Column<string>(type: "text", nullable: true),
                    metaimagepath = table.Column<string>(type: "text", nullable: true),
                    refid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_jobposts", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobposts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobposts_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "kpitemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    kpiid = table.Column<string>(type: "text", nullable: false),
                    kraid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    defaulttarget = table.Column<decimal>(type: "numeric", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    admincomments = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tempdesc = table.Column<string>(type: "text", nullable: true),
                    statusreason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_kpitemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_kpitemplates_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kpitemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kpitemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kpitemplates_kpimasters_kpiid",
                        column: x => x.kpiid,
                        principalTable: "kpimasters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_kpitemplates_kramasters_kraid",
                        column: x => x.kraid,
                        principalTable: "kramasters",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "kratemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    kraid = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tempdesc = table.Column<string>(type: "text", nullable: true),
                    statusreason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_kratemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_kratemplates_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kratemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kratemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kratemplates_kramasters_kraid",
                        column: x => x.kraid,
                        principalTable: "kramasters",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "maternityleave",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    leaveid = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    sectionid = table.Column<string>(type: "text", nullable: true),
                    inputdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    totaldays = table.Column<int>(type: "integer", nullable: false),
                    leavetype = table.Column<string>(type: "text", nullable: false),
                    isapproved = table.Column<bool>(type: "boolean", nullable: false),
                    firstpaymentstatus = table.Column<bool>(type: "boolean", nullable: false),
                    finalpaymentstatus = table.Column<bool>(type: "boolean", nullable: false),
                    nopay = table.Column<bool>(type: "boolean", nullable: false),
                    netpayable = table.Column<decimal>(type: "numeric", nullable: false),
                    otherbonus = table.Column<decimal>(type: "numeric", nullable: false),
                    otherdeduction = table.Column<decimal>(type: "numeric", nullable: false),
                    firstpayment = table.Column<decimal>(type: "numeric", nullable: false),
                    finalpayment = table.Column<decimal>(type: "numeric", nullable: false),
                    totalamount = table.Column<decimal>(type: "numeric", nullable: false),
                    salaryperiodmonths = table.Column<int>(type: "integer", nullable: false),
                    salarytype = table.Column<int>(type: "integer", nullable: false),
                    salaryperiod1amount = table.Column<decimal>(type: "numeric", nullable: false),
                    salaryperiod1days = table.Column<int>(type: "integer", nullable: false),
                    salaryperiod2amount = table.Column<decimal>(type: "numeric", nullable: false),
                    salaryperiod2days = table.Column<int>(type: "integer", nullable: false),
                    salaryperiod3amount = table.Column<decimal>(type: "numeric", nullable: false),
                    salaryperiod3days = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    paymenttype = table.Column<string>(type: "text", nullable: false),
                    daterange = table.Column<string>(type: "text", nullable: false),
                    allowedleavedays = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_maternityleave", x => x.id);
                    table.ForeignKey(
                        name: "fk_maternityleave_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_maternityleave_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_maternityleave_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "productiontemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    productionitem = table.Column<string>(type: "text", nullable: true),
                    unittype = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: false),
                    targetunits = table.Column<int>(type: "integer", nullable: true),
                    targetefficiency = table.Column<decimal>(type: "numeric", nullable: true),
                    unitsproduced = table.Column<int>(type: "integer", nullable: true),
                    efficiencyrate = table.Column<decimal>(type: "numeric", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    admindocuments = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tempdesc = table.Column<string>(type: "text", nullable: true),
                    statusreason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_productiontemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_productiontemplates_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_productiontemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_productiontemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "resourcetemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resourcename = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    onboardingtask = table.Column<string>(type: "text", nullable: true),
                    documentfilepath = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_resourcetemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_resourcetemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_resourcetemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "skilltemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    skillid = table.Column<string>(type: "text", nullable: true),
                    documentfilepath = table.Column<string>(type: "text", nullable: true),
                    applicable = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    admincomments = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tempdesc = table.Column<string>(type: "text", nullable: true),
                    statusreason = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_skilltemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_skilltemplates_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_skilltemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_skilltemplates_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_skilltemplates_skillmasters_skillid",
                        column: x => x.skillid,
                        principalTable: "skillmasters",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "summaryquestionnairetemplate",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    questionid = table.Column<string>(type: "text", nullable: false),
                    displayorder = table.Column<int>(type: "integer", nullable: true),
                    ismandatory = table.Column<bool>(type: "boolean", nullable: true),
                    isemployee = table.Column<bool>(type: "boolean", nullable: true),
                    isviewer = table.Column<bool>(type: "boolean", nullable: true),
                    isfeedback = table.Column<bool>(type: "boolean", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_summaryquestionnairetemplate", x => x.id);
                    table.ForeignKey(
                        name: "fk_summaryquestionnairetemplate_appraisalcycles_appraisalcycle~",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_summaryquestionnairetemplate_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_summaryquestionnairetemplate_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_summaryquestionnairetemplate_summaryquestions_questionid",
                        column: x => x.questionid,
                        principalTable: "summaryquestions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    username = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    phone = table.Column<string>(type: "text", nullable: true),
                    role = table.Column<int>(type: "integer", nullable: false),
                    image = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    serial = table.Column<int>(type: "integer", nullable: true),
                    createdbyuserid = table.Column<string>(type: "text", nullable: true),
                    updatebyuserid = table.Column<string>(type: "text", nullable: true),
                    datedeleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.ForeignKey(
                        name: "fk_users_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_users_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_users_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "hiringbudgetcategories",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    hiringstageid = table.Column<string>(type: "text", nullable: false),
                    categorytype = table.Column<string>(type: "text", nullable: false),
                    totalamount = table.Column<decimal>(type: "numeric", nullable: false),
                    totaldurationhours = table.Column<decimal>(type: "numeric", nullable: false),
                    hiringbudgetstageid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_hiringbudgetcategories", x => x.id);
                    table.ForeignKey(
                        name: "fk_hiringbudgetcategories_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_hiringbudgetcategories_hiringbudgetstages_hiringbudgetstage~",
                        column: x => x.hiringbudgetstageid,
                        principalTable: "hiringbudgetstages",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ReportUserTracking",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    reportid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_reportusertracking", x => x.id);
                    table.ForeignKey(
                        name: "fk_reportusertracking_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_reportusertracking_reports_reportid",
                        column: x => x.reportid,
                        principalTable: "Reports",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "requisitionquestions",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    questionid = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    defaulttype = table.Column<bool>(type: "boolean", nullable: false),
                    answer = table.Column<string>(type: "text", nullable: false),
                    requisitionid = table.Column<string>(type: "text", nullable: false),
                    serialno = table.Column<int>(type: "integer", nullable: false),
                    templatequestionid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_requisitionquestions", x => x.id);
                    table.ForeignKey(
                        name: "fk_requisitionquestions_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_requisitionquestions_requisitions_requisitionid",
                        column: x => x.requisitionid,
                        principalTable: "requisitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_requisitionquestions_requisitiontemplatequestions_templateq~",
                        column: x => x.templatequestionid,
                        principalTable: "requisitiontemplatequestions",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "finalsettlements",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: true),
                    amount = table.Column<string>(type: "text", nullable: true),
                    formula = table.Column<string>(type: "text", nullable: true),
                    finalsettlementtemplatetype = table.Column<int>(type: "integer", nullable: false),
                    salarycomponentid = table.Column<string>(type: "text", nullable: true),
                    newcomponentid = table.Column<string>(type: "text", nullable: true),
                    settlementprocesstype = table.Column<int>(type: "integer", nullable: false),
                    condition = table.Column<string>(type: "text", nullable: true),
                    attachments = table.Column<string>(type: "text", nullable: true),
                    fixedcomponentid = table.Column<string>(type: "text", nullable: true),
                    leaveid = table.Column<string>(type: "text", nullable: true),
                    iscopy = table.Column<bool>(type: "boolean", nullable: false),
                    installment = table.Column<string>(type: "text", nullable: true),
                    perdayratepolicy = table.Column<int>(type: "integer", nullable: false),
                    allowancecomponentid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_finalsettlements", x => x.id);
                    table.ForeignKey(
                        name: "fk_finalsettlements_allowancevariables_allowancecomponentid",
                        column: x => x.allowancecomponentid,
                        principalTable: "allowancevariables",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_finalsettlements_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_finalsettlements_fixedcomponents_fixedcomponentid",
                        column: x => x.fixedcomponentid,
                        principalTable: "fixedcomponents",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_finalsettlements_leaves_leaveid",
                        column: x => x.leaveid,
                        principalTable: "leaves",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_finalsettlements_newcomponents_newcomponentid",
                        column: x => x.newcomponentid,
                        principalTable: "newcomponents",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_finalsettlements_salarycomponents_salarycomponentid",
                        column: x => x.salarycomponentid,
                        principalTable: "salarycomponents",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salarytemplatecomponents",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: false),
                    componentid = table.Column<string>(type: "text", nullable: false),
                    isbase = table.Column<bool>(type: "boolean", nullable: false),
                    isfixedamt = table.Column<bool>(type: "boolean", nullable: true),
                    fixedamount = table.Column<double>(type: "double precision", nullable: true),
                    formula = table.Column<string>(type: "text", nullable: true),
                    columnformula = table.Column<string>(type: "text", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    reference = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salarytemplatecomponents", x => x.id);
                    table.ForeignKey(
                        name: "fk_salarytemplatecomponents_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salarytemplatecomponents_salarycomponents_componentid",
                        column: x => x.componentid,
                        principalTable: "salarycomponents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_salarytemplatecomponents_salarytemplates_templateid",
                        column: x => x.templateid,
                        principalTable: "salarytemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    firstname = table.Column<string>(type: "text", nullable: true),
                    lastname = table.Column<string>(type: "text", nullable: true),
                    empfullname = table.Column<string>(type: "text", nullable: true),
                    fathername = table.Column<string>(type: "text", nullable: true),
                    mothername = table.Column<string>(type: "text", nullable: true),
                    employeecode = table.Column<string>(type: "text", nullable: true),
                    epfno = table.Column<string>(type: "text", nullable: true),
                    employeetype = table.Column<string>(type: "text", nullable: true),
                    photopath = table.Column<string>(type: "text", nullable: true),
                    empphoto = table.Column<byte[]>(type: "bytea", nullable: true),
                    empfileextension = table.Column<string>(type: "text", nullable: true),
                    fingerid = table.Column<string>(type: "text", nullable: true),
                    oldfingerid = table.Column<string>(type: "text", nullable: true),
                    joiningdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dob = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    gender = table.Column<string>(type: "text", nullable: true),
                    religion = table.Column<string>(type: "text", nullable: true),
                    meritalstatus = table.Column<string>(type: "text", nullable: true),
                    nationality = table.Column<string>(type: "text", nullable: true),
                    nid = table.Column<string>(type: "text", nullable: true),
                    passportnumber = table.Column<string>(type: "text", nullable: true),
                    passportissuedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    primarymno = table.Column<string>(type: "text", nullable: true),
                    secmno = table.Column<string>(type: "text", nullable: true),
                    emergencycontact = table.Column<string>(type: "text", nullable: true),
                    primaryemail = table.Column<string>(type: "text", nullable: true),
                    secondaryemail = table.Column<string>(type: "text", nullable: true),
                    salaryprofileid = table.Column<int>(type: "integer", nullable: true),
                    bloodgroup = table.Column<string>(type: "text", nullable: true),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    sectionid = table.Column<string>(type: "text", nullable: true),
                    lineid = table.Column<string>(type: "text", nullable: true),
                    floorid = table.Column<string>(type: "text", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    empuserid = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    jobtitle = table.Column<string>(type: "text", nullable: true),
                    location = table.Column<string>(type: "text", nullable: true),
                    empskill = table.Column<string>(type: "text", nullable: true),
                    unitid = table.Column<string>(type: "text", nullable: true),
                    cardno = table.Column<string>(type: "text", nullable: true),
                    rate = table.Column<string>(type: "text", nullable: true),
                    incrementdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    confirmationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    promotiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    shiftid = table.Column<string>(type: "text", nullable: true),
                    subsectionid = table.Column<string>(type: "text", nullable: true),
                    isexpat = table.Column<bool>(type: "boolean", nullable: false),
                    nickname = table.Column<string>(type: "text", nullable: true),
                    empstatus = table.Column<string>(type: "text", nullable: true),
                    parentemployeeid = table.Column<string>(type: "text", nullable: true),
                    probationenddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    title = table.Column<string>(type: "text", nullable: true),
                    region = table.Column<string>(type: "text", nullable: true),
                    fullnameasnid = table.Column<string>(type: "text", nullable: true),
                    releasedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_employees", x => x.id);
                    table.ForeignKey(
                        name: "fk_employees_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_floors_floorid",
                        column: x => x.floorid,
                        principalTable: "floors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_lines_lineid",
                        column: x => x.lineid,
                        principalTable: "lines",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_shifts_shiftid",
                        column: x => x.shiftid,
                        principalTable: "shifts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_subsections_subsectionid",
                        column: x => x.subsectionid,
                        principalTable: "subsections",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employees_units_unitid",
                        column: x => x.unitid,
                        principalTable: "units",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salaryprocesseddata_buyers",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    workingdays = table.Column<int>(type: "integer", nullable: true),
                    paydays = table.Column<int>(type: "integer", nullable: true),
                    emptype = table.Column<string>(type: "text", nullable: true),
                    employeecode = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: false),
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
                    isvisible = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_salaryprocesseddata_buyers", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_floors_floorid",
                        column: x => x.floorid,
                        principalTable: "floors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_lines_lineid",
                        column: x => x.lineid,
                        principalTable: "lines",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_shifts_shiftid",
                        column: x => x.shiftid,
                        principalTable: "shifts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddata_buyers_subsections_subsectionid",
                        column: x => x.subsectionid,
                        principalTable: "subsections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salaryprocesseddatas",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    workingdays = table.Column<int>(type: "integer", nullable: true),
                    paydays = table.Column<int>(type: "integer", nullable: true),
                    emptype = table.Column<string>(type: "text", nullable: true),
                    employeecode = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: false),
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
                    isvisible = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_salaryprocesseddatas", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_floors_floorid",
                        column: x => x.floorid,
                        principalTable: "floors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_lines_lineid",
                        column: x => x.lineid,
                        principalTable: "lines",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_shifts_shiftid",
                        column: x => x.shiftid,
                        principalTable: "shifts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryprocesseddatas_subsections_subsectionid",
                        column: x => x.subsectionid,
                        principalTable: "subsections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "paths",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    careerpathid = table.Column<string>(type: "text", nullable: false),
                    pathname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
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
                    table.PrimaryKey("pk_paths", x => x.id);
                    table.ForeignKey(
                        name: "fk_paths_careerpath_careerpathid",
                        column: x => x.careerpathid,
                        principalTable: "careerpath",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_paths_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "exitinterviewtemplatedetails",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    exitinterviewtemplateid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    attachments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_exitinterviewtemplatedetails", x => x.id);
                    table.ForeignKey(
                        name: "fk_exitinterviewtemplatedetails_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_exitinterviewtemplatedetails_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_exitinterviewtemplatedetails_exitinterviewtemplates_exitint~",
                        column: x => x.exitinterviewtemplateid,
                        principalTable: "exitinterviewtemplates",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "milestones",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    jobdescriptionid = table.Column<string>(type: "text", nullable: true),
                    defaulttype = table.Column<int>(type: "integer", nullable: true),
                    isassignment = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_milestones", x => x.id);
                    table.ForeignKey(
                        name: "fk_milestones_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_milestones_jobdescriptiontemplates_jobdescriptionid",
                        column: x => x.jobdescriptionid,
                        principalTable: "jobdescriptiontemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "applicants",
                columns: table => new
                {
                    applicantid = table.Column<string>(type: "text", nullable: false),
                    firstname = table.Column<string>(type: "text", nullable: true),
                    lastname = table.Column<string>(type: "text", nullable: true),
                    fathername = table.Column<string>(type: "text", nullable: true),
                    mothername = table.Column<string>(type: "text", nullable: true),
                    dob = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    gender = table.Column<string>(type: "text", nullable: true),
                    religion = table.Column<string>(type: "text", nullable: true),
                    maritalstatus = table.Column<string>(type: "text", nullable: true),
                    nationality = table.Column<string>(type: "text", nullable: true),
                    nid = table.Column<string>(type: "text", nullable: true),
                    passportnumber = table.Column<string>(type: "text", nullable: true),
                    passportissuedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    primarymno = table.Column<string>(type: "text", nullable: true),
                    secmno = table.Column<string>(type: "text", nullable: true),
                    emergencycontact = table.Column<string>(type: "text", nullable: true),
                    primaryemail = table.Column<string>(type: "text", nullable: true),
                    passportnumberwithoutunderscores = table.Column<string>(type: "text", nullable: true),
                    jobpostid = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_applicants", x => x.applicantid);
                    table.ForeignKey(
                        name: "fk_applicants_jobposts_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobposts",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "assignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    notice = table.Column<string>(type: "text", nullable: true),
                    duedate = table.Column<DateOnly>(type: "date", nullable: true),
                    assignby = table.Column<string>(type: "text", nullable: true),
                    files = table.Column<string>(type: "text", nullable: true),
                    jobpostid = table.Column<string>(type: "text", nullable: true),
                    isfile = table.Column<bool>(type: "boolean", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_assignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_assignments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_assignments_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_assignments_jobposts_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobposts",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobmilestones",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    jobpostid = table.Column<string>(type: "text", nullable: true),
                    recruitmentvarid = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    defaulttype = table.Column<int>(type: "integer", nullable: true),
                    isassignment = table.Column<bool>(type: "boolean", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_jobmilestones", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobmilestones_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobmilestones_jobposts_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobposts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hiringbudgetitems",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    budgetcategoryid = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    durationhours = table.Column<decimal>(type: "numeric", nullable: false),
                    hiringbudgetcategoryid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_hiringbudgetitems", x => x.id);
                    table.ForeignKey(
                        name: "fk_hiringbudgetitems_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_hiringbudgetitems_hiringbudgetcategories_hiringbudgetcatego~",
                        column: x => x.hiringbudgetcategoryid,
                        principalTable: "hiringbudgetcategories",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "finalsettlementdetails",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    finalsettlementid = table.Column<string>(type: "text", nullable: true),
                    templatename = table.Column<string>(type: "text", nullable: true),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    attachments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_finalsettlementdetails", x => x.id);
                    table.ForeignKey(
                        name: "fk_finalsettlementdetails_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_finalsettlementdetails_finalsettlements_finalsettlementid",
                        column: x => x.finalsettlementid,
                        principalTable: "finalsettlements",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalcycleemployees",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    selfreviewstatus = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    selfsubmittedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_appraisalcycleemployees", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalcycleemployees_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalcycleemployees_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalcycleemployees_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisaldocumentmodules",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    documentname = table.Column<string>(type: "text", nullable: false),
                    userdocument = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_appraisaldocumentmodules", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisaldocumentmodules_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisaldocumentmodules_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisaldocumentmodules_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "appraisalmodulescoredetails",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    reviewerempid = table.Column<string>(type: "text", nullable: true),
                    modulename = table.Column<int>(type: "integer", nullable: false),
                    itemid = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    score = table.Column<double>(type: "double precision", nullable: true),
                    comments = table.Column<string>(type: "text", nullable: true),
                    dategiven = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_appraisalmodulescoredetails", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalmodulescoredetails_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalmodulescoredetails_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalmodulescoredetails_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalmodulescoredetails_employees_reviewerempid",
                        column: x => x.reviewerempid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalreviewerscores",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    reviewerempid = table.Column<string>(type: "text", nullable: true),
                    overallaveragescore = table.Column<double>(type: "double precision", nullable: true),
                    datecalculated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_appraisalreviewerscores", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalreviewerscores_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewerscores_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewerscores_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewerscores_employees_reviewerempid",
                        column: x => x.reviewerempid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "approvallevels",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    levelorder = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    approverid = table.Column<string>(type: "text", nullable: true),
                    approvaltype = table.Column<string>(type: "text", nullable: true),
                    associatedid = table.Column<string>(type: "text", nullable: true),
                    associatedtype = table.Column<string>(type: "text", nullable: true),
                    associatedname = table.Column<string>(type: "text", nullable: true),
                    approvalstepname = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_approvallevels", x => x.id);
                    table.ForeignKey(
                        name: "fk_approvallevels_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_approvallevels_employees_approverid",
                        column: x => x.approverid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "arrear",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    amount = table.Column<string>(type: "text", nullable: true),
                    year = table.Column<string>(type: "text", nullable: true),
                    month = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_arrear", x => x.id);
                    table.ForeignKey(
                        name: "fk_arrear_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_arrear_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "attendancerecords",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    presentdays = table.Column<int>(type: "integer", nullable: true),
                    absentdays = table.Column<int>(type: "integer", nullable: true),
                    weekends = table.Column<int>(type: "integer", nullable: true),
                    latedays = table.Column<int>(type: "integer", nullable: true),
                    holidays = table.Column<int>(type: "integer", nullable: true),
                    leavedays = table.Column<int>(type: "integer", nullable: true),
                    totalworkingdays = table.Column<int>(type: "integer", nullable: true),
                    totallateduration = table.Column<int>(type: "integer", nullable: true),
                    totalovertimeduration = table.Column<int>(type: "integer", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    userremarks = table.Column<string>(type: "text", nullable: true),
                    isfetchfromattendacne = table.Column<bool>(type: "boolean", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_attendancerecords", x => x.id);
                    table.ForeignKey(
                        name: "fk_attendancerecords_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_attendancerecords_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_attendancerecords_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "careerprogress",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    careerpathid = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_careerprogress", x => x.id);
                    table.ForeignKey(
                        name: "fk_careerprogress_careerpath_careerpathid",
                        column: x => x.careerpathid,
                        principalTable: "careerpath",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_careerprogress_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_careerprogress_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "earnedleave",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    empcode = table.Column<string>(type: "text", nullable: true),
                    emptype = table.Column<string>(type: "text", nullable: true),
                    dtjoin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    sectionid = table.Column<string>(type: "text", nullable: true),
                    dtinput = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    prosstype = table.Column<string>(type: "text", nullable: false),
                    paysource = table.Column<string>(type: "text", nullable: false),
                    paymode = table.Column<string>(type: "text", nullable: false),
                    gs = table.Column<decimal>(type: "numeric", nullable: false),
                    bs = table.Column<decimal>(type: "numeric", nullable: false),
                    elyear = table.Column<int>(type: "integer", nullable: false),
                    dteffective = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    serviceage = table.Column<int>(type: "integer", nullable: false),
                    isreleased = table.Column<bool>(type: "boolean", nullable: false),
                    dtreleased = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    present = table.Column<int>(type: "integer", nullable: false),
                    absent = table.Column<int>(type: "integer", nullable: false),
                    cl = table.Column<int>(type: "integer", nullable: false),
                    el = table.Column<int>(type: "integer", nullable: false),
                    sl = table.Column<int>(type: "integer", nullable: false),
                    ml = table.Column<int>(type: "integer", nullable: false),
                    spl = table.Column<int>(type: "integer", nullable: false),
                    hday = table.Column<int>(type: "integer", nullable: false),
                    wday = table.Column<int>(type: "integer", nullable: false),
                    eladjust = table.Column<int>(type: "integer", nullable: false),
                    totalworkday = table.Column<int>(type: "integer", nullable: false),
                    actworkday = table.Column<int>(type: "integer", nullable: false),
                    ttlactworkday = table.Column<int>(type: "integer", nullable: false),
                    elbal = table.Column<decimal>(type: "numeric", nullable: false),
                    prevelbl = table.Column<decimal>(type: "numeric", nullable: false),
                    ttlelbal = table.Column<decimal>(type: "numeric", nullable: false),
                    elavail = table.Column<decimal>(type: "numeric", nullable: false),
                    ttlelavail = table.Column<decimal>(type: "numeric", nullable: false),
                    totalel = table.Column<decimal>(type: "numeric", nullable: false),
                    totalelhalf = table.Column<decimal>(type: "numeric", nullable: false),
                    netelbalcurr = table.Column<decimal>(type: "numeric", nullable: false),
                    elamount = table.Column<decimal>(type: "numeric", nullable: false),
                    netpayable = table.Column<decimal>(type: "numeric", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    tk1000 = table.Column<int>(type: "integer", nullable: false),
                    tk500 = table.Column<int>(type: "integer", nullable: false),
                    tk100 = table.Column<int>(type: "integer", nullable: false),
                    tk50 = table.Column<int>(type: "integer", nullable: false),
                    tk20 = table.Column<int>(type: "integer", nullable: false),
                    tk10 = table.Column<int>(type: "integer", nullable: false),
                    tk5 = table.Column<int>(type: "integer", nullable: false),
                    tk2 = table.Column<int>(type: "integer", nullable: false),
                    tk1 = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_earnedleave", x => x.id);
                    table.ForeignKey(
                        name: "fk_earnedleave_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_earnedleave_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_earnedleave_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_earnedleave_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "emp_sal_components",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    EmployeeId = table.Column<string>(type: "text", nullable: false),
                    SalaryComponentId = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<double>(type: "double precision", nullable: false),
                    EffectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_emp_sal_components", x => x.id);
                    table.ForeignKey(
                        name: "fk_emp_sal_components_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_emp_sal_components_employees_employeeid",
                        column: x => x.EmployeeId,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_emp_sal_components_salarycomponents_salarycomponentid",
                        column: x => x.SalaryComponentId,
                        principalTable: "salarycomponents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_emp_sal_components_salarytemplates_templateid",
                        column: x => x.templateid,
                        principalTable: "salarytemplates",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "emp_sals",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    templateid = table.Column<string>(type: "text", nullable: true),
                    @base = table.Column<double>(name: "base", type: "double precision", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: true),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    final = table.Column<double>(type: "double precision", nullable: true),
                    earn1 = table.Column<double>(type: "double precision", nullable: false),
                    earn2 = table.Column<double>(type: "double precision", nullable: false),
                    earn3 = table.Column<double>(type: "double precision", nullable: false),
                    earn4 = table.Column<double>(type: "double precision", nullable: false),
                    earn5 = table.Column<double>(type: "double precision", nullable: false),
                    earn6 = table.Column<double>(type: "double precision", nullable: false),
                    earn7 = table.Column<double>(type: "double precision", nullable: false),
                    earn8 = table.Column<double>(type: "double precision", nullable: false),
                    earn9 = table.Column<double>(type: "double precision", nullable: false),
                    earn10 = table.Column<double>(type: "double precision", nullable: false),
                    earn11 = table.Column<double>(type: "double precision", nullable: false),
                    earn12 = table.Column<double>(type: "double precision", nullable: false),
                    earn13 = table.Column<double>(type: "double precision", nullable: false),
                    earn14 = table.Column<double>(type: "double precision", nullable: false),
                    earn15 = table.Column<double>(type: "double precision", nullable: false),
                    earn16 = table.Column<double>(type: "double precision", nullable: false),
                    earn17 = table.Column<double>(type: "double precision", nullable: false),
                    earn18 = table.Column<double>(type: "double precision", nullable: false),
                    earn19 = table.Column<double>(type: "double precision", nullable: false),
                    earn20 = table.Column<double>(type: "double precision", nullable: false),
                    earn21 = table.Column<double>(type: "double precision", nullable: false),
                    earn22 = table.Column<double>(type: "double precision", nullable: false),
                    earn23 = table.Column<double>(type: "double precision", nullable: false),
                    earn24 = table.Column<double>(type: "double precision", nullable: false),
                    earn25 = table.Column<double>(type: "double precision", nullable: false),
                    add1 = table.Column<double>(type: "double precision", nullable: false),
                    add2 = table.Column<double>(type: "double precision", nullable: false),
                    add3 = table.Column<double>(type: "double precision", nullable: false),
                    add4 = table.Column<double>(type: "double precision", nullable: false),
                    add5 = table.Column<double>(type: "double precision", nullable: false),
                    add6 = table.Column<double>(type: "double precision", nullable: false),
                    add7 = table.Column<double>(type: "double precision", nullable: false),
                    add8 = table.Column<double>(type: "double precision", nullable: false),
                    add9 = table.Column<double>(type: "double precision", nullable: false),
                    add10 = table.Column<double>(type: "double precision", nullable: false),
                    add11 = table.Column<double>(type: "double precision", nullable: false),
                    add12 = table.Column<double>(type: "double precision", nullable: false),
                    add13 = table.Column<double>(type: "double precision", nullable: false),
                    add14 = table.Column<double>(type: "double precision", nullable: false),
                    add15 = table.Column<double>(type: "double precision", nullable: false),
                    add16 = table.Column<double>(type: "double precision", nullable: false),
                    add17 = table.Column<double>(type: "double precision", nullable: false),
                    add18 = table.Column<double>(type: "double precision", nullable: false),
                    add19 = table.Column<double>(type: "double precision", nullable: false),
                    add20 = table.Column<double>(type: "double precision", nullable: false),
                    add21 = table.Column<double>(type: "double precision", nullable: false),
                    add22 = table.Column<double>(type: "double precision", nullable: false),
                    add23 = table.Column<double>(type: "double precision", nullable: false),
                    add24 = table.Column<double>(type: "double precision", nullable: false),
                    add25 = table.Column<double>(type: "double precision", nullable: false),
                    ded1 = table.Column<double>(type: "double precision", nullable: false),
                    ded2 = table.Column<double>(type: "double precision", nullable: false),
                    ded3 = table.Column<double>(type: "double precision", nullable: false),
                    ded4 = table.Column<double>(type: "double precision", nullable: false),
                    ded5 = table.Column<double>(type: "double precision", nullable: false),
                    ded6 = table.Column<double>(type: "double precision", nullable: false),
                    ded7 = table.Column<double>(type: "double precision", nullable: false),
                    ded8 = table.Column<double>(type: "double precision", nullable: false),
                    ded9 = table.Column<double>(type: "double precision", nullable: false),
                    ded10 = table.Column<double>(type: "double precision", nullable: false),
                    ded11 = table.Column<double>(type: "double precision", nullable: false),
                    ded12 = table.Column<double>(type: "double precision", nullable: false),
                    ded13 = table.Column<double>(type: "double precision", nullable: false),
                    ded14 = table.Column<double>(type: "double precision", nullable: false),
                    ded15 = table.Column<double>(type: "double precision", nullable: false),
                    ded16 = table.Column<double>(type: "double precision", nullable: false),
                    ded17 = table.Column<double>(type: "double precision", nullable: false),
                    ded18 = table.Column<double>(type: "double precision", nullable: false),
                    ded19 = table.Column<double>(type: "double precision", nullable: false),
                    ded20 = table.Column<double>(type: "double precision", nullable: false),
                    ded21 = table.Column<double>(type: "double precision", nullable: false),
                    ded22 = table.Column<double>(type: "double precision", nullable: false),
                    ded23 = table.Column<double>(type: "double precision", nullable: false),
                    ded24 = table.Column<double>(type: "double precision", nullable: false),
                    ded25 = table.Column<double>(type: "double precision", nullable: false),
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
                    table.PrimaryKey("pk_emp_sals", x => x.id);
                    table.ForeignKey(
                        name: "fk_emp_sals_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_emp_sals_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_emp_sals_salarytemplates_templateid",
                        column: x => x.templateid,
                        principalTable: "salarytemplates",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empallowances",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    templatename = table.Column<string>(type: "text", nullable: true),
                    allowanceid = table.Column<string>(type: "text", nullable: false),
                    isfixed = table.Column<bool>(type: "boolean", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: true),
                    formula = table.Column<string>(type: "text", nullable: true),
                    columnformula = table.Column<string>(type: "text", nullable: true),
                    hasallowance = table.Column<bool>(type: "boolean", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    istemplateactive = table.Column<bool>(type: "boolean", nullable: false),
                    activationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivationdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deactivatefrom = table.Column<DateOnly>(type: "date", nullable: true),
                    deactivateto = table.Column<DateOnly>(type: "date", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    reference = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empallowances", x => x.id);
                    table.ForeignKey(
                        name: "fk_empallowances_allowancevariables_allowanceid",
                        column: x => x.allowanceid,
                        principalTable: "allowancevariables",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empallowances_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empallowances_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empattendancebonuss",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    attendancebonusid = table.Column<string>(type: "text", nullable: true),
                    effectivedate = table.Column<DateOnly>(type: "date", nullable: true),
                    reference = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empattendancebonuss", x => x.id);
                    table.ForeignKey(
                        name: "fk_empattendancebonuss_attendancebonussettings_attendancebonus~",
                        column: x => x.attendancebonusid,
                        principalTable: "attendancebonussettings",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empattendancebonuss_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empattendancebonuss_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empcontactinfos",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    firstname = table.Column<string>(type: "text", nullable: false),
                    lastname = table.Column<string>(type: "text", nullable: false),
                    occupation = table.Column<string>(type: "text", nullable: false),
                    dob = table.Column<DateOnly>(type: "date", nullable: false),
                    relationship = table.Column<string>(type: "text", nullable: false),
                    alive = table.Column<bool>(type: "boolean", nullable: false),
                    age = table.Column<int>(type: "integer", nullable: false),
                    photopath = table.Column<string>(type: "text", nullable: true),
                    attachmentpath = table.Column<string>(type: "text", nullable: true),
                    phonenumber = table.Column<string>(type: "text", nullable: true),
                    address = table.Column<string>(type: "text", nullable: true),
                    isprimarynominee = table.Column<bool>(type: "boolean", nullable: false),
                    isnominee = table.Column<bool>(type: "boolean", nullable: false),
                    isemergencycontact = table.Column<bool>(type: "boolean", nullable: false),
                    isprimaryemergencycontact = table.Column<bool>(type: "boolean", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_empcontactinfos", x => x.id);
                    table.ForeignKey(
                        name: "fk_empcontactinfos_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empcontactinfos_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empcontractperiod",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    contractperiod = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: true),
                    contractstartdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    contractenddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    attachments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empcontractperiod", x => x.id);
                    table.ForeignKey(
                        name: "fk_empcontractperiod_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empcontractperiod_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empdocuments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    documentname = table.Column<string>(type: "text", nullable: true),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
                    documentpath = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empdocuments", x => x.id);
                    table.ForeignKey(
                        name: "fk_empdocuments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empdocuments_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empedus",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    subjectname = table.Column<string>(type: "text", nullable: false),
                    institute = table.Column<string>(type: "text", nullable: false),
                    startyear = table.Column<DateOnly>(type: "date", nullable: false),
                    endyear = table.Column<DateOnly>(type: "date", nullable: false),
                    grade = table.Column<string>(type: "text", nullable: false),
                    gradeoutof = table.Column<string>(type: "text", nullable: false),
                    certificationtype = table.Column<int>(type: "integer", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_empedus", x => x.id);
                    table.ForeignKey(
                        name: "fk_empedus_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empedus_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "emphremails",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    hrid = table.Column<string>(type: "text", nullable: true),
                    emails = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_emphremails", x => x.id);
                    table.ForeignKey(
                        name: "fk_emphremails_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_emphremails_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_emphremails_employees_hrid",
                        column: x => x.hrid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empleaveadjusts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    adjusttype = table.Column<string>(type: "text", nullable: false),
                    adjustleaveid = table.Column<string>(type: "text", nullable: false),
                    adjustdate = table.Column<DateOnly>(type: "date", nullable: false),
                    replacedate = table.Column<DateOnly>(type: "date", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_empleaveadjusts", x => x.id);
                    table.ForeignKey(
                        name: "fk_empleaveadjusts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empleaveadjusts_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empleaveadjusts_leaves_adjustleaveid",
                        column: x => x.adjustleaveid,
                        principalTable: "leaves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empleaveavails",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    inputdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    totaldays = table.Column<double>(type: "double precision", nullable: false),
                    fromdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    todate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: false),
                    option = table.Column<string>(type: "text", nullable: false),
                    leavestatus = table.Column<int>(type: "integer", nullable: false),
                    attachdocument = table.Column<string>(type: "text", nullable: true),
                    desklookbyemployeeid = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    leavetypeid = table.Column<string>(type: "text", nullable: false),
                    replacedate = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("pk_empleaveavails", x => x.id);
                    table.ForeignKey(
                        name: "fk_empleaveavails_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empleaveavails_employees_desklookbyemployeeid",
                        column: x => x.desklookbyemployeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empleaveavails_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empleaveavails_leaves_leavetypeid",
                        column: x => x.leavetypeid,
                        principalTable: "leaves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empleavebalances",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    leavetypeid = table.Column<string>(type: "text", nullable: false),
                    available = table.Column<double>(type: "double precision", nullable: false),
                    used = table.Column<double>(type: "double precision", nullable: false),
                    balance = table.Column<double>(type: "double precision", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    ismanualentry = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_empleavebalances", x => x.id);
                    table.ForeignKey(
                        name: "fk_empleavebalances_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empleavebalances_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empleavebalances_leaves_leavetypeid",
                        column: x => x.leavetypeid,
                        principalTable: "leaves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeeaddresses",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    addresstypes = table.Column<int>(type: "integer", nullable: false),
                    apartment = table.Column<string>(type: "text", nullable: false),
                    street = table.Column<string>(type: "text", nullable: false),
                    city = table.Column<string>(type: "text", nullable: false),
                    district = table.Column<string>(type: "text", nullable: false),
                    country = table.Column<string>(type: "text", nullable: false),
                    postal = table.Column<string>(type: "text", nullable: false),
                    fulladdress = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_employeeaddresses", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeeaddresses_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeeaddresses_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeebanks",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    acctype = table.Column<int>(type: "integer", nullable: true),
                    accholdername = table.Column<string>(type: "text", nullable: true),
                    accnumber = table.Column<string>(type: "text", nullable: true),
                    serviceprovider = table.Column<string>(type: "text", nullable: true),
                    expirydate = table.Column<DateOnly>(type: "date", nullable: true),
                    cvv = table.Column<string>(type: "text", nullable: true),
                    bankid = table.Column<string>(type: "text", nullable: true),
                    bankbranchid = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employeebanks", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeebanks_bankbranches_bankbranchid",
                        column: x => x.bankbranchid,
                        principalTable: "bankbranches",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeebanks_banks_bankid",
                        column: x => x.bankid,
                        principalTable: "banks",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeebanks_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeebanks_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeechecklists",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    title = table.Column<string>(type: "text", nullable: true),
                    task = table.Column<string>(type: "text", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    pointofcontact = table.Column<string>(type: "text", nullable: true),
                    pocemail = table.Column<string>(type: "text", nullable: true),
                    indays = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_employeechecklists", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeechecklists_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeechecklists_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeecompetencies",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: false),
                    competencyname = table.Column<string>(type: "text", nullable: false),
                    expectedlevel = table.Column<string>(type: "text", nullable: true),
                    actuallevel = table.Column<string>(type: "text", nullable: true),
                    gapanalysis = table.Column<string>(type: "text", nullable: true),
                    achievementpercentage = table.Column<decimal>(type: "numeric", nullable: true),
                    adminremarks = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    userremarks = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employeecompetencies", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeecompetencies_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeecompetencies_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeecompetencies_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeedisciplines",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: false),
                    disciplinename = table.Column<string>(type: "text", nullable: false),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    employeeresponse = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_employeedisciplines", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeedisciplines_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeedisciplines_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeedisciplines_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeedocuments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
                    declaration = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    sharedbyid = table.Column<string>(type: "text", nullable: true),
                    sharedwith = table.Column<List<string>>(type: "text[]", nullable: true),
                    originaldocumentid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employeedocuments", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeedocuments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeedocuments_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeedocuments_employees_sharedbyid",
                        column: x => x.sharedbyid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeesummaries",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: false),
                    reviewerid = table.Column<string>(type: "text", nullable: false),
                    questiontext = table.Column<string>(type: "text", nullable: false),
                    responsetext = table.Column<string>(type: "text", nullable: true),
                    isvisibletoemp = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_employeesummaries", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeesummaries_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeesummaries_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeesummaries_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeesummaries_employees_reviewerid",
                        column: x => x.reviewerid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeetaxs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    taxyear = table.Column<string>(type: "text", nullable: true),
                    tinnumber = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    returnsubmit = table.Column<bool>(type: "boolean", nullable: true),
                    returnsubmitdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    acknowledgmentsliprecdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    taxcertificatereceive = table.Column<bool>(type: "boolean", nullable: true),
                    taxapplicable = table.Column<bool>(type: "boolean", nullable: true),
                    taxextension = table.Column<bool>(type: "boolean", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employeetaxs", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeetaxs_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeetaxs_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeeteams",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    memberid = table.Column<string>(type: "text", nullable: false),
                    joineddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isteamhead = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_employeeteams", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeeteams_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeeteams_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeeteams_employees_memberid",
                        column: x => x.memberid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeetraining",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    trainingid = table.Column<string>(type: "text", nullable: false),
                    progress = table.Column<double>(type: "double precision", nullable: false),
                    status = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    summary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    rating = table.Column<int>(type: "integer", nullable: true),
                    certificate = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    completiontime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_employeetraining", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeetraining_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeetraining_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeetraining_training_trainingid",
                        column: x => x.trainingid,
                        principalTable: "training",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empovertimes",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    isfixed = table.Column<bool>(type: "boolean", nullable: true),
                    otamount = table.Column<double>(type: "double precision", nullable: true),
                    otformula = table.Column<string>(type: "text", nullable: true),
                    otcolumnformula = table.Column<string>(type: "text", nullable: true),
                    isotactive = table.Column<bool>(type: "boolean", nullable: false),
                    effectiveactivedate = table.Column<DateOnly>(type: "date", nullable: true),
                    effectiveinactivedate = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("pk_empovertimes", x => x.id);
                    table.ForeignKey(
                        name: "fk_empovertimes_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empovertimes_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empprovidentfunds",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_empprovidentfunds", x => x.id);
                    table.ForeignKey(
                        name: "fk_empprovidentfunds_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empprovidentfunds_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "empreleases",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    releasedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    releasetype = table.Column<string>(type: "text", nullable: true),
                    lastpresentdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    submitdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    resignletter = table.Column<string>(type: "text", nullable: true),
                    supportingdocuments = table.Column<string>(type: "text", nullable: true),
                    servicelength = table.Column<string>(type: "text", nullable: true),
                    noticedayserved = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empreleases", x => x.id);
                    table.ForeignKey(
                        name: "fk_empreleases_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empreleases_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empresources",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resourcename = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    onboardingtask = table.Column<string>(type: "text", nullable: true),
                    documentfilepath = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empresources", x => x.id);
                    table.ForeignKey(
                        name: "fk_empresources_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empresources_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empsalarys",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    grosssalary = table.Column<double>(type: "double precision", nullable: false),
                    minsalary = table.Column<double>(type: "double precision", nullable: false),
                    maxsalary = table.Column<double>(type: "double precision", nullable: false),
                    departmentid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empsalarys", x => x.id);
                    table.ForeignKey(
                        name: "fk_empsalarys_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empsalarys_departments_departmentid",
                        column: x => x.departmentid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empsalarys_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empsalarys_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empskillperformances",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    skillid = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    admincomments = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    employeeoutcome = table.Column<string>(type: "text", nullable: true),
                    applicable = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empskillperformances", x => x.id);
                    table.ForeignKey(
                        name: "fk_empskillperformances_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empskillperformances_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empskillperformances_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empskillperformances_skillmasters_skillid",
                        column: x => x.skillid,
                        principalTable: "skillmasters",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empverifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: true),
                    isrequired = table.Column<bool>(type: "boolean", nullable: false),
                    isverified = table.Column<bool>(type: "boolean", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_empverifications", x => x.id);
                    table.ForeignKey(
                        name: "fk_empverifications_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empverifications_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empweekdays",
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
                    empid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_empweekdays", x => x.id);
                    table.ForeignKey(
                        name: "fk_empweekdays_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empweekdays_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exitinterviews",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    textanswer = table.Column<string>(type: "text", nullable: true),
                    selectedoptions = table.Column<List<string>>(type: "text[]", nullable: true),
                    examinerid = table.Column<string>(type: "text", nullable: false),
                    exitinterviewtemplateid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_exitinterviews", x => x.id);
                    table.ForeignKey(
                        name: "fk_exitinterviews_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_exitinterviews_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_exitinterviews_employees_examinerid",
                        column: x => x.examinerid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_exitinterviews_exitinterviewtemplates_exitinterviewtemplate~",
                        column: x => x.exitinterviewtemplateid,
                        principalTable: "exitinterviewtemplates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "expatdocuments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    expattype = table.Column<string>(type: "text", nullable: true),
                    isrequired = table.Column<bool>(type: "boolean", nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    expirydate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    filepath = table.Column<string>(type: "text", nullable: true),
                    noticeperiod = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_expatdocuments", x => x.id);
                    table.ForeignKey(
                        name: "fk_expatdocuments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_expatdocuments_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "feedbacks",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    givenbyempid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: false),
                    comments = table.Column<string>(type: "text", nullable: true),
                    isempfeedback = table.Column<bool>(type: "boolean", nullable: false),
                    isreviewerfeedback = table.Column<bool>(type: "boolean", nullable: false),
                    ispublicfeedback = table.Column<bool>(type: "boolean", nullable: false),
                    isanonymousfeedback = table.Column<bool>(type: "boolean", nullable: false),
                    feedbacktype = table.Column<int>(type: "integer", nullable: true),
                    dategiven = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rating = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_feedbacks", x => x.id);
                    table.ForeignKey(
                        name: "fk_feedbacks_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_feedbacks_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_feedbacks_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_feedbacks_employees_givenbyempid",
                        column: x => x.givenbyempid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "festivalbonusprocessdatas",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    variabledataid = table.Column<string>(type: "text", nullable: true),
                    servicelength = table.Column<string>(type: "text", nullable: true),
                    bonusdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    salarytype = table.Column<int>(type: "integer", nullable: false),
                    percentage = table.Column<string>(type: "text", nullable: true),
                    festivalbonusamount = table.Column<string>(type: "text", nullable: true),
                    servicelengthrange = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_festivalbonusprocessdatas", x => x.id);
                    table.ForeignKey(
                        name: "fk_festivalbonusprocessdatas_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_festivalbonusprocessdatas_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_festivalbonusprocessdatas_variabledata_variabledataid",
                        column: x => x.variabledataid,
                        principalTable: "variabledata",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "fixedattendances",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    shiftid = table.Column<string>(type: "text", nullable: false),
                    punchdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    timein = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    timeout = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    status = table.Column<string>(type: "text", nullable: true),
                    remark = table.Column<string>(type: "text", nullable: true),
                    overtime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    state = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_fixedattendances", x => x.id);
                    table.ForeignKey(
                        name: "fk_fixedattendances_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_fixedattendances_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_fixedattendances_shifts_shiftid",
                        column: x => x.shiftid,
                        principalTable: "shifts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "goalemps",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    taskname = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    progress = table.Column<int>(type: "integer", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    employeeoutcome = table.Column<string>(type: "text", nullable: true),
                    gapanalysis = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_goalemps", x => x.id);
                    table.ForeignKey(
                        name: "fk_goalemps_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_goalemps_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_goalemps_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "handovertemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    desigid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    iscopy = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_handovertemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_handovertemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handovertemplates_designations_desigid",
                        column: x => x.desigid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handovertemplates_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "increments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    effectivedate = table.Column<DateOnly>(type: "date", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    isamount = table.Column<bool>(type: "boolean", nullable: false),
                    ispercentage = table.Column<bool>(type: "boolean", nullable: false),
                    isbulk = table.Column<bool>(type: "boolean", nullable: true),
                    amount = table.Column<double>(type: "double precision", nullable: false),
                    percentage = table.Column<double>(type: "double precision", nullable: true),
                    oldbase = table.Column<double>(type: "double precision", nullable: true),
                    newbase = table.Column<double>(type: "double precision", nullable: true),
                    finalsalary = table.Column<double>(type: "double precision", nullable: true),
                    olddesignationid = table.Column<string>(type: "text", nullable: true),
                    newdesignationid = table.Column<string>(type: "text", nullable: true),
                    oldsectionid = table.Column<string>(type: "text", nullable: true),
                    newsectionid = table.Column<string>(type: "text", nullable: true),
                    oldemployeetype = table.Column<string>(type: "text", nullable: true),
                    newemployeetype = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_increments", x => x.id);
                    table.ForeignKey(
                        name: "fk_increments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_increments_designations_newdesignationid",
                        column: x => x.newdesignationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_increments_designations_olddesignationid",
                        column: x => x.olddesignationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_increments_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_increments_sections_newsectionid",
                        column: x => x.newsectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_increments_sections_oldsectionid",
                        column: x => x.oldsectionid,
                        principalTable: "sections",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "kpiemployees",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    kpiid = table.Column<string>(type: "text", nullable: false),
                    kraid = table.Column<string>(type: "text", nullable: true),
                    targetvalue = table.Column<decimal>(type: "numeric", nullable: true),
                    actualvalue = table.Column<decimal>(type: "numeric", nullable: true),
                    achievementpercentage = table.Column<decimal>(type: "numeric", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    admincomments = table.Column<string>(type: "text", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_kpiemployees", x => x.id);
                    table.ForeignKey(
                        name: "fk_kpiemployees_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kpiemployees_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kpiemployees_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_kpiemployees_kpimasters_kpiid",
                        column: x => x.kpiid,
                        principalTable: "kpimasters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "kraemps",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    kraid = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: true),
                    adminexpectation = table.Column<string>(type: "text", nullable: true),
                    employeeoutcome = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    employeeremarks = table.Column<string>(type: "text", nullable: true),
                    completionstatus = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_kraemps", x => x.id);
                    table.ForeignKey(
                        name: "fk_kraemps_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kraemps_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kraemps_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kraemps_kramasters_kraid",
                        column: x => x.kraid,
                        principalTable: "kramasters",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "loanrequests",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    loansetupid = table.Column<string>(type: "text", nullable: true),
                    installment = table.Column<int>(type: "integer", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    totalloan = table.Column<double>(type: "double precision", nullable: true),
                    totalinterest = table.Column<double>(type: "double precision", nullable: true),
                    monthlyinterest = table.Column<double>(type: "double precision", nullable: true),
                    monthlypayment = table.Column<double>(type: "double precision", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
                    payback = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    inspaymentmethod = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_loanrequests", x => x.id);
                    table.ForeignKey(
                        name: "fk_loanrequests_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanrequests_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanrequests_loansetups_loansetupid",
                        column: x => x.loansetupid,
                        principalTable: "loansetups",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "offboarddocs",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    doctype = table.Column<string>(type: "text", nullable: false),
                    docpath = table.Column<string>(type: "text", nullable: false),
                    paydate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("pk_offboarddocs", x => x.id);
                    table.ForeignKey(
                        name: "fk_offboarddocs_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_offboarddocs_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "offboardingchecklists",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: true),
                    task = table.Column<string>(type: "text", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    pointofcontact = table.Column<string>(type: "text", nullable: true),
                    pocemail = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    employeeid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_offboardingchecklists", x => x.id);
                    table.ForeignKey(
                        name: "fk_offboardingchecklists_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_offboardingchecklists_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_offboardingchecklists_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "productionrecords",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    productionitem = table.Column<string>(type: "text", nullable: false),
                    unittype = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<decimal>(type: "numeric", nullable: false),
                    targetunits = table.Column<int>(type: "integer", nullable: true),
                    targetefficiency = table.Column<decimal>(type: "numeric", nullable: true),
                    unitsproduced = table.Column<int>(type: "integer", nullable: true),
                    efficiencyrate = table.Column<decimal>(type: "numeric", nullable: true),
                    achievementpercentage = table.Column<decimal>(type: "numeric", nullable: true),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    admindocument = table.Column<string>(type: "text", nullable: true),
                    userdocument = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    adminremarks = table.Column<string>(type: "text", nullable: true),
                    employeecomments = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_productionrecords", x => x.id);
                    table.ForeignKey(
                        name: "fk_productionrecords_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_productionrecords_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_productionrecords_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "projectcontributors",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    projectappraisalid = table.Column<string>(type: "text", nullable: false),
                    contributorid = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    contributiondescription = table.Column<string>(type: "text", nullable: true),
                    deliverables = table.Column<string>(type: "text", nullable: true),
                    taskscompleted = table.Column<string>(type: "text", nullable: true),
                    effortpercentage = table.Column<decimal>(type: "numeric", nullable: true),
                    hoursworked = table.Column<decimal>(type: "numeric", nullable: true),
                    skillsapplied = table.Column<string>(type: "text", nullable: true),
                    contributordocuments = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_projectcontributors", x => x.id);
                    table.ForeignKey(
                        name: "fk_projectcontributors_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_projectcontributors_employees_contributorid",
                        column: x => x.contributorid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_projectcontributors_projectappraisals_projectappraisalid",
                        column: x => x.projectappraisalid,
                        principalTable: "projectappraisals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rawdatauploadapp",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    cardno = table.Column<string>(type: "text", nullable: true),
                    punchdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    punchtime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    qrdata = table.Column<string>(type: "text", nullable: true),
                    imei = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    latitude = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    longitude = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    locationname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    picback = table.Column<string>(type: "text", nullable: true),
                    picfront = table.Column<string>(type: "text", nullable: true),
                    ischeckin = table.Column<bool>(type: "boolean", nullable: true),
                    isappcheckin = table.Column<bool>(type: "boolean", nullable: true),
                    isappcheckout = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_rawdatauploadapp", x => x.id);
                    table.ForeignKey(
                        name: "fk_rawdatauploadapp_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_rawdatauploadapp_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "rawdatauploads",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    cardno = table.Column<string>(type: "text", nullable: true),
                    punchdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    punchtime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deviceno = table.Column<string>(type: "text", nullable: true),
                    devicetype = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    datasource = table.Column<string>(type: "text", nullable: true),
                    countryoforigin = table.Column<string>(type: "text", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rawdatauploads", x => x.id);
                    table.ForeignKey(
                        name: "fk_rawdatauploads_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_rawdatauploads_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "resignrequests",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    resigndate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    lastworkday = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    resignationreason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    resignletter = table.Column<string>(type: "text", nullable: false),
                    documentpath = table.Column<string>(type: "text", nullable: false),
                    submitdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("pk_resignrequests", x => x.id);
                    table.ForeignKey(
                        name: "fk_resignrequests_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_resignrequests_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "salaryholds",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: true),
                    startdate = table.Column<DateOnly>(type: "date", nullable: false),
                    enddate = table.Column<DateOnly>(type: "date", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: true),
                    reference = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salaryholds", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryholds_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryholds_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salaryimpacts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    impacttype = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_salaryimpacts", x => x.id);
                    table.ForeignKey(
                        name: "fk_salaryimpacts_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryimpacts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salaryimpacts_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "shiftadjusts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    fromdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    todate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    shiftid = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("pk_shiftadjusts", x => x.id);
                    table.ForeignKey(
                        name: "fk_shiftadjusts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_shiftadjusts_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_shiftadjusts_shifts_shiftid",
                        column: x => x.shiftid,
                        principalTable: "shifts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trainingmodulestatus",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    trainingmoduleid = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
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
                    table.PrimaryKey("pk_trainingmodulestatus", x => x.id);
                    table.ForeignKey(
                        name: "fk_trainingmodulestatus_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_trainingmodulestatus_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_trainingmodulestatus_trainingmodule_trainingmoduleid",
                        column: x => x.trainingmoduleid,
                        principalTable: "trainingmodule",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "userhandovertemplates",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    desigid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_userhandovertemplates", x => x.id);
                    table.ForeignKey(
                        name: "fk_userhandovertemplates_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandovertemplates_designations_desigid",
                        column: x => x.desigid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandovertemplates_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "useroffboardchecklists",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: true),
                    title = table.Column<string>(type: "text", nullable: true),
                    task = table.Column<string>(type: "text", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    pointofcontact = table.Column<string>(type: "text", nullable: true),
                    pocemail = table.Column<string>(type: "text", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_useroffboardchecklists", x => x.id);
                    table.ForeignKey(
                        name: "fk_useroffboardchecklists_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_useroffboardchecklists_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_useroffboardchecklists_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employeecareerpath",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    pathid = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    start_time = table.Column<string>(type: "text", nullable: false),
                    end_time = table.Column<string>(type: "text", nullable: false),
                    careerpathid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employeecareerpath", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeecareerpath_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeecareerpath_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeecareerpath_paths_careerpathid",
                        column: x => x.careerpathid,
                        principalTable: "paths",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobapplications",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    jobpostid = table.Column<string>(type: "text", nullable: true),
                    applicantid = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    university = table.Column<string>(type: "text", nullable: true),
                    phonenumber = table.Column<string>(type: "text", nullable: true),
                    skills = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true),
                    currentlocation = table.Column<string>(type: "text", nullable: true),
                    applyingposition = table.Column<string>(type: "text", nullable: true),
                    experience = table.Column<string>(type: "text", nullable: true),
                    linkedinprofilelink = table.Column<string>(type: "text", nullable: true),
                    previousjobcompanyname = table.Column<string>(type: "text", nullable: true),
                    currentsalary = table.Column<string>(type: "text", nullable: true),
                    expectedsalary = table.Column<string>(type: "text", nullable: true),
                    coverletter = table.Column<string>(type: "text", nullable: true),
                    howdidyouknow = table.Column<string>(type: "text", nullable: true),
                    resumeurl = table.Column<string>(type: "text", nullable: true),
                    govtidurl = table.Column<string>(type: "text", nullable: true),
                    certificateurl = table.Column<string>(type: "text", nullable: true),
                    transcripturl = table.Column<string>(type: "text", nullable: true),
                    ssccertificateurl = table.Column<string>(type: "text", nullable: true),
                    hsccertificateurl = table.Column<string>(type: "text", nullable: true),
                    msccertificateurl = table.Column<string>(type: "text", nullable: true),
                    bsccertificateurl = table.Column<string>(type: "text", nullable: true),
                    offerletterurl = table.Column<string>(type: "text", nullable: true),
                    reasonforrejecting = table.Column<string>(type: "text", nullable: true),
                    dateapplied = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    responsedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    theinterviewprocesswas = table.Column<string>(type: "text", nullable: true),
                    didyourinterviewstartontime = table.Column<string>(type: "text", nullable: true),
                    theinterviewerswere = table.Column<string>(type: "text", nullable: true),
                    anysuggestion = table.Column<string>(type: "text", nullable: true),
                    rating = table.Column<int>(type: "integer", nullable: true),
                    interviewsurvey = table.Column<bool>(type: "boolean", nullable: false),
                    offerletter = table.Column<string>(type: "text", nullable: true),
                    prefixid = table.Column<string>(type: "text", nullable: true),
                    prefix = table.Column<string>(type: "text", nullable: true),
                    photopath = table.Column<string>(type: "text", nullable: true),
                    documents = table.Column<string>(type: "text", nullable: false),
                    optionaldocs = table.Column<string>(type: "text", nullable: true),
                    offerlettervalidity = table.Column<DateOnly>(type: "date", nullable: true),
                    interviewdate = table.Column<DateOnly>(type: "date", nullable: true),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_jobapplications", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobapplications_applicants_applicantid",
                        column: x => x.applicantid,
                        principalTable: "applicants",
                        principalColumn: "applicantid");
                    table.ForeignKey(
                        name: "fk_jobapplications_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobapplications_jobposts_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobposts",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "resumes",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    applicantid = table.Column<string>(type: "text", nullable: false),
                    fullname = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    phone = table.Column<string>(type: "text", nullable: false),
                    address = table.Column<string>(type: "text", nullable: false),
                    summary = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resumes", x => x.id);
                    table.ForeignKey(
                        name: "fk_resumes_applicants_applicantid",
                        column: x => x.applicantid,
                        principalTable: "applicants",
                        principalColumn: "applicantid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "applicantsassignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    applicantid = table.Column<string>(type: "text", nullable: true),
                    assignmentid = table.Column<string>(type: "text", nullable: true),
                    companyid = table.Column<string>(type: "text", nullable: true),
                    jobpostid = table.Column<string>(type: "text", nullable: true),
                    uploadedfilepath = table.Column<string>(type: "text", nullable: true),
                    issubmitted = table.Column<bool>(type: "boolean", nullable: false),
                    isstarted = table.Column<bool>(type: "boolean", nullable: false),
                    isapproved = table.Column<bool>(type: "boolean", nullable: false),
                    submissiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    serial = table.Column<int>(type: "integer", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    obtained = table.Column<int>(type: "integer", nullable: false),
                    total = table.Column<int>(type: "integer", nullable: false),
                    isdelete = table.Column<bool>(type: "boolean", nullable: true),
                    dateadded = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dateupdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_applicantsassignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_applicantsassignments_applicants_applicantid",
                        column: x => x.applicantid,
                        principalTable: "applicants",
                        principalColumn: "applicantid");
                    table.ForeignKey(
                        name: "fk_applicantsassignments_assignments_assignmentid",
                        column: x => x.assignmentid,
                        principalTable: "assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_applicantsassignments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_applicantsassignments_jobposts_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobposts",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "applicantapplicationstatus",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    applicantid = table.Column<string>(type: "text", nullable: true),
                    milestoneid = table.Column<string>(type: "text", nullable: false),
                    jobpostid = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
                    updatedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    recruitmentvarid = table.Column<string>(type: "text", nullable: false),
                    serial = table.Column<int>(type: "integer", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_applicantapplicationstatus", x => x.id);
                    table.ForeignKey(
                        name: "fk_applicantapplicationstatus_applicants_applicantid",
                        column: x => x.applicantid,
                        principalTable: "applicants",
                        principalColumn: "applicantid");
                    table.ForeignKey(
                        name: "fk_applicantapplicationstatus_jobmilestones_milestoneid",
                        column: x => x.milestoneid,
                        principalTable: "jobmilestones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_applicantapplicationstatus_jobposts_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobposts",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "appraisalreviewers",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    appraisalcycleid = table.Column<string>(type: "text", nullable: true),
                    appraisalcycleemployeeid = table.Column<string>(type: "text", nullable: true),
                    empid = table.Column<string>(type: "text", nullable: true),
                    reviewerempid = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_appraisalreviewers", x => x.id);
                    table.ForeignKey(
                        name: "fk_appraisalreviewers_appraisalcycleemployees_appraisalcycleem~",
                        column: x => x.appraisalcycleemployeeid,
                        principalTable: "appraisalcycleemployees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewers_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewers_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewers_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_appraisalreviewers_employees_reviewerempid",
                        column: x => x.reviewerempid,
                        principalTable: "employees",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "empparentalleaves",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    leavehistoryid = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    sectionid = table.Column<string>(type: "text", nullable: false),
                    inputdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fromdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    todate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    totalday = table.Column<double>(type: "double precision", nullable: false),
                    leavetype = table.Column<string>(type: "text", nullable: false),
                    leaveapplicationcount = table.Column<double>(type: "double precision", nullable: false),
                    empname = table.Column<string>(type: "text", nullable: false),
                    sectionname = table.Column<string>(type: "text", nullable: false),
                    empcode = table.Column<string>(type: "text", nullable: false),
                    gs = table.Column<decimal>(type: "numeric", nullable: false),
                    bs = table.Column<decimal>(type: "numeric", nullable: false),
                    firstsalmonth = table.Column<string>(type: "text", nullable: true),
                    secondsalmonth = table.Column<string>(type: "text", nullable: true),
                    thirdsalmonth = table.Column<string>(type: "text", nullable: true),
                    firstamt = table.Column<decimal>(type: "numeric", nullable: false),
                    secondamt = table.Column<decimal>(type: "numeric", nullable: false),
                    thirdamt = table.Column<decimal>(type: "numeric", nullable: false),
                    firstdays = table.Column<float>(type: "real", nullable: false),
                    seconddays = table.Column<float>(type: "real", nullable: false),
                    thirddays = table.Column<float>(type: "real", nullable: false),
                    ttldays = table.Column<float>(type: "real", nullable: false),
                    firstpayment = table.Column<decimal>(type: "numeric", nullable: false),
                    lastpayment = table.Column<decimal>(type: "numeric", nullable: false),
                    ttlamount = table.Column<decimal>(type: "numeric", nullable: false),
                    otherbonus = table.Column<decimal>(type: "numeric", nullable: false),
                    otherdeduct = table.Column<decimal>(type: "numeric", nullable: false),
                    netpayable = table.Column<decimal>(type: "numeric", nullable: false),
                    firstpaid = table.Column<bool>(type: "boolean", nullable: false),
                    lastpaid = table.Column<bool>(type: "boolean", nullable: false),
                    nopay = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_empparentalleaves", x => x.id);
                    table.ForeignKey(
                        name: "fk_empparentalleaves_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_empparentalleaves_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empparentalleaves_empleaveavails_leavehistoryid",
                        column: x => x.leavehistoryid,
                        principalTable: "empleaveavails",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empparentalleaves_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empparentalleaves_sections_sectionid",
                        column: x => x.sectionid,
                        principalTable: "sections",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "settlement_process_datas",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    empreleaseid = table.Column<string>(type: "text", nullable: true),
                    salaryprocesseddataid = table.Column<string>(type: "text", nullable: true),
                    finalsettlementid = table.Column<string>(type: "text", nullable: true),
                    month = table.Column<string>(type: "text", nullable: true),
                    year = table.Column<string>(type: "text", nullable: true),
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
                    totaladdition = table.Column<string>(type: "text", nullable: true),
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
                    componentmappings = table.Column<string>(type: "text", nullable: true),
                    componentdays = table.Column<string>(type: "text", nullable: true),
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
                    attnallowdetails = table.Column<string>(type: "text", nullable: true),
                    totaldeduction = table.Column<string>(type: "text", nullable: true),
                    netamount = table.Column<string>(type: "text", nullable: true),
                    installment = table.Column<string>(type: "text", nullable: true),
                    paymentdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ispaid = table.Column<bool>(type: "boolean", nullable: true),
                    isedited = table.Column<bool>(type: "boolean", nullable: true),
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
                    table.PrimaryKey("pk_settlement_process_datas", x => x.id);
                    table.ForeignKey(
                        name: "fk_settlement_process_datas_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_settlement_process_datas_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_settlement_process_datas_empreleases_empreleaseid",
                        column: x => x.empreleaseid,
                        principalTable: "empreleases",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_settlement_process_datas_finalsettlements_finalsettlementid",
                        column: x => x.finalsettlementid,
                        principalTable: "finalsettlements",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_settlement_process_datas_salaryprocesseddatas_salaryprocess~",
                        column: x => x.salaryprocesseddataid,
                        principalTable: "salaryprocesseddatas",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "handoverdepartments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    deptid = table.Column<string>(type: "text", nullable: true),
                    handovertemplateid = table.Column<string>(type: "text", nullable: true),
                    handovertoid = table.Column<string>(type: "text", nullable: true),
                    deadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    handoverdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("pk_handoverdepartments", x => x.id);
                    table.ForeignKey(
                        name: "fk_handoverdepartments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handoverdepartments_departments_deptid",
                        column: x => x.deptid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handoverdepartments_employees_handovertoid",
                        column: x => x.handovertoid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handoverdepartments_handovertemplates_handovertemplateid",
                        column: x => x.handovertemplateid,
                        principalTable: "handovertemplates",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "handovertemplatedetails",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    handovertemplateid = table.Column<string>(type: "text", nullable: true),
                    designationid = table.Column<string>(type: "text", nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    effectivedate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    attachments = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_handovertemplatedetails", x => x.id);
                    table.ForeignKey(
                        name: "fk_handovertemplatedetails_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handovertemplatedetails_designations_designationid",
                        column: x => x.designationid,
                        principalTable: "designations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_handovertemplatedetails_handovertemplates_handovertemplateid",
                        column: x => x.handovertemplateid,
                        principalTable: "handovertemplates",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "kravsgoals",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    kraid = table.Column<string>(type: "text", nullable: true),
                    goalid = table.Column<string>(type: "text", nullable: true),
                    weightage = table.Column<double>(type: "double precision", nullable: true),
                    progress = table.Column<double>(type: "double precision", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_kravsgoals", x => x.id);
                    table.ForeignKey(
                        name: "fk_kravsgoals_appraisalcycles_appraisalcycleid",
                        column: x => x.appraisalcycleid,
                        principalTable: "appraisalcycles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kravsgoals_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kravsgoals_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kravsgoals_goalemps_goalid",
                        column: x => x.goalid,
                        principalTable: "goalemps",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_kravsgoals_kraemps_kraid",
                        column: x => x.kraid,
                        principalTable: "kraemps",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "loanmains",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    loanrequestid = table.Column<string>(type: "text", nullable: true),
                    loaninstallmentid = table.Column<string>(type: "text", nullable: true),
                    empsalcomponentid = table.Column<string>(type: "text", nullable: true),
                    salarysetupid = table.Column<string>(type: "text", nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closedon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    remainingamount = table.Column<double>(type: "double precision", nullable: true),
                    repaidamount = table.Column<double>(type: "double precision", nullable: true),
                    totalloan = table.Column<double>(type: "double precision", nullable: true),
                    insnumber = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("pk_loanmains", x => x.id);
                    table.ForeignKey(
                        name: "fk_loanmains_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanmains_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanmains_loanrequests_loanrequestid",
                        column: x => x.loanrequestid,
                        principalTable: "loanrequests",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "userhandoverdepartments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    deptid = table.Column<string>(type: "text", nullable: true),
                    handovertemplateid = table.Column<string>(type: "text", nullable: true),
                    handovertoid = table.Column<string>(type: "text", nullable: true),
                    deadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    handoverdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("pk_userhandoverdepartments", x => x.id);
                    table.ForeignKey(
                        name: "fk_userhandoverdepartments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandoverdepartments_departments_deptid",
                        column: x => x.deptid,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandoverdepartments_employees_handovertoid",
                        column: x => x.handovertoid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandoverdepartments_userhandovertemplates_handovertempl~",
                        column: x => x.handovertemplateid,
                        principalTable: "userhandovertemplates",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "certifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resumeid = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    issuingorganization = table.Column<string>(type: "text", nullable: false),
                    dateissued = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    dateexpiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_certifications", x => x.id);
                    table.ForeignKey(
                        name: "fk_certifications_resumes_resumeid",
                        column: x => x.resumeid,
                        principalTable: "resumes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "educations",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resumeid = table.Column<string>(type: "text", nullable: false),
                    institution = table.Column<string>(type: "text", nullable: false),
                    degree = table.Column<string>(type: "text", nullable: false),
                    fieldofstudy = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_educations", x => x.id);
                    table.ForeignKey(
                        name: "fk_educations_resumes_resumeid",
                        column: x => x.resumeid,
                        principalTable: "resumes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resumeid = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_projects", x => x.id);
                    table.ForeignKey(
                        name: "fk_projects_resumes_resumeid",
                        column: x => x.resumeid,
                        principalTable: "resumes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "skills",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resumeid = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    proficiency = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_skills", x => x.id);
                    table.ForeignKey(
                        name: "fk_skills_resumes_resumeid",
                        column: x => x.resumeid,
                        principalTable: "resumes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "workexperiences",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    resumeid = table.Column<string>(type: "text", nullable: false),
                    company = table.Column<string>(type: "text", nullable: false),
                    position = table.Column<string>(type: "text", nullable: false),
                    startdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    enddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_workexperiences", x => x.id);
                    table.ForeignKey(
                        name: "fk_workexperiences_resumes_resumeid",
                        column: x => x.resumeid,
                        principalTable: "resumes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "handoverstage",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    stagetype = table.Column<string>(type: "text", nullable: true),
                    handoverdepartmentsid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_handoverstage", x => x.id);
                    table.ForeignKey(
                        name: "fk_handoverstage_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handoverstage_handoverdepartments_handoverdepartmentsid",
                        column: x => x.handoverdepartmentsid,
                        principalTable: "handoverdepartments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "employeesalarycomponents",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    employeeid = table.Column<string>(type: "text", nullable: false),
                    salarycomponentid = table.Column<string>(type: "text", nullable: false),
                    amount = table.Column<double>(type: "double precision", nullable: false),
                    inputdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    remarks = table.Column<string>(type: "text", nullable: true),
                    loanmainid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_employeesalarycomponents", x => x.id);
                    table.ForeignKey(
                        name: "fk_employeesalarycomponents_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeesalarycomponents_employees_employeeid",
                        column: x => x.employeeid,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_employeesalarycomponents_loanmains_loanmainid",
                        column: x => x.loanmainid,
                        principalTable: "loanmains",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_employeesalarycomponents_salarycomponents_salarycomponentid",
                        column: x => x.salarycomponentid,
                        principalTable: "salarycomponents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "loaninstallments",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    loanmainid = table.Column<string>(type: "text", nullable: true),
                    installmentnumber = table.Column<int>(type: "integer", nullable: false),
                    installmentstartdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    installmentenddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    installmentamount = table.Column<double>(type: "double precision", nullable: false),
                    instamountpermonth = table.Column<double>(type: "double precision", nullable: false),
                    loanprocessdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ispaid = table.Column<bool>(type: "boolean", nullable: false),
                    paidon = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
                    inspaymethod = table.Column<string>(type: "text", nullable: true),
                    ispenaltyapplied = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_loaninstallments", x => x.id);
                    table.ForeignKey(
                        name: "fk_loaninstallments_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loaninstallments_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loaninstallments_loanmains_loanmainid",
                        column: x => x.loanmainid,
                        principalTable: "loanmains",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "loanreturns",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    loanmainid = table.Column<string>(type: "text", nullable: true),
                    returndate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    returnamount = table.Column<double>(type: "double precision", nullable: true),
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
                    table.PrimaryKey("pk_loanreturns", x => x.id);
                    table.ForeignKey(
                        name: "fk_loanreturns_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanreturns_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanreturns_loanmains_loanmainid",
                        column: x => x.loanmainid,
                        principalTable: "loanmains",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "salarysetups",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    salarytype = table.Column<string>(type: "text", nullable: false),
                    rangestartday = table.Column<int>(type: "integer", nullable: false),
                    rangeendday = table.Column<int>(type: "integer", nullable: false),
                    isenddaylastday = table.Column<bool>(type: "boolean", nullable: false),
                    islastdayprocess = table.Column<bool>(type: "boolean", nullable: false),
                    processdate = table.Column<int>(type: "integer", nullable: false),
                    disbursedate = table.Column<int>(type: "integer", nullable: false),
                    currencysign = table.Column<string>(type: "text", nullable: false),
                    currencyname = table.Column<string>(type: "text", nullable: false),
                    decimalplaces = table.Column<int>(type: "integer", nullable: false),
                    isroundup = table.Column<bool>(type: "boolean", nullable: true),
                    loanmainid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_salarysetups", x => x.id);
                    table.ForeignKey(
                        name: "fk_salarysetups_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_salarysetups_loanmains_loanmainid",
                        column: x => x.loanmainid,
                        principalTable: "loanmains",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "userhandoverstages",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    stagetype = table.Column<string>(type: "text", nullable: true),
                    handoverdepartmentsid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_userhandoverstages", x => x.id);
                    table.ForeignKey(
                        name: "fk_userhandoverstages_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandoverstages_userhandoverdepartments_handoverdepartme~",
                        column: x => x.handoverdepartmentsid,
                        principalTable: "userhandoverdepartments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "handovercategories",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    categorytype = table.Column<string>(type: "text", nullable: true),
                    handoverstageid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_handovercategories", x => x.id);
                    table.ForeignKey(
                        name: "fk_handovercategories_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handovercategories_handoverstage_handoverstageid",
                        column: x => x.handoverstageid,
                        principalTable: "handoverstage",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "loanhalts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    empid = table.Column<string>(type: "text", nullable: true),
                    loanmainid = table.Column<string>(type: "text", nullable: true),
                    loaninstallmentid = table.Column<string>(type: "text", nullable: true),
                    doctype = table.Column<string>(type: "text", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_loanhalts", x => x.id);
                    table.ForeignKey(
                        name: "fk_loanhalts_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanhalts_employees_empid",
                        column: x => x.empid,
                        principalTable: "employees",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanhalts_loaninstallments_loaninstallmentid",
                        column: x => x.loaninstallmentid,
                        principalTable: "loaninstallments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_loanhalts_loanmains_loanmainid",
                        column: x => x.loanmainid,
                        principalTable: "loanmains",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "userhandovercategories",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    categorytype = table.Column<string>(type: "text", nullable: true),
                    categorypath = table.Column<string>(type: "text", nullable: true),
                    handoverstageid = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_userhandovercategories", x => x.id);
                    table.ForeignKey(
                        name: "fk_userhandovercategories_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandovercategories_userhandoverstages_handoverstageid",
                        column: x => x.handoverstageid,
                        principalTable: "userhandoverstages",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "handoveritems",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    handovercategoryid = table.Column<string>(type: "text", nullable: true),
                    handoverstagesid = table.Column<string>(type: "text", nullable: true),
                    handoecrstagesid = table.Column<string>(type: "text", nullable: true),
                    doctype = table.Column<string>(type: "text", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_handoveritems", x => x.id);
                    table.ForeignKey(
                        name: "fk_handoveritems_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handoveritems_handovercategories_handovercategoryid",
                        column: x => x.handovercategoryid,
                        principalTable: "handovercategories",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_handoveritems_handoverstage_handoecrstagesid",
                        column: x => x.handoecrstagesid,
                        principalTable: "handoverstage",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "userhandoveritems",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    handovercategoryid = table.Column<string>(type: "text", nullable: true),
                    handoverstagesid = table.Column<string>(type: "text", nullable: true),
                    handoverstageid = table.Column<string>(type: "text", nullable: true),
                    doctype = table.Column<string>(type: "text", nullable: true),
                    docpath = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_userhandoveritems", x => x.id);
                    table.ForeignKey(
                        name: "fk_userhandoveritems_companys_companyid",
                        column: x => x.companyid,
                        principalTable: "companys",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandoveritems_userhandovercategories_handovercategoryid",
                        column: x => x.handovercategoryid,
                        principalTable: "userhandovercategories",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_userhandoveritems_userhandoverstages_handoverstageid",
                        column: x => x.handoverstageid,
                        principalTable: "userhandoverstages",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_absentdeductions_companyid",
                table: "absentdeductions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_allowancetemplates_allowanceid",
                table: "allowancetemplates",
                column: "allowanceid");

            migrationBuilder.CreateIndex(
                name: "ix_allowancetemplates_companyid",
                table: "allowancetemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_allowancevariables_companyid",
                table: "allowancevariables",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantapplicationstatus_applicantid",
                table: "applicantapplicationstatus",
                column: "applicantid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantapplicationstatus_jobpostid",
                table: "applicantapplicationstatus",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantapplicationstatus_milestoneid",
                table: "applicantapplicationstatus",
                column: "milestoneid");

            migrationBuilder.CreateIndex(
                name: "ix_applicants_jobpostid",
                table: "applicants",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantsassignments_applicantid",
                table: "applicantsassignments",
                column: "applicantid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantsassignments_assignmentid",
                table: "applicantsassignments",
                column: "assignmentid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantsassignments_companyid",
                table: "applicantsassignments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_applicantsassignments_jobpostid",
                table: "applicantsassignments",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcycledocuments_appraisalcycleid",
                table: "appraisalcycledocuments",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcycledocuments_companyid",
                table: "appraisalcycledocuments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcycleemployees_appraisalcycleid",
                table: "appraisalcycleemployees",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcycleemployees_companyid",
                table: "appraisalcycleemployees",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcycleemployees_empid",
                table: "appraisalcycleemployees",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcyclemoduleconfigs_appraisalcycleid",
                table: "appraisalcyclemoduleconfigs",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcyclemoduleconfigs_companyid",
                table: "appraisalcyclemoduleconfigs",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalcycles_companyid",
                table: "appraisalcycles",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisaldocumentmodules_appraisalcycleid",
                table: "appraisaldocumentmodules",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisaldocumentmodules_companyid",
                table: "appraisaldocumentmodules",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisaldocumentmodules_empid",
                table: "appraisaldocumentmodules",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalemployeemodulescores_companyid",
                table: "appraisalemployeemodulescores",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalemployeescores_companyid",
                table: "appraisalemployeescores",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalmodulescoredetails_appraisalcycleid",
                table: "appraisalmodulescoredetails",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalmodulescoredetails_companyid",
                table: "appraisalmodulescoredetails",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalmodulescoredetails_empid",
                table: "appraisalmodulescoredetails",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalmodulescoredetails_reviewerempid",
                table: "appraisalmodulescoredetails",
                column: "reviewerempid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewers_appraisalcycleemployeeid",
                table: "appraisalreviewers",
                column: "appraisalcycleemployeeid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewers_appraisalcycleid",
                table: "appraisalreviewers",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewers_companyid",
                table: "appraisalreviewers",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewers_empid",
                table: "appraisalreviewers",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewers_reviewerempid",
                table: "appraisalreviewers",
                column: "reviewerempid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewerscores_appraisalcycleid",
                table: "appraisalreviewerscores",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewerscores_companyid",
                table: "appraisalreviewerscores",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewerscores_empid",
                table: "appraisalreviewerscores",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_appraisalreviewerscores_reviewerempid",
                table: "appraisalreviewerscores",
                column: "reviewerempid");

            migrationBuilder.CreateIndex(
                name: "ix_approvaldatas_companyid",
                table: "approvaldatas",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_approvallevels_approverid",
                table: "approvallevels",
                column: "approverid");

            migrationBuilder.CreateIndex(
                name: "ix_approvallevels_companyid",
                table: "approvallevels",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_arrear_companyid",
                table: "arrear",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_arrear_employeeid",
                table: "arrear",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_assessments_companyid",
                table: "assessments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_assignments_companyid",
                table: "assignments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_assignments_designationid",
                table: "assignments",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_assignments_jobpostid",
                table: "assignments",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_attendanceandleavesetups_companyid",
                table: "attendanceandleavesetups",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_attendancebonussettings_companyid",
                table: "attendancebonussettings",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_attendancerecords_appraisalcycleid",
                table: "attendancerecords",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_attendancerecords_companyid",
                table: "attendancerecords",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_attendancerecords_empid",
                table: "attendancerecords",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_bankbranches_bankid",
                table: "bankbranches",
                column: "bankid");

            migrationBuilder.CreateIndex(
                name: "ix_bankbranches_companyid",
                table: "bankbranches",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_banks_companyid",
                table: "banks",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_companyid",
                table: "budgets",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_deptid",
                table: "budgets",
                column: "deptid");

            migrationBuilder.CreateIndex(
                name: "ix_budgets_desgid",
                table: "budgets",
                column: "desgid");

            migrationBuilder.CreateIndex(
                name: "ix_busstops_companyid",
                table: "busstops",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_buyerotsettings_companyid",
                table: "buyerotsettings",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_careerpath_companyid",
                table: "careerpath",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_careerpath_designationid",
                table: "careerpath",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_careerprogress_careerpathid",
                table: "careerprogress",
                column: "careerpathid");

            migrationBuilder.CreateIndex(
                name: "ix_careerprogress_companyid",
                table: "careerprogress",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_careerprogress_employeeid",
                table: "careerprogress",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_certifications_resumeid",
                table: "certifications",
                column: "resumeid");

            migrationBuilder.CreateIndex(
                name: "ix_citys_countryid",
                table: "citys",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "ix_citys_stateid",
                table: "citys",
                column: "stateid");

            migrationBuilder.CreateIndex(
                name: "ix_columnfilter_companyid",
                table: "columnfilter",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_companys_countryid",
                table: "companys",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "ix_competenciestemplates_appraisalcycleid",
                table: "competenciestemplates",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_competenciestemplates_companyid",
                table: "competenciestemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_competenciestemplates_designationid",
                table: "competenciestemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_course_companyid",
                table: "course",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_courseinstructors_companyid",
                table: "courseinstructors",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_coursematerials_companyid",
                table: "coursematerials",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_coursemodule_companyid",
                table: "coursemodule",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_dashboardlayoutorder_companyid",
                table: "dashboardlayoutorder",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_departments_companyid",
                table: "departments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_designations_companyid",
                table: "designations",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_designations_departmentid",
                table: "designations",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_designations_gradeid",
                table: "designations",
                column: "gradeid");

            migrationBuilder.CreateIndex(
                name: "ix_disciplinetemplates_appraisalcycleid",
                table: "disciplinetemplates",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_disciplinetemplates_companyid",
                table: "disciplinetemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_disciplinetemplates_designationid",
                table: "disciplinetemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_districts_companyid",
                table: "districts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_docprefix_companyid",
                table: "docprefix",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_docprefix_doctypeid",
                table: "docprefix",
                column: "doctypeid");

            migrationBuilder.CreateIndex(
                name: "ix_documenttemplates_companyid",
                table: "documenttemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_documenttemplates_designationid",
                table: "documenttemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_dydashboard_companyid",
                table: "dydashboard",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_earnedleave_companyid",
                table: "earnedleave",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_earnedleave_designationid",
                table: "earnedleave",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_earnedleave_employeeid",
                table: "earnedleave",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_earnedleave_sectionid",
                table: "earnedleave",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_earnedleavesettings_companyid",
                table: "earnedleavesettings",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_educations_resumeid",
                table: "educations",
                column: "resumeid");

            migrationBuilder.CreateIndex(
                name: "ix_emailconfigs_companyid",
                table: "emailconfigs",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sal_calculations_companyid",
                table: "emp_sal_calculations",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sal_components_companyid",
                table: "emp_sal_components",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sal_components_employeeid",
                table: "emp_sal_components",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sal_components_salarycomponentid",
                table: "emp_sal_components",
                column: "SalaryComponentId");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sal_components_templateid",
                table: "emp_sal_components",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sals_companyid",
                table: "emp_sals",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sals_employeeid",
                table: "emp_sals",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_emp_sals_templateid",
                table: "emp_sals",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_empallowances_allowanceid",
                table: "empallowances",
                column: "allowanceid");

            migrationBuilder.CreateIndex(
                name: "ix_empallowances_companyid",
                table: "empallowances",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empallowances_employeeid",
                table: "empallowances",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empattendancebonuss_attendancebonusid",
                table: "empattendancebonuss",
                column: "attendancebonusid");

            migrationBuilder.CreateIndex(
                name: "ix_empattendancebonuss_companyid",
                table: "empattendancebonuss",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empattendancebonuss_employeeid",
                table: "empattendancebonuss",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empcontactinfos_companyid",
                table: "empcontactinfos",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empcontactinfos_employeeid",
                table: "empcontactinfos",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empcontractperiod_companyid",
                table: "empcontractperiod",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empcontractperiod_employeeid",
                table: "empcontractperiod",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empdocuments_companyid",
                table: "empdocuments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empdocuments_employeeid",
                table: "empdocuments",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empedus_companyid",
                table: "empedus",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empedus_employeeid",
                table: "empedus",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empexpenses_companyid",
                table: "empexpenses",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_emphremails_companyid",
                table: "emphremails",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_emphremails_employeeid",
                table: "emphremails",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_emphremails_hrid",
                table: "emphremails",
                column: "hrid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveadjusts_adjustleaveid",
                table: "empleaveadjusts",
                column: "adjustleaveid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveadjusts_companyid",
                table: "empleaveadjusts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveadjusts_empid",
                table: "empleaveadjusts",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveavails_companyid",
                table: "empleaveavails",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveavails_desklookbyemployeeid",
                table: "empleaveavails",
                column: "desklookbyemployeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveavails_employeeid",
                table: "empleaveavails",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empleaveavails_leavetypeid",
                table: "empleaveavails",
                column: "leavetypeid");

            migrationBuilder.CreateIndex(
                name: "ix_empleavebalances_companyid",
                table: "empleavebalances",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empleavebalances_empid",
                table: "empleavebalances",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_empleavebalances_leavetypeid",
                table: "empleavebalances",
                column: "leavetypeid");

            migrationBuilder.CreateIndex(
                name: "ix_empleavebalances_dev_companyid",
                table: "empleavebalances_dev",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeaddresses_companyid",
                table: "employeeaddresses",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeaddresses_employeeid",
                table: "employeeaddresses",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeebanks_bankbranchid",
                table: "employeebanks",
                column: "bankbranchid");

            migrationBuilder.CreateIndex(
                name: "ix_employeebanks_bankid",
                table: "employeebanks",
                column: "bankid");

            migrationBuilder.CreateIndex(
                name: "ix_employeebanks_companyid",
                table: "employeebanks",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeebanks_employeeid",
                table: "employeebanks",
                column: "employeeid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_employeecareerpath_careerpathid",
                table: "employeecareerpath",
                column: "careerpathid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecareerpath_companyid",
                table: "employeecareerpath",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecareerpath_employeeid",
                table: "employeecareerpath",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeechecklistadmins_companyid",
                table: "employeechecklistadmins",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeechecklistadmins_designationid",
                table: "employeechecklistadmins",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_employeechecklists_companyid",
                table: "employeechecklists",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeechecklists_employeeid",
                table: "employeechecklists",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecompetencies_appraisalcycleid",
                table: "employeecompetencies",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecompetencies_companyid",
                table: "employeecompetencies",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecompetencies_empid",
                table: "employeecompetencies",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecourse_companyid",
                table: "employeecourse",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecoursematerials_companyid",
                table: "employeecoursematerials",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeecoursemodules_companyid",
                table: "employeecoursemodules",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeedisciplines_appraisalcycleid",
                table: "employeedisciplines",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_employeedisciplines_companyid",
                table: "employeedisciplines",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeedisciplines_empid",
                table: "employeedisciplines",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_employeedocuments_companyid",
                table: "employeedocuments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeedocuments_employeeid",
                table: "employeedocuments",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeedocuments_sharedbyid",
                table: "employeedocuments",
                column: "sharedbyid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_companyid",
                table: "employees",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_departmentid",
                table: "employees",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_designationid",
                table: "employees",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_floorid",
                table: "employees",
                column: "floorid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_lineid",
                table: "employees",
                column: "lineid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_sectionid",
                table: "employees",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_shiftid",
                table: "employees",
                column: "shiftid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_subsectionid",
                table: "employees",
                column: "subsectionid");

            migrationBuilder.CreateIndex(
                name: "ix_employees_unitid",
                table: "employees",
                column: "unitid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarycomponents_companyid",
                table: "employeesalarycomponents",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarycomponents_employeeid",
                table: "employeesalarycomponents",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarycomponents_loanmainid",
                table: "employeesalarycomponents",
                column: "loanmainid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesalarycomponents_salarycomponentid",
                table: "employeesalarycomponents",
                column: "salarycomponentid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesummaries_appraisalcycleid",
                table: "employeesummaries",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesummaries_companyid",
                table: "employeesummaries",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesummaries_empid",
                table: "employeesummaries",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_employeesummaries_reviewerid",
                table: "employeesummaries",
                column: "reviewerid");

            migrationBuilder.CreateIndex(
                name: "ix_employeetaxs_companyid",
                table: "employeetaxs",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeetaxs_employeeid",
                table: "employeetaxs",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeteams_companyid",
                table: "employeeteams",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeteams_employeeid",
                table: "employeeteams",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeeteams_memberid",
                table: "employeeteams",
                column: "memberid");

            migrationBuilder.CreateIndex(
                name: "ix_employeetraining_companyid",
                table: "employeetraining",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_employeetraining_employeeid",
                table: "employeetraining",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_employeetraining_trainingid",
                table: "employeetraining",
                column: "trainingid");

            migrationBuilder.CreateIndex(
                name: "ix_empovertimes_companyid",
                table: "empovertimes",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empovertimes_employeeid",
                table: "empovertimes",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empparentalleaves_companyid",
                table: "empparentalleaves",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empparentalleaves_designationid",
                table: "empparentalleaves",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_empparentalleaves_employeeid",
                table: "empparentalleaves",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empparentalleaves_leavehistoryid",
                table: "empparentalleaves",
                column: "leavehistoryid");

            migrationBuilder.CreateIndex(
                name: "ix_empparentalleaves_sectionid",
                table: "empparentalleaves",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_empprovidentfunds_companyid",
                table: "empprovidentfunds",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empprovidentfunds_employeeid",
                table: "empprovidentfunds",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empreleases_companyid",
                table: "empreleases",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empreleases_empid",
                table: "empreleases",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_empresources_companyid",
                table: "empresources",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empresources_employeeid",
                table: "empresources",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empsalarys_companyid",
                table: "empsalarys",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empsalarys_departmentid",
                table: "empsalarys",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_empsalarys_designationid",
                table: "empsalarys",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_empsalarys_employeeid",
                table: "empsalarys",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empskillperformances_appraisalcycleid",
                table: "empskillperformances",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_empskillperformances_companyid",
                table: "empskillperformances",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empskillperformances_empid",
                table: "empskillperformances",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_empskillperformances_skillid",
                table: "empskillperformances",
                column: "skillid");

            migrationBuilder.CreateIndex(
                name: "ix_empskills_companyid",
                table: "empskills",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empverifications_companyid",
                table: "empverifications",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empverifications_employeeid",
                table: "empverifications",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_empweekdays_companyid",
                table: "empweekdays",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_empweekdays_empid",
                table: "empweekdays",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviews_companyid",
                table: "exitinterviews",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviews_employeeid",
                table: "exitinterviews",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviews_examinerid",
                table: "exitinterviews",
                column: "examinerid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviews_exitinterviewtemplateid",
                table: "exitinterviews",
                column: "exitinterviewtemplateid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviewtemplatedetails_companyid",
                table: "exitinterviewtemplatedetails",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviewtemplatedetails_designationid",
                table: "exitinterviewtemplatedetails",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviewtemplatedetails_exitinterviewtemplateid",
                table: "exitinterviewtemplatedetails",
                column: "exitinterviewtemplateid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviewtemplates_companyid",
                table: "exitinterviewtemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_exitinterviewtemplates_designationid",
                table: "exitinterviewtemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_expatdocuments_companyid",
                table: "expatdocuments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_expatdocuments_employeeid",
                table: "expatdocuments",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_expatdocumenttemplates_companyid",
                table: "expatdocumenttemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_expatdocumenttemplates_designationid",
                table: "expatdocumenttemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_expertreview_companyid",
                table: "expertreview",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_faq_companyid",
                table: "faq",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_feedbacks_appraisalcycleid",
                table: "feedbacks",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_feedbacks_companyid",
                table: "feedbacks",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_feedbacks_empid",
                table: "feedbacks",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_feedbacks_givenbyempid",
                table: "feedbacks",
                column: "givenbyempid");

            migrationBuilder.CreateIndex(
                name: "ix_festivalbonusprocessdatas_companyid",
                table: "festivalbonusprocessdatas",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_festivalbonusprocessdatas_empid",
                table: "festivalbonusprocessdatas",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_festivalbonusprocessdatas_variabledataid",
                table: "festivalbonusprocessdatas",
                column: "variabledataid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlementdetails_companyid",
                table: "finalsettlementdetails",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlementdetails_finalsettlementid",
                table: "finalsettlementdetails",
                column: "finalsettlementid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlements_allowancecomponentid",
                table: "finalsettlements",
                column: "allowancecomponentid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlements_companyid",
                table: "finalsettlements",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlements_fixedcomponentid",
                table: "finalsettlements",
                column: "fixedcomponentid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlements_leaveid",
                table: "finalsettlements",
                column: "leaveid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlements_newcomponentid",
                table: "finalsettlements",
                column: "newcomponentid");

            migrationBuilder.CreateIndex(
                name: "ix_finalsettlements_salarycomponentid",
                table: "finalsettlements",
                column: "salarycomponentid");

            migrationBuilder.CreateIndex(
                name: "ix_fiscaldays_companyid",
                table: "fiscaldays",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_fiscalmonths_companyid",
                table: "fiscalmonths",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_fixedattendances_companyid",
                table: "fixedattendances",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_fixedattendances_empid",
                table: "fixedattendances",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_fixedattendances_shiftid",
                table: "fixedattendances",
                column: "shiftid");

            migrationBuilder.CreateIndex(
                name: "ix_floors_companyid",
                table: "floors",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_forecastings_companyid",
                table: "forecastings",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_formlabels_companyid",
                table: "formlabels",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_goalemps_appraisalcycleid",
                table: "goalemps",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_goalemps_companyid",
                table: "goalemps",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_goalemps_empid",
                table: "goalemps",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_grades_companyid",
                table: "grades",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handovercategories_companyid",
                table: "handovercategories",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handovercategories_handoverstageid",
                table: "handovercategories",
                column: "handoverstageid");

            migrationBuilder.CreateIndex(
                name: "ix_handoverdepartments_companyid",
                table: "handoverdepartments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handoverdepartments_deptid",
                table: "handoverdepartments",
                column: "deptid");

            migrationBuilder.CreateIndex(
                name: "ix_handoverdepartments_handovertemplateid",
                table: "handoverdepartments",
                column: "handovertemplateid");

            migrationBuilder.CreateIndex(
                name: "ix_handoverdepartments_handovertoid",
                table: "handoverdepartments",
                column: "handovertoid");

            migrationBuilder.CreateIndex(
                name: "ix_handoveritems_companyid",
                table: "handoveritems",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handoveritems_handoecrstagesid",
                table: "handoveritems",
                column: "handoecrstagesid");

            migrationBuilder.CreateIndex(
                name: "ix_handoveritems_handovercategoryid",
                table: "handoveritems",
                column: "handovercategoryid");

            migrationBuilder.CreateIndex(
                name: "ix_handoverstage_companyid",
                table: "handoverstage",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handoverstage_handoverdepartmentsid",
                table: "handoverstage",
                column: "handoverdepartmentsid");

            migrationBuilder.CreateIndex(
                name: "ix_handovertemplatedetails_companyid",
                table: "handovertemplatedetails",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handovertemplatedetails_designationid",
                table: "handovertemplatedetails",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_handovertemplatedetails_handovertemplateid",
                table: "handovertemplatedetails",
                column: "handovertemplateid");

            migrationBuilder.CreateIndex(
                name: "ix_handovertemplates_companyid",
                table: "handovertemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_handovertemplates_desigid",
                table: "handovertemplates",
                column: "desigid");

            migrationBuilder.CreateIndex(
                name: "ix_handovertemplates_empid",
                table: "handovertemplates",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_helplinks_companyid",
                table: "helplinks",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudget_companyid",
                table: "hiringbudget",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudget_requisitionid",
                table: "hiringbudget",
                column: "requisitionid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgetcategories_companyid",
                table: "hiringbudgetcategories",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgetcategories_hiringbudgetstageid",
                table: "hiringbudgetcategories",
                column: "hiringbudgetstageid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgetitems_companyid",
                table: "hiringbudgetitems",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgetitems_hiringbudgetcategoryid",
                table: "hiringbudgetitems",
                column: "hiringbudgetcategoryid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgetstages_companyid",
                table: "hiringbudgetstages",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgetstages_hiringbudgettemplateid",
                table: "hiringbudgetstages",
                column: "hiringbudgettemplateid");

            migrationBuilder.CreateIndex(
                name: "ix_hiringbudgettemplates_companyid",
                table: "hiringbudgettemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_holidayallowancesetups_companyid",
                table: "holidayallowancesetups",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_holidays_companyid",
                table: "holidays",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_increments_companyid",
                table: "increments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_increments_employeeid",
                table: "increments",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_increments_newdesignationid",
                table: "increments",
                column: "newdesignationid");

            migrationBuilder.CreateIndex(
                name: "ix_increments_newsectionid",
                table: "increments",
                column: "newsectionid");

            migrationBuilder.CreateIndex(
                name: "ix_increments_olddesignationid",
                table: "increments",
                column: "olddesignationid");

            migrationBuilder.CreateIndex(
                name: "ix_increments_oldsectionid",
                table: "increments",
                column: "oldsectionid");

            migrationBuilder.CreateIndex(
                name: "ix_jobapplications_applicantid",
                table: "jobapplications",
                column: "applicantid");

            migrationBuilder.CreateIndex(
                name: "ix_jobapplications_companyid",
                table: "jobapplications",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobapplications_jobpostid",
                table: "jobapplications",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_jobdescriptiontemplates_companyid",
                table: "jobdescriptiontemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobdescriptiontemplates_departmentid",
                table: "jobdescriptiontemplates",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_jobdescriptiontemplates_designationid",
                table: "jobdescriptiontemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_jobmilestones_companyid",
                table: "jobmilestones",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobmilestones_jobpostid",
                table: "jobmilestones",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_jobposts_companyid",
                table: "jobposts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobposts_designationid",
                table: "jobposts",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_kpiemployees_appraisalcycleid",
                table: "kpiemployees",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_kpiemployees_companyid",
                table: "kpiemployees",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kpiemployees_empid",
                table: "kpiemployees",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_kpiemployees_kpiid",
                table: "kpiemployees",
                column: "kpiid");

            migrationBuilder.CreateIndex(
                name: "ix_kpimasters_companyid",
                table: "kpimasters",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kpitemplates_appraisalcycleid",
                table: "kpitemplates",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_kpitemplates_companyid",
                table: "kpitemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kpitemplates_designationid",
                table: "kpitemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_kpitemplates_kpiid",
                table: "kpitemplates",
                column: "kpiid");

            migrationBuilder.CreateIndex(
                name: "ix_kpitemplates_kraid",
                table: "kpitemplates",
                column: "kraid");

            migrationBuilder.CreateIndex(
                name: "ix_kraemps_appraisalcycleid",
                table: "kraemps",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_kraemps_companyid",
                table: "kraemps",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kraemps_empid",
                table: "kraemps",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_kraemps_kraid",
                table: "kraemps",
                column: "kraid");

            migrationBuilder.CreateIndex(
                name: "ix_kramasters_companyid",
                table: "kramasters",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kratemplates_appraisalcycleid",
                table: "kratemplates",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_kratemplates_companyid",
                table: "kratemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kratemplates_designationid",
                table: "kratemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_kratemplates_kraid",
                table: "kratemplates",
                column: "kraid");

            migrationBuilder.CreateIndex(
                name: "ix_kravsgoals_appraisalcycleid",
                table: "kravsgoals",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_kravsgoals_companyid",
                table: "kravsgoals",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_kravsgoals_empid",
                table: "kravsgoals",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_kravsgoals_goalid",
                table: "kravsgoals",
                column: "goalid");

            migrationBuilder.CreateIndex(
                name: "ix_kravsgoals_kraid",
                table: "kravsgoals",
                column: "kraid");

            migrationBuilder.CreateIndex(
                name: "ix_labelinfo_companyid",
                table: "labelinfo",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_labelinfo_formlabelsid",
                table: "labelinfo",
                column: "formlabelsid");

            migrationBuilder.CreateIndex(
                name: "ix_latedeductions_companyid",
                table: "latedeductions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_leaves_companyid",
                table: "leaves",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_leaves_dev_companyid",
                table: "leaves_dev",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_lines_companyid",
                table: "lines",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loanhalts_companyid",
                table: "loanhalts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loanhalts_empid",
                table: "loanhalts",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_loanhalts_loaninstallmentid",
                table: "loanhalts",
                column: "loaninstallmentid");

            migrationBuilder.CreateIndex(
                name: "ix_loanhalts_loanmainid",
                table: "loanhalts",
                column: "loanmainid");

            migrationBuilder.CreateIndex(
                name: "ix_loaninstallments_companyid",
                table: "loaninstallments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loaninstallments_empid",
                table: "loaninstallments",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_loaninstallments_loanmainid",
                table: "loaninstallments",
                column: "loanmainid");

            migrationBuilder.CreateIndex(
                name: "ix_loaninterestupdates_companyid",
                table: "loaninterestupdates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loaninterestupdates_loansetupid",
                table: "loaninterestupdates",
                column: "loansetupid");

            migrationBuilder.CreateIndex(
                name: "ix_loanmains_companyid",
                table: "loanmains",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loanmains_empid",
                table: "loanmains",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_loanmains_loanrequestid",
                table: "loanmains",
                column: "loanrequestid");

            migrationBuilder.CreateIndex(
                name: "ix_loanrequests_companyid",
                table: "loanrequests",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loanrequests_empid",
                table: "loanrequests",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_loanrequests_loansetupid",
                table: "loanrequests",
                column: "loansetupid");

            migrationBuilder.CreateIndex(
                name: "ix_loanreturns_companyid",
                table: "loanreturns",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_loanreturns_empid",
                table: "loanreturns",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_loanreturns_loanmainid",
                table: "loanreturns",
                column: "loanmainid");

            migrationBuilder.CreateIndex(
                name: "ix_loansetups_companyid",
                table: "loansetups",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_maternityleave_companyid",
                table: "maternityleave",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_maternityleave_designationid",
                table: "maternityleave",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_maternityleave_sectionid",
                table: "maternityleave",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_maternityleavesettings_companyid",
                table: "maternityleavesettings",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_milestones_companyid",
                table: "milestones",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_milestones_jobdescriptionid",
                table: "milestones",
                column: "jobdescriptionid");

            migrationBuilder.CreateIndex(
                name: "ix_newcomponents_companyid",
                table: "newcomponents",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_newcomponents_salarycomponentid",
                table: "newcomponents",
                column: "salarycomponentid");

            migrationBuilder.CreateIndex(
                name: "ix_offboarddocs_companyid",
                table: "offboarddocs",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_offboarddocs_empid",
                table: "offboarddocs",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_offboardingchecklists_companyid",
                table: "offboardingchecklists",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_offboardingchecklists_designationid",
                table: "offboardingchecklists",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_offboardingchecklists_employeeid",
                table: "offboardingchecklists",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_organizationhierarchy_companyid",
                table: "organizationhierarchy",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_overtimesettings_companyid",
                table: "overtimesettings",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_paths_careerpathid",
                table: "paths",
                column: "careerpathid");

            migrationBuilder.CreateIndex(
                name: "ix_paths_companyid",
                table: "paths",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_performanceboxconfigs_companyid",
                table: "performanceboxconfigs",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_performanceboxconfigs_setupid",
                table: "performanceboxconfigs",
                column: "setupid");

            migrationBuilder.CreateIndex(
                name: "ix_performanceboxsetups_companyid",
                table: "performanceboxsetups",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_policestations_companyid",
                table: "policestations",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_policestations_districtid",
                table: "policestations",
                column: "districtid");

            migrationBuilder.CreateIndex(
                name: "ix_postoffices_companyid",
                table: "postoffices",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_postoffices_districtid",
                table: "postoffices",
                column: "districtid");

            migrationBuilder.CreateIndex(
                name: "ix_postoffices_policestationid",
                table: "postoffices",
                column: "policestationid");

            migrationBuilder.CreateIndex(
                name: "ix_preonboardingquizzes_companyid",
                table: "preonboardingquizzes",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_preprocesschecklists_companyid",
                table: "preprocesschecklists",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_processlocks_companyid",
                table: "processlocks",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_productionrecords_appraisalcycleid",
                table: "productionrecords",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_productionrecords_companyid",
                table: "productionrecords",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_productionrecords_empid",
                table: "productionrecords",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_productiontemplates_appraisalcycleid",
                table: "productiontemplates",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_productiontemplates_companyid",
                table: "productiontemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_productiontemplates_designationid",
                table: "productiontemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_projectappraisals_appraisalcycleid",
                table: "projectappraisals",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_projectappraisals_companyid",
                table: "projectappraisals",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_projectcontributors_companyid",
                table: "projectcontributors",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_projectcontributors_contributorid",
                table: "projectcontributors",
                column: "contributorid");

            migrationBuilder.CreateIndex(
                name: "ix_projectcontributors_projectappraisalid",
                table: "projectcontributors",
                column: "projectappraisalid");

            migrationBuilder.CreateIndex(
                name: "ix_projecthierarchy_companyid",
                table: "projecthierarchy",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_projects_resumeid",
                table: "projects",
                column: "resumeid");

            migrationBuilder.CreateIndex(
                name: "ix_queryprocesshistories_companyid",
                table: "queryprocesshistories",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_rawdatauploadapp_companyid",
                table: "rawdatauploadapp",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_rawdatauploadapp_employeeid",
                table: "rawdatauploadapp",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_rawdatauploads_companyid",
                table: "rawdatauploads",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_rawdatauploads_employeeid",
                table: "rawdatauploads",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_recruitmentvariables_companyid",
                table: "recruitmentvariables",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reocurrence_companyid",
                table: "reocurrence",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reportgroup_companyid",
                table: "ReportGroup",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reportpermissions_companyid",
                table: "reportpermissions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reportpermissions_groupid",
                table: "reportpermissions",
                column: "groupid");

            migrationBuilder.CreateIndex(
                name: "ix_reports_companyid",
                table: "Reports",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reports_groupid",
                table: "Reports",
                column: "groupid");

            migrationBuilder.CreateIndex(
                name: "ix_reporttempletes_companyid",
                table: "reporttempletes",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reporttempletes_groupid",
                table: "reporttempletes",
                column: "groupid");

            migrationBuilder.CreateIndex(
                name: "ix_reportusertracking_companyid",
                table: "ReportUserTracking",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_reportusertracking_reportid",
                table: "ReportUserTracking",
                column: "reportid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitionquestions_companyid",
                table: "requisitionquestions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitionquestions_requisitionid",
                table: "requisitionquestions",
                column: "requisitionid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitionquestions_templatequestionid",
                table: "requisitionquestions",
                column: "templatequestionid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitionquestiontemplates_companyid",
                table: "requisitionquestiontemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitions_companyid",
                table: "requisitions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitiontemplatequestions_companyid",
                table: "requisitiontemplatequestions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_requisitiontemplatequestions_templateid",
                table: "requisitiontemplatequestions",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_resignrequests_companyid",
                table: "resignrequests",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_resignrequests_empid",
                table: "resignrequests",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_resourcetemplates_companyid",
                table: "resourcetemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_resourcetemplates_designationid",
                table: "resourcetemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_resumes_applicantid",
                table: "resumes",
                column: "applicantid");

            migrationBuilder.CreateIndex(
                name: "ix_salarycomponents_companyid",
                table: "salarycomponents",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryholds_companyid",
                table: "salaryholds",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryholds_employeeid",
                table: "salaryholds",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryimpacts_appraisalcycleid",
                table: "salaryimpacts",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryimpacts_companyid",
                table: "salaryimpacts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryimpacts_empid",
                table: "salaryimpacts",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_departmentid",
                table: "salaryprocesseddata_buyers",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_designationid",
                table: "salaryprocesseddata_buyers",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_floorid",
                table: "salaryprocesseddata_buyers",
                column: "floorid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_lineid",
                table: "salaryprocesseddata_buyers",
                column: "lineid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_sectionid",
                table: "salaryprocesseddata_buyers",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_shiftid",
                table: "salaryprocesseddata_buyers",
                column: "shiftid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddata_buyers_subsectionid",
                table: "salaryprocesseddata_buyers",
                column: "subsectionid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_departmentid",
                table: "salaryprocesseddatas",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_designationid",
                table: "salaryprocesseddatas",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_floorid",
                table: "salaryprocesseddatas",
                column: "floorid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_lineid",
                table: "salaryprocesseddatas",
                column: "lineid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_sectionid",
                table: "salaryprocesseddatas",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_shiftid",
                table: "salaryprocesseddatas",
                column: "shiftid");

            migrationBuilder.CreateIndex(
                name: "ix_salaryprocesseddatas_subsectionid",
                table: "salaryprocesseddatas",
                column: "subsectionid");

            migrationBuilder.CreateIndex(
                name: "ix_salarysetups_companyid",
                table: "salarysetups",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salarysetups_loanmainid",
                table: "salarysetups",
                column: "loanmainid");

            migrationBuilder.CreateIndex(
                name: "ix_salarytemplatecomponents_companyid",
                table: "salarytemplatecomponents",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salarytemplatecomponents_componentid",
                table: "salarytemplatecomponents",
                column: "componentid");

            migrationBuilder.CreateIndex(
                name: "ix_salarytemplatecomponents_templateid",
                table: "salarytemplatecomponents",
                column: "templateid");

            migrationBuilder.CreateIndex(
                name: "ix_salarytemplatenames_companyid",
                table: "salarytemplatenames",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salarytemplates_companyid",
                table: "salarytemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_salarytemplates_templatenameid",
                table: "salarytemplates",
                column: "templatenameid");

            migrationBuilder.CreateIndex(
                name: "ix_sections_companyid",
                table: "sections",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_sections_departmentid",
                table: "sections",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_process_datas_companyid",
                table: "settlement_process_datas",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_process_datas_empid",
                table: "settlement_process_datas",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_process_datas_empreleaseid",
                table: "settlement_process_datas",
                column: "empreleaseid");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_process_datas_finalsettlementid",
                table: "settlement_process_datas",
                column: "finalsettlementid");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_process_datas_salaryprocesseddataid",
                table: "settlement_process_datas",
                column: "salaryprocesseddataid");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_setup_tests_companyid",
                table: "settlement_setup_tests",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_shiftadjusts_companyid",
                table: "shiftadjusts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_shiftadjusts_empid",
                table: "shiftadjusts",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_shiftadjusts_shiftid",
                table: "shiftadjusts",
                column: "shiftid");

            migrationBuilder.CreateIndex(
                name: "ix_shifts_companyid",
                table: "shifts",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_skillmasters_companyid",
                table: "skillmasters",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_skills_resumeid",
                table: "skills",
                column: "resumeid");

            migrationBuilder.CreateIndex(
                name: "ix_skilltemplates_appraisalcycleid",
                table: "skilltemplates",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_skilltemplates_companyid",
                table: "skilltemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_skilltemplates_designationid",
                table: "skilltemplates",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_skilltemplates_skillid",
                table: "skilltemplates",
                column: "skillid");

            migrationBuilder.CreateIndex(
                name: "ix_stamps_bankcodeid",
                table: "stamps",
                column: "bankcodeid");

            migrationBuilder.CreateIndex(
                name: "ix_stamps_companyid",
                table: "stamps",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_states_countryid",
                table: "states",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "ix_subapprovallevels_companyid",
                table: "subapprovallevels",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_subsections_companyid",
                table: "subsections",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_subsections_departmentid",
                table: "subsections",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_subsections_sectionid",
                table: "subsections",
                column: "sectionid");

            migrationBuilder.CreateIndex(
                name: "ix_summaryquestionnairetemplate_appraisalcycleid",
                table: "summaryquestionnairetemplate",
                column: "appraisalcycleid");

            migrationBuilder.CreateIndex(
                name: "ix_summaryquestionnairetemplate_companyid",
                table: "summaryquestionnairetemplate",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_summaryquestionnairetemplate_designationid",
                table: "summaryquestionnairetemplate",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_summaryquestionnairetemplate_questionid",
                table: "summaryquestionnairetemplate",
                column: "questionid");

            migrationBuilder.CreateIndex(
                name: "ix_summaryquestions_companyid",
                table: "summaryquestions",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_supervisorreviews_companyid",
                table: "supervisorreviews",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_teamhierarchy_companyid",
                table: "teamhierarchy",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_training_companyid",
                table: "training",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_trainingmodule_companyid",
                table: "trainingmodule",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_trainingmodule_trainingid",
                table: "trainingmodule",
                column: "trainingid");

            migrationBuilder.CreateIndex(
                name: "ix_trainingmodulestatus_companyid",
                table: "trainingmodulestatus",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_trainingmodulestatus_employeeid",
                table: "trainingmodulestatus",
                column: "employeeid");

            migrationBuilder.CreateIndex(
                name: "ix_trainingmodulestatus_trainingmoduleid",
                table: "trainingmodulestatus",
                column: "trainingmoduleid");

            migrationBuilder.CreateIndex(
                name: "ix_units_companyid",
                table: "units",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandovercategories_companyid",
                table: "userhandovercategories",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandovercategories_handoverstageid",
                table: "userhandovercategories",
                column: "handoverstageid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoverdepartments_companyid",
                table: "userhandoverdepartments",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoverdepartments_deptid",
                table: "userhandoverdepartments",
                column: "deptid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoverdepartments_handovertemplateid",
                table: "userhandoverdepartments",
                column: "handovertemplateid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoverdepartments_handovertoid",
                table: "userhandoverdepartments",
                column: "handovertoid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoveritems_companyid",
                table: "userhandoveritems",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoveritems_handovercategoryid",
                table: "userhandoveritems",
                column: "handovercategoryid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoveritems_handoverstageid",
                table: "userhandoveritems",
                column: "handoverstageid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoverstages_companyid",
                table: "userhandoverstages",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandoverstages_handoverdepartmentsid",
                table: "userhandoverstages",
                column: "handoverdepartmentsid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandovertemplates_companyid",
                table: "userhandovertemplates",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandovertemplates_desigid",
                table: "userhandovertemplates",
                column: "desigid");

            migrationBuilder.CreateIndex(
                name: "ix_userhandovertemplates_empid",
                table: "userhandovertemplates",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_useroffboardchecklists_companyid",
                table: "useroffboardchecklists",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_useroffboardchecklists_designationid",
                table: "useroffboardchecklists",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_useroffboardchecklists_empid",
                table: "useroffboardchecklists",
                column: "empid");

            migrationBuilder.CreateIndex(
                name: "ix_users_companyid",
                table: "users",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_users_departmentid",
                table: "users",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_users_designationid",
                table: "users",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_verifications_companyid",
                table: "verifications",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_workexperiences_resumeid",
                table: "workexperiences",
                column: "resumeid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "absentdeductions");

            migrationBuilder.DropTable(
                name: "allowancetemplates");

            migrationBuilder.DropTable(
                name: "applicantapplicationstatus");

            migrationBuilder.DropTable(
                name: "applicantsassignments");

            migrationBuilder.DropTable(
                name: "appraisalcycledocuments");

            migrationBuilder.DropTable(
                name: "appraisalcyclemoduleconfigs");

            migrationBuilder.DropTable(
                name: "appraisaldocumentmodules");

            migrationBuilder.DropTable(
                name: "appraisalemployeemodulescores");

            migrationBuilder.DropTable(
                name: "appraisalemployeescores");

            migrationBuilder.DropTable(
                name: "appraisalmodulescoredetails");

            migrationBuilder.DropTable(
                name: "appraisalreviewers");

            migrationBuilder.DropTable(
                name: "appraisalreviewerscores");

            migrationBuilder.DropTable(
                name: "approvaldatas");

            migrationBuilder.DropTable(
                name: "approvallevels");

            migrationBuilder.DropTable(
                name: "arrear");

            migrationBuilder.DropTable(
                name: "assessments");

            migrationBuilder.DropTable(
                name: "attendanceandleavesetups");

            migrationBuilder.DropTable(
                name: "attendancerecords");

            migrationBuilder.DropTable(
                name: "budgets");

            migrationBuilder.DropTable(
                name: "busstops");

            migrationBuilder.DropTable(
                name: "buyerotsettings");

            migrationBuilder.DropTable(
                name: "careerprogress");

            migrationBuilder.DropTable(
                name: "certifications");

            migrationBuilder.DropTable(
                name: "citys");

            migrationBuilder.DropTable(
                name: "columnfilter");

            migrationBuilder.DropTable(
                name: "competenciestemplates");

            migrationBuilder.DropTable(
                name: "course");

            migrationBuilder.DropTable(
                name: "courseinstructors");

            migrationBuilder.DropTable(
                name: "coursematerials");

            migrationBuilder.DropTable(
                name: "coursemodule");

            migrationBuilder.DropTable(
                name: "dashboardlayoutorder");

            migrationBuilder.DropTable(
                name: "disciplinetemplates");

            migrationBuilder.DropTable(
                name: "docprefix");

            migrationBuilder.DropTable(
                name: "documenttemplates");

            migrationBuilder.DropTable(
                name: "dydashboard");

            migrationBuilder.DropTable(
                name: "dyvariable");

            migrationBuilder.DropTable(
                name: "earnedleave");

            migrationBuilder.DropTable(
                name: "earnedleavesettings");

            migrationBuilder.DropTable(
                name: "educations");

            migrationBuilder.DropTable(
                name: "emailconfigs");

            migrationBuilder.DropTable(
                name: "emp_sal_calculations");

            migrationBuilder.DropTable(
                name: "emp_sal_components");

            migrationBuilder.DropTable(
                name: "emp_sals");

            migrationBuilder.DropTable(
                name: "empallowances");

            migrationBuilder.DropTable(
                name: "empattendancebonuss");

            migrationBuilder.DropTable(
                name: "empcontactinfos");

            migrationBuilder.DropTable(
                name: "empcontractperiod");

            migrationBuilder.DropTable(
                name: "empdocuments");

            migrationBuilder.DropTable(
                name: "empedus");

            migrationBuilder.DropTable(
                name: "empexpenses");

            migrationBuilder.DropTable(
                name: "emphremails");

            migrationBuilder.DropTable(
                name: "empleaveadjusts");

            migrationBuilder.DropTable(
                name: "empleavebalances");

            migrationBuilder.DropTable(
                name: "empleavebalances_dev");

            migrationBuilder.DropTable(
                name: "employeeaddresses");

            migrationBuilder.DropTable(
                name: "employeebanks");

            migrationBuilder.DropTable(
                name: "employeecareerpath");

            migrationBuilder.DropTable(
                name: "employeechecklistadmins");

            migrationBuilder.DropTable(
                name: "employeechecklists");

            migrationBuilder.DropTable(
                name: "employeecompetencies");

            migrationBuilder.DropTable(
                name: "employeecourse");

            migrationBuilder.DropTable(
                name: "employeecoursematerials");

            migrationBuilder.DropTable(
                name: "employeecoursemodules");

            migrationBuilder.DropTable(
                name: "employeedisciplines");

            migrationBuilder.DropTable(
                name: "employeedocuments");

            migrationBuilder.DropTable(
                name: "employeesalarycomponents");

            migrationBuilder.DropTable(
                name: "employeesummaries");

            migrationBuilder.DropTable(
                name: "employeetaxs");

            migrationBuilder.DropTable(
                name: "employeeteams");

            migrationBuilder.DropTable(
                name: "employeetraining");

            migrationBuilder.DropTable(
                name: "empovertimes");

            migrationBuilder.DropTable(
                name: "empparentalleaves");

            migrationBuilder.DropTable(
                name: "empprovidentfunds");

            migrationBuilder.DropTable(
                name: "empresources");

            migrationBuilder.DropTable(
                name: "empsalarys");

            migrationBuilder.DropTable(
                name: "empskillperformances");

            migrationBuilder.DropTable(
                name: "empskills");

            migrationBuilder.DropTable(
                name: "empverifications");

            migrationBuilder.DropTable(
                name: "empweekdays");

            migrationBuilder.DropTable(
                name: "exitinterviews");

            migrationBuilder.DropTable(
                name: "exitinterviewtemplatedetails");

            migrationBuilder.DropTable(
                name: "expatdocuments");

            migrationBuilder.DropTable(
                name: "expatdocumenttemplates");

            migrationBuilder.DropTable(
                name: "expertreview");

            migrationBuilder.DropTable(
                name: "faq");

            migrationBuilder.DropTable(
                name: "feedbacks");

            migrationBuilder.DropTable(
                name: "festivalbonusprocessdatas");

            migrationBuilder.DropTable(
                name: "finalsettlementdetails");

            migrationBuilder.DropTable(
                name: "fiscaldays");

            migrationBuilder.DropTable(
                name: "fiscalmonths");

            migrationBuilder.DropTable(
                name: "fixedattendances");

            migrationBuilder.DropTable(
                name: "forecastings");

            migrationBuilder.DropTable(
                name: "handoveritems");

            migrationBuilder.DropTable(
                name: "handovertemplatedetails");

            migrationBuilder.DropTable(
                name: "helplinks");

            migrationBuilder.DropTable(
                name: "hiringbudget");

            migrationBuilder.DropTable(
                name: "hiringbudgetitems");

            migrationBuilder.DropTable(
                name: "holidayallowancesetups");

            migrationBuilder.DropTable(
                name: "holidays");

            migrationBuilder.DropTable(
                name: "increments");

            migrationBuilder.DropTable(
                name: "jobapplications");

            migrationBuilder.DropTable(
                name: "kpiemployees");

            migrationBuilder.DropTable(
                name: "kpitemplates");

            migrationBuilder.DropTable(
                name: "kratemplates");

            migrationBuilder.DropTable(
                name: "kravsgoals");

            migrationBuilder.DropTable(
                name: "labelinfo");

            migrationBuilder.DropTable(
                name: "latedeductions");

            migrationBuilder.DropTable(
                name: "leaves_dev");

            migrationBuilder.DropTable(
                name: "loanhalts");

            migrationBuilder.DropTable(
                name: "loaninterestupdates");

            migrationBuilder.DropTable(
                name: "loanreturns");

            migrationBuilder.DropTable(
                name: "maternityleave");

            migrationBuilder.DropTable(
                name: "maternityleavesettings");

            migrationBuilder.DropTable(
                name: "milestones");

            migrationBuilder.DropTable(
                name: "offboarddocs");

            migrationBuilder.DropTable(
                name: "offboardingchecklists");

            migrationBuilder.DropTable(
                name: "organizationhierarchy");

            migrationBuilder.DropTable(
                name: "overtimesettings");

            migrationBuilder.DropTable(
                name: "performanceboxconfigs");

            migrationBuilder.DropTable(
                name: "postoffices");

            migrationBuilder.DropTable(
                name: "preonboardingquizzes");

            migrationBuilder.DropTable(
                name: "preprocesschecklists");

            migrationBuilder.DropTable(
                name: "processlocks");

            migrationBuilder.DropTable(
                name: "productionrecords");

            migrationBuilder.DropTable(
                name: "productiontemplates");

            migrationBuilder.DropTable(
                name: "projectcontributors");

            migrationBuilder.DropTable(
                name: "projecthierarchy");

            migrationBuilder.DropTable(
                name: "projects");

            migrationBuilder.DropTable(
                name: "queryprocesshistories");

            migrationBuilder.DropTable(
                name: "rawdatauploadapp");

            migrationBuilder.DropTable(
                name: "rawdatauploads");

            migrationBuilder.DropTable(
                name: "recruitmentvariables");

            migrationBuilder.DropTable(
                name: "reocurrence");

            migrationBuilder.DropTable(
                name: "reportpermissions");

            migrationBuilder.DropTable(
                name: "reporttempletes");

            migrationBuilder.DropTable(
                name: "ReportUserTracking");

            migrationBuilder.DropTable(
                name: "requisitionquestions");

            migrationBuilder.DropTable(
                name: "resignrequests");

            migrationBuilder.DropTable(
                name: "resourcetemplates");

            migrationBuilder.DropTable(
                name: "salarycolumns");

            migrationBuilder.DropTable(
                name: "salaryholds");

            migrationBuilder.DropTable(
                name: "salaryimpacts");

            migrationBuilder.DropTable(
                name: "salaryprocesseddata_buyers");

            migrationBuilder.DropTable(
                name: "salarysetups");

            migrationBuilder.DropTable(
                name: "salarytemplatecomponents");

            migrationBuilder.DropTable(
                name: "settlement_process_datas");

            migrationBuilder.DropTable(
                name: "settlement_setup_tests");

            migrationBuilder.DropTable(
                name: "shiftadjusts");

            migrationBuilder.DropTable(
                name: "skills");

            migrationBuilder.DropTable(
                name: "skilltemplates");

            migrationBuilder.DropTable(
                name: "stamps");

            migrationBuilder.DropTable(
                name: "subapprovallevels");

            migrationBuilder.DropTable(
                name: "summaryquestionnairetemplate");

            migrationBuilder.DropTable(
                name: "supervisorreviews");

            migrationBuilder.DropTable(
                name: "teamhierarchy");

            migrationBuilder.DropTable(
                name: "trainingmodulestatus");

            migrationBuilder.DropTable(
                name: "userhandoveritems");

            migrationBuilder.DropTable(
                name: "useroffboardchecklists");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "verifications");

            migrationBuilder.DropTable(
                name: "workexperiences");

            migrationBuilder.DropTable(
                name: "jobmilestones");

            migrationBuilder.DropTable(
                name: "assignments");

            migrationBuilder.DropTable(
                name: "appraisalcycleemployees");

            migrationBuilder.DropTable(
                name: "states");

            migrationBuilder.DropTable(
                name: "doctype");

            migrationBuilder.DropTable(
                name: "attendancebonussettings");

            migrationBuilder.DropTable(
                name: "bankbranches");

            migrationBuilder.DropTable(
                name: "paths");

            migrationBuilder.DropTable(
                name: "empleaveavails");

            migrationBuilder.DropTable(
                name: "exitinterviewtemplates");

            migrationBuilder.DropTable(
                name: "variabledata");

            migrationBuilder.DropTable(
                name: "handovercategories");

            migrationBuilder.DropTable(
                name: "hiringbudgetcategories");

            migrationBuilder.DropTable(
                name: "kpimasters");

            migrationBuilder.DropTable(
                name: "goalemps");

            migrationBuilder.DropTable(
                name: "kraemps");

            migrationBuilder.DropTable(
                name: "formlabels");

            migrationBuilder.DropTable(
                name: "loaninstallments");

            migrationBuilder.DropTable(
                name: "jobdescriptiontemplates");

            migrationBuilder.DropTable(
                name: "performanceboxsetups");

            migrationBuilder.DropTable(
                name: "policestations");

            migrationBuilder.DropTable(
                name: "projectappraisals");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "requisitions");

            migrationBuilder.DropTable(
                name: "requisitiontemplatequestions");

            migrationBuilder.DropTable(
                name: "salarytemplates");

            migrationBuilder.DropTable(
                name: "empreleases");

            migrationBuilder.DropTable(
                name: "finalsettlements");

            migrationBuilder.DropTable(
                name: "salaryprocesseddatas");

            migrationBuilder.DropTable(
                name: "skillmasters");

            migrationBuilder.DropTable(
                name: "summaryquestions");

            migrationBuilder.DropTable(
                name: "trainingmodule");

            migrationBuilder.DropTable(
                name: "userhandovercategories");

            migrationBuilder.DropTable(
                name: "resumes");

            migrationBuilder.DropTable(
                name: "banks");

            migrationBuilder.DropTable(
                name: "careerpath");

            migrationBuilder.DropTable(
                name: "handoverstage");

            migrationBuilder.DropTable(
                name: "hiringbudgetstages");

            migrationBuilder.DropTable(
                name: "kramasters");

            migrationBuilder.DropTable(
                name: "loanmains");

            migrationBuilder.DropTable(
                name: "districts");

            migrationBuilder.DropTable(
                name: "appraisalcycles");

            migrationBuilder.DropTable(
                name: "ReportGroup");

            migrationBuilder.DropTable(
                name: "requisitionquestiontemplates");

            migrationBuilder.DropTable(
                name: "salarytemplatenames");

            migrationBuilder.DropTable(
                name: "allowancevariables");

            migrationBuilder.DropTable(
                name: "fixedcomponents");

            migrationBuilder.DropTable(
                name: "leaves");

            migrationBuilder.DropTable(
                name: "newcomponents");

            migrationBuilder.DropTable(
                name: "training");

            migrationBuilder.DropTable(
                name: "userhandoverstages");

            migrationBuilder.DropTable(
                name: "applicants");

            migrationBuilder.DropTable(
                name: "handoverdepartments");

            migrationBuilder.DropTable(
                name: "hiringbudgettemplates");

            migrationBuilder.DropTable(
                name: "loanrequests");

            migrationBuilder.DropTable(
                name: "salarycomponents");

            migrationBuilder.DropTable(
                name: "userhandoverdepartments");

            migrationBuilder.DropTable(
                name: "jobposts");

            migrationBuilder.DropTable(
                name: "handovertemplates");

            migrationBuilder.DropTable(
                name: "loansetups");

            migrationBuilder.DropTable(
                name: "userhandovertemplates");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "designations");

            migrationBuilder.DropTable(
                name: "floors");

            migrationBuilder.DropTable(
                name: "lines");

            migrationBuilder.DropTable(
                name: "shifts");

            migrationBuilder.DropTable(
                name: "subsections");

            migrationBuilder.DropTable(
                name: "units");

            migrationBuilder.DropTable(
                name: "grades");

            migrationBuilder.DropTable(
                name: "sections");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "companys");

            migrationBuilder.DropTable(
                name: "countries");
        }
    }
}
