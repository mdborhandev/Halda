--DROP TABLE IF EXISTS RawDataMain;

CREATE TABLE RawDataMain (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    employeeid VARCHAR(50),
    companyid VARCHAR(50),
    companyname VARCHAR(100),
    cardno VARCHAR(50),
    deviceno VARCHAR(50),
    punchdate timestamptz NOT NULL,
    punchtime timestamptz NOT NULL,
    isprocessed BOOLEAN DEFAULT FALSE,
    isnew INT,
    isdelete BOOLEAN DEFAULT FALSE,
    inout VARCHAR(10),
    datasource text,
    countryoforigin text
);
