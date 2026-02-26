--DROP TABLE IF EXISTS AttendanceProcesseddata;

CREATE TABLE AttendanceProcesseddata (
    id UUId PRIMARY KEY dEFAULT gen_random_uuid(),
    employeeid VARCHAR(50) NOT NULL,
    companyid VARCHAR(50) NOT NULL,
    companyname VARCHAR(100) NOT NULL,
    cardno VARCHAR(50),
    deviceno VARCHAR(50),
    punchdate timestamptz NOT NULL,
    inpunchtime timestamptz,
    outpunchtime timestamptz,
    inpunchtime2 timestamptz,
    outpunchtime2 timestamptz,
    workedtime INTERVAL,
    overtime INTERVAL,
    overtime2 INTERVAL,
    status VARCHAR(10),
    status2 VARCHAR(10),
    continuouslate real NOT NULL DEFAULT 0,
    continuousabsence real NOT NULL DEFAULT 0,
    isoffday boolean NOT NULL DEFAULT false,
    remarks VARCHAR(255),
    departmentid VARCHAR(50),
    departmentname VARCHAR(100),
    designationid VARCHAR(50),
    designationname VARCHAR(100),
    sectionid VARCHAR(50),
    sectionname VARCHAR(100),
    lineid VARCHAR(50),
    linename VARCHAR(100),
    floorid VARCHAR(50),
    floorname VARCHAR(100),
    shiftid text,
    shiftname character varying(100),
    shifttype text,
    payrollvalue real,
	lateduration INTERVAL,
    regulartime INTERVAL
);

--ALTER TABLE attendanceprocesseddata
--ADD COLUMN payrollvalue real;

DROP TABLE IF EXISTS AttendanceProcesseddata_Temp;

CREATE TABLE attendanceProcesseddata_temp (
    id UUId PRIMARY KEY dEFAULT gen_random_uuid(),
    employeeid VARCHAR(50) NOT NULL,
    companyid VARCHAR(50) NOT NULL,
    companyname VARCHAR(100) NOT NULL,
    JoinDate timestamptz,    
    cardno VARCHAR(50),
    deviceno VARCHAR(50),
    punchdate timestamptz NOT NULL,
    inpunchtime timestamptz,
    outpunchtime timestamptz,
    inpunchtime2 timestamptz,
    outpunchtime2 timestamptz,
    workedtime INTERVAL,
    overtime INTERVAL,
    overtime2 INTERVAL,
    status VARCHAR(10),
    status2 VARCHAR(10),
    continuouslate real NOT NULL DEFAULT 0,
    continuousabsence real NOT NULL DEFAULT 0,
    isoffday boolean NOT NULL DEFAULT false,
    remarks VARCHAR(255),
    departmentid VARCHAR(50),
    departmentname VARCHAR(100),
    designationid VARCHAR(50),
    designationname VARCHAR(100),
    sectionid VARCHAR(50),
    sectionname VARCHAR(100),
    lineid VARCHAR(50),
    linename VARCHAR(100),
    floorid VARCHAR(50),
    floorname VARCHAR(100),
    shiftid text,
    shiftName VARCHAR(100),
    shifttype text,
    isgeneraldutyonweekdayoronholiday BOOLEAN NOT	NULL DEFAULT FALSE,
    isabsentingeneraldutyonweekdayoronholiday BOOLEAN NOT	NULL DEFAULT FALSE,
	lateduration INTERVAL,
    isnightshift boolean NOT NULL DEFAULT false,
    regulartime INTERVAL
);
--  data type change
--ALTER TABLE AttendanceProcesseddata_Temp
--ALTER COLUMN employeeid TYPE INT;


-- column name remane
--ALTER TABLE AttendanceProcesseddata_Temp
--RENAME COLUMN employeeid TO emp_id;


-- change with data conversion
--ALTER TABLE AttendanceProcesseddata_Temp
--ALTER COLUMN employeeid TYPE INT USING employeeid::INT;

--ALTER TABLE AttendanceProcesseddata_Temp
--ADD COLUMN JoinDate timestamptz;

--ALTER TABLE AttendanceProcesseddata_Temp
--DROP COLUMN shiftid;

--ALTER TABLE AttendanceProcesseddata_Temp
--ALTER COLUMN status SET DEFAULT 'Present';

--ALTER TABLE AttendanceProcesseddata_Temp
--ALTER COLUMN status DROP DEFAULT;

--ALTER TABLE AttendanceProcesseddata_Temp
--ALTER COLUMN employeeid SET NOT NULL;

