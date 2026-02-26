-- drop table hr_rawdata_attend
create table hr_rawdata_attend (

    comid varchar(50) not null default '0',
    deviceno varchar(15),
    cardno varchar(15),
    fpid varchar(15),
    empid varchar(50) not null,
    punchdate timestamptz not null,
    punchtime timestamptz not null,
    stno bigint,
    inout varchar(10),
    ovnmark varchar(15),
    isnew smallint not null default 0,
    pcname varchar(15),
    luserid int
);

-- drop table hr_tempcount1_attend
CREATE TABLE hr_tempcount1_attend (
    comid VARCHAR(128) NOT NULL,
    empid VARCHAR(50),
    countd FLOAT DEFAULT 0, -- Default value for cnt column
    countd1 FLOAT,
    code VARCHAR(10),
    code1 VARCHAR(10),
    Punchdate TIMESTAMPTZ, -- TIMESTAMP WITH TIME ZONE
    datetime1 TIMESTAMPTZ,
    datetime2 TIMESTAMPTZ,
    vard VARCHAR(50),
    vard1 VARCHAR(50),
    datetime3 TIMESTAMPTZ,
    vard2 VARCHAR(50),
    count2 INTEGER,
    shiftid varchar(50) not null,
    shiftin TIMESTAMPTZ,
    timein TIMESTAMPTZ,
    timeout TIMESTAMPTZ,
    timein2nd TIMESTAMPTZ,
    timeout1st TIMESTAMPTZ
);
