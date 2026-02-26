DROP TABLE IF EXISTS Temp_EmployeeAttendance;

CREATE TABLE Temp_EmployeeAttendance (
    employeeid VARCHAR(50),
    companyid VARCHAR(50),
    count real,
    count1 real,
    code varchar(50),
    code1 varchar(50),
    datetime1 timestamptz NOT NULL,
    datetime2 timestamptz NOT NULL,
    datetime3 timestamptz NOT NULL,
    vchr varchar(50),
    vchr1 varchar(50),
    vchr2 varchar(100)
);
