using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Halda.DataAccess.Migrations.AuditLogDb
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLog",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    userid = table.Column<string>(type: "text", nullable: true),
                    action = table.Column<string>(type: "text", nullable: true),
                    tablename = table.Column<string>(type: "text", nullable: true),
                    changedat = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    oldvalues = table.Column<string>(type: "text", nullable: true),
                    newvalues = table.Column<string>(type: "text", nullable: true),
                    changedcolumns = table.Column<string>(type: "text", nullable: true),
                    username = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("pk_auditlog", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country",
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
                    table.PrimaryKey("pk_country", x => x.countryid);
                });

            migrationBuilder.CreateTable(
                name: "company",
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
                    table.PrimaryKey("pk_company", x => x.id);
                    table.ForeignKey(
                        name: "fk_company_country_countryid",
                        column: x => x.countryid,
                        principalTable: "country",
                        principalColumn: "countryid");
                });

            migrationBuilder.CreateTable(
                name: "state",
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
                    table.PrimaryKey("pk_state", x => x.id);
                    table.ForeignKey(
                        name: "fk_state_country_countryid",
                        column: x => x.countryid,
                        principalTable: "country",
                        principalColumn: "countryid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "department",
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
                    table.PrimaryKey("pk_department", x => x.id);
                    table.ForeignKey(
                        name: "fk_department_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "grade",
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
                    table.PrimaryKey("pk_grade", x => x.id);
                    table.ForeignKey(
                        name: "fk_grade_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "city",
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
                    table.PrimaryKey("pk_city", x => x.id);
                    table.ForeignKey(
                        name: "fk_city_country_countryid",
                        column: x => x.countryid,
                        principalTable: "country",
                        principalColumn: "countryid");
                    table.ForeignKey(
                        name: "fk_city_state_stateid",
                        column: x => x.stateid,
                        principalTable: "state",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "designation",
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
                    table.PrimaryKey("pk_designation", x => x.id);
                    table.ForeignKey(
                        name: "fk_designation_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_designation_department_departmentid",
                        column: x => x.departmentid,
                        principalTable: "department",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_designation_grade_gradeid",
                        column: x => x.gradeid,
                        principalTable: "grade",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobdescriptiontemplate",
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
                    table.PrimaryKey("pk_jobdescriptiontemplate", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobdescriptiontemplate_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobdescriptiontemplate_department_departmentid",
                        column: x => x.departmentid,
                        principalTable: "department",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobdescriptiontemplate_designation_designationid",
                        column: x => x.designationid,
                        principalTable: "designation",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobpost",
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
                    table.PrimaryKey("pk_jobpost", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobpost_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobpost_designation_designationid",
                        column: x => x.designationid,
                        principalTable: "designation",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "user",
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
                    table.PrimaryKey("pk_user", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_user_department_departmentid",
                        column: x => x.departmentid,
                        principalTable: "department",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_user_designation_designationid",
                        column: x => x.designationid,
                        principalTable: "designation",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "milestone",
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
                    table.PrimaryKey("pk_milestone", x => x.id);
                    table.ForeignKey(
                        name: "fk_milestone_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_milestone_jobdescriptiontemplate_jobdescriptionid",
                        column: x => x.jobdescriptionid,
                        principalTable: "jobdescriptiontemplate",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "applicant",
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
                    table.PrimaryKey("pk_applicant", x => x.applicantid);
                    table.ForeignKey(
                        name: "fk_applicant_jobpost_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobpost",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobmilestone",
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
                    table.PrimaryKey("pk_jobmilestone", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobmilestone_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobmilestone_jobpost_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobpost",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "jobapplication",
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
                    table.PrimaryKey("pk_jobapplication", x => x.id);
                    table.ForeignKey(
                        name: "fk_jobapplication_applicant_applicantid",
                        column: x => x.applicantid,
                        principalTable: "applicant",
                        principalColumn: "applicantid");
                    table.ForeignKey(
                        name: "fk_jobapplication_company_companyid",
                        column: x => x.companyid,
                        principalTable: "company",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_jobapplication_jobpost_jobpostid",
                        column: x => x.jobpostid,
                        principalTable: "jobpost",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_applicant_jobpostid",
                table: "applicant",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_city_countryid",
                table: "city",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "ix_city_stateid",
                table: "city",
                column: "stateid");

            migrationBuilder.CreateIndex(
                name: "ix_company_countryid",
                table: "company",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "ix_department_companyid",
                table: "department",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_designation_companyid",
                table: "designation",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_designation_departmentid",
                table: "designation",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_designation_gradeid",
                table: "designation",
                column: "gradeid");

            migrationBuilder.CreateIndex(
                name: "ix_grade_companyid",
                table: "grade",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobapplication_applicantid",
                table: "jobapplication",
                column: "applicantid");

            migrationBuilder.CreateIndex(
                name: "ix_jobapplication_companyid",
                table: "jobapplication",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobapplication_jobpostid",
                table: "jobapplication",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_jobdescriptiontemplate_companyid",
                table: "jobdescriptiontemplate",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobdescriptiontemplate_departmentid",
                table: "jobdescriptiontemplate",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_jobdescriptiontemplate_designationid",
                table: "jobdescriptiontemplate",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_jobmilestone_companyid",
                table: "jobmilestone",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobmilestone_jobpostid",
                table: "jobmilestone",
                column: "jobpostid");

            migrationBuilder.CreateIndex(
                name: "ix_jobpost_companyid",
                table: "jobpost",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_jobpost_designationid",
                table: "jobpost",
                column: "designationid");

            migrationBuilder.CreateIndex(
                name: "ix_milestone_companyid",
                table: "milestone",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_milestone_jobdescriptionid",
                table: "milestone",
                column: "jobdescriptionid");

            migrationBuilder.CreateIndex(
                name: "ix_state_countryid",
                table: "state",
                column: "countryid");

            migrationBuilder.CreateIndex(
                name: "ix_user_companyid",
                table: "user",
                column: "companyid");

            migrationBuilder.CreateIndex(
                name: "ix_user_departmentid",
                table: "user",
                column: "departmentid");

            migrationBuilder.CreateIndex(
                name: "ix_user_designationid",
                table: "user",
                column: "designationid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLog");

            migrationBuilder.DropTable(
                name: "city");

            migrationBuilder.DropTable(
                name: "jobapplication");

            migrationBuilder.DropTable(
                name: "jobmilestone");

            migrationBuilder.DropTable(
                name: "milestone");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropTable(
                name: "state");

            migrationBuilder.DropTable(
                name: "applicant");

            migrationBuilder.DropTable(
                name: "jobdescriptiontemplate");

            migrationBuilder.DropTable(
                name: "jobpost");

            migrationBuilder.DropTable(
                name: "designation");

            migrationBuilder.DropTable(
                name: "department");

            migrationBuilder.DropTable(
                name: "grade");

            migrationBuilder.DropTable(
                name: "company");

            migrationBuilder.DropTable(
                name: "country");
        }
    }
}
