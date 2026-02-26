-- DROP PROCEDURE public.prc_attendanceprocess(varchar, varchar);

CREATE OR REPLACE PROCEDURE public.prc_attendanceprocess(IN _comid character varying, IN date_input character varying)
 LANGUAGE plpgsql
AS $procedure$
DECLARE
    curr_date date;
    next_date date;
    prev_date date;
	  v_row_count bigint;
BEGIN

	-- CALL public.prc_attendanceprocess('d5ba21d9-e99c-46a5-8ab0-191039dc4e06', '24-oct-2024' );

    -- Parse input date and set related dates
    curr_date := (date_input);
    next_date := curr_date + INTERVAL '1 day';
    prev_date := curr_date - INTERVAL '1 day';

    RAISE NOTICE 'Current Date: %, Next Date: %, Previous Date: %', curr_date, next_date, prev_date;

    Delete from temp_employeeattendance Where companyid = _comid;

    -- Step 1: Insert data from RawDataUploads to RawDataMain
    INSERT INTO rawdatamain (companyid, employeeid, deviceno, cardno, punchdate, punchtime, isprocessed)
    SELECT DISTINCT ru.companyid, ru.employeeid, ru.deviceno, ru.cardno, ru.punchdate,ru.punchtime, false
    FROM rawdatauploads ru
    WHERE ru.companyid = _comid AND (ru.punchdate::date = curr_date 
    	 OR (ru.punchdate::Date = next_date AND ru.punchtime ::TIME < '10:00'))
      AND NOT EXISTS (
          SELECT 1 
          FROM rawdatamain rd
          WHERE rd.companyid = ru.companyid
            AND rd.employeeid IS NOT DISTINCT FROM ru.employeeid
            AND rd.deviceno = ru.deviceno
            AND rd.cardno = ru.cardno
            AND rd.punchdate::Date = ru.punchdate::Date
            AND rd.punchtime = ru.punchtime
      );

    -- Update EmpID - First attempt (Direct Match) for new employees
      update rawdatamain RQ set employeeid=e.id 
    	from employees E 
    	WHERE RQ.companyid = _comid
			          AND RQ.employeeid is null 
			          AND RQ.isdelete = false
			          AND E.fingerid = rq.cardno AND E.isactive = true
			          and E.companyid = RQ.companyid;


    -- Handle Midnight (00:00 AM) Data Transition
    UPDATE rawdatamain SET punchdate = next_date,punchtime = next_date + INTERVAL '1 minute'
    WHERE companyid = _comid AND isdelete = false AND punchdate::date = next_date::date AND punchtime::TIME BETWEEN '00:00:00' AND '00:01:59';

 	RAISE NOTICE 'Employee Insert fist';
	  --Employee Insert
	  
	  -- Step 1: Check if there are any existing processed records for the current date
    SELECT COUNT(*) INTO v_row_count  FROM attendanceprocesseddata  WHERE companyid = _comid AND punchdate = curr_date;
	  RAISE NOTICE 'Employee COUNT';
    -- Scenario 1: No existing processed records - Initial full employee insertion
    IF v_row_count = 0 THEN
        INSERT INTO temp_employeeattendance(
            companyid, employeeid, datetime1, datetime2, datetime3, count, count1, vchr1
        )
		SELECT DISTINCT e.companyid,e.id, curr_date::date,  curr_date::date, curr_date::date,6,6,'R'
        FROM (
            SELECT _comid AS companyid,id,isactive,JoiningDate FROM employees WHERE companyid = _comid AND isactive = true
        ) e
        LEFT JOIN LATERAL (SELECT releasedate FROM empreleases  WHERE companyid = e.companyid  AND empid = e.id  AND isdelete = false) r ON true			
        WHERE (e.isactive = true) AND e.JoiningDate <= curr_date::date;
       
    RAISE NOTICE 'Employee insert';
    -- Scenario 2: Existing processed records - Selective processing
    ELSE      
		RAISE NOTICE 'Employee insert else'; 
        INSERT INTO temp_employeeattendance(companyid, employeeid, datetime1, datetime2, datetime3, count, count1, vchr1)

       SELECT DISTINCT e.companyid, e.id,curr_date::date, curr_date::date, curr_date::date, 6, 6,'R'
        FROM (SELECT _comid AS companyid,id,isactive FROM employees WHERE companyid = _comid AND isactive = true
        ) e
        WHERE e.isactive = true AND e.id NOT IN (
            SELECT employeeid FROM attendanceprocesseddata  WHERE companyid = e.companyid AND punchdate::date = curr_date::date
          )
          AND e.id NOT IN (SELECT employeeid FROM attendanceprocesseddata);
    END IF;
				RAISE NOTICE 'attendanceProcesseddata_temp';

				Delete from attendanceProcesseddata_temp where companyid=_comid and punchdate::date = curr_date;

				INSERT INTO attendanceProcesseddata_temp (employeeid, companyid, companyname, cardno, deviceno, punchdate, inpunchtime, outpunchtime, inpunchtime2, outpunchtime2, workedtime, overtime, overtime2, status, status2, remarks, departmentid, departmentname, designationid, designationname, sectionid, sectionname, lineid, linename, floorid, floorname,joindate,shiftid,shiftName) 
													SELECT 	e.id, e.companyid, c.companyname, e.fingerid, '', te.datetime1, 	null, 		NULL, 		NULL, 			NULL, 			NULL, 	NULL, 		NULL, 		'A', 	'A', 	NULL, e.departmentid, NULL, 		e.designationid, 	NULL, 	    e.sectionid,  NULL, 	e.lineid, NULL, 	e.floorid, NULL,  e.joiningdate, e.shiftid,null FROM employees e 
					INNER JOIN temp_employeeattendance te ON te.companyid = e.companyid AND te.employeeid = e.id
					INNER JOIN companys c ON c.id = e.companyid
					where e.companyid=_comid;
				RAISE NOTICE 'attendanceProcesseddata_temp finish';


-- CALL public.prc_attendanceprocess('d5ba21d9-e99c-46a5-8ab0-191039dc4e06', '24-oct-2024' );
		-- delete who joined after today
		Delete from attendanceProcesseddata_temp  
		Where companyid=_comid and punchdate::date = curr_date and joindate::date>curr_date;
	

		RAISE NOTICE 'joined after today';

		-- delete who release before today
		DELETE FROM attendanceProcesseddata_temp T
		USING (
		    
		SELECT T.companyid , T.employeeid , R.releasedate
		    FROM attendanceProcesseddata_temp T
		    JOIN empreleases R
		    ON T.companyid = R.companyid AND T.employeeid = R.empid
		    WHERE R.isdelete = false
			) AS SubQuery
			WHERE T.companyid = _comid
			  AND T.employeeid = SubQuery.employeeid
			  AND SubQuery.releasedate <= curr_date;
			  
		RAISE NOTICE 'delete who release before today';


		-- update shifts type
		UPDATE attendanceProcesseddata_temp AS a SET shifttype = Case When s.shifttype is null Then 'G' Else s.shifttype End
		 FROM shifts AS s
		WHERE a.companyid = s.companyid   AND a.shiftid=s.id   AND s.companyid = _comid  AND a.punchdate::date =curr_date;
				
RAISE NOTICE 'update shifts type';

	Insert into hr_rawdata_attend(comid,empid,cardno,punchdate ,punchtime,inout)  
	SELECT DISTINCT 			a.companyid,a.employeeid,a.cardno,a.punchDate,a.PunchTime,a.inout
 		FROM rawdatamain a
		INNER JOIN 
    		attendanceprocesseddata_temp B ON a.companyid = B.companyid AND a.employeeid = B.employeeid 
    		Where A.companyid = _comid and A.isdelete = false and a.punchdate::date =curr_date and a.PunchTime::time >'05:30';
		
			
	RAISE NOTICE 'update shifts type';


	RAISE NOTICE 'delte ';

		Delete from hr_tempcount1_attend a Where a.comid = _comid;  
		RAISE NOTICE 'Start working on in time';
	
Insert into hr_tempcount1_attend(comid,empid,punchdate,timein,countd,shiftid) 
				SELECT 	A.comid,A.empid,curr_date AS punch_date,A.punchtime AS punch_time,0 ,'' FROM 
    		hr_rawdata_attend A 
INNER JOIN (SELECT DISTINCT  t.companyid as acomid, t.employeeid as empid FROM attendanceprocesseddata_temp t
		) P
	ON  A.comid = P.acomid  AND A.empid= P.empid
		WHERE  A.punchdate::date = curr_date AND A.punchtime::time > '05:30'
		GROUP BY A.comid,A.empid,A.punchtime;


		RAISE NOTICE 'Ed working on in time';

		RAISE NOTICE 'Deleting from temp count shiftInput';

	   delete
from
	hr_tempcount1_attend
where
	comid = _comid
	and punchdate::date = curr_date
	and timein::time < '13:00'
	and exists (
	select
		1
	from
		shiftadjusts E
	join shifts S on
		S.companyid = E.companyid
		and S.id = E.shiftid
		and S.ShiftIn >= '13:00'
		--AND S.isactive = 0
		and S.ShiftType = 'G'
	where
		E.companyid = hr_tempcount1_attend.comid
		and E.empid = hr_tempcount1_attend.empid
		and E.isdelete = false
		and hr_tempcount1_attend.punchdate between E.fromdate and E.todate
  );
RAISE NOTICE 'Deleting from temp count manuall shift shiftInput';
-- CALL public.prc_attendanceprocess('d5ba21d9-e99c-46a5-8ab0-191039dc4e06', '24-oct-2024' );

-- select * from hr_tempcount1_attend
RAISE NOTICE 'solving night shifts day duty';
Insert into hr_tempcount1_attend(comid,empid,punchdate,timein,countd,shiftid,code) -- Code N For Day Duty
SELECT    R.comid,    R.empid,    R.punchdate,    R.punchtime, 0,   '',    'D' AS status
FROM hr_rawdata_attend R
JOIN LATERAL (
    SELECT s.companyid, s.empid, s.shiftid, s.isdelete
    FROM shiftadjusts s
    WHERE s.companyid = R.comid 
      AND s.empid = R.empid
      AND s.isdelete = false
      AND R.punchdate BETWEEN s.fromdate AND s.todate
) AS E ON TRUE
JOIN LATERAL (
    SELECT s2.companyid, s2.id AS shiftid
    FROM shifts s2
    WHERE s2.companyid = E.companyid
      AND s2.id = E.shiftid
      AND s2.shiftin >= '13:00'
      AND s2.shifttype = 'G'
) AS S ON TRUE
JOIN LATERAL (
    SELECT p.companyid, p.employeeid
    FROM attendanceprocesseddata_temp p
    WHERE p.companyid = E.companyid
      AND p.employeeid = E.empid
) AS P ON TRUE
WHERE R.comid = _comid
  AND R.punchdate::date = curr_date
  AND R.punchtime::time > '13:00'  
GROUP BY R.comid, R.empid,R.punchdate, R.punchtime;

RAISE NOTICE 'solving night shifts day duty';


RAISE NOTICE 'updating in time';

UPDATE attendanceprocesseddata_temp P
SET inpunchtime = T.timein
FROM (
    SELECT companyid, employeeid, inpunchtime
    FROM attendanceprocesseddata_temp
    WHERE companyid = _comid
      AND punchdate::date = curr_date
      AND ShiftType = 'G'
) AS PSub
JOIN (
    SELECT comid, empid, timein
    FROM hr_tempcount1_attend
    WHERE comid = _comid
      AND timein IS NOT NULL
) AS T ON PSub.companyid = T.comid AND PSub.employeeid = T.empid
WHERE P.companyid = PSub.companyid
  AND P.employeeid = PSub.employeeid;


RAISE NOTICE 'updating in time';
-- CALL public.prc_attendanceprocess('d5ba21d9-e99c-46a5-8ab0-191039dc4e06', '24-oct-2024' );

RAISE NOTICE 'updating in time';
Insert into hr_rawdata_attend(comid,empid,cardno,punchdate ,punchtime,inout)  
	SELECT DISTINCT 			a.companyid,a.employeeid,a.cardno,a.punchDate,a.PunchTime,a.inout
 		FROM rawdatamain a
		INNER JOIN 
    		attendanceprocesseddata_temp B ON a.companyid = B.companyid AND a.employeeid = B.employeeid 
    		Where A.companyid = _comid and A.isdelete = false and a.punchdate::date =curr_date and a.PunchTime::time between '05:00' and '05:30';


Insert into hr_rawdata_attend(comid,empid,cardno,punchdate ,punchtime,inout)  
	SELECT DISTINCT 			a.companyid,a.employeeid,a.cardno,a.punchDate,a.PunchTime,a.inout
 		FROM rawdatamain a
		INNER JOIN 
    		attendanceprocesseddata_temp B ON a.companyid = B.companyid AND a.employeeid = B.employeeid 
    		Where A.companyid = _comid and A.isdelete = false and a.punchdate::date =next_date and a.PunchTime::time <'10:30';
RAISE NOTICE 'updating in time';

RAISE NOTICE 'Del';
Delete from hr_tempcount1_attend a Where a.comid = _comid;  

RAISE NOTICE 'Del';

RAISE NOTICE 'working for shift time';
Insert into hr_tempcount1_attend(comid,empid,punchdate,timein,countd,code,shiftid)
SELECT 
    a.comid,
    a.empid,
    '2024-10-24' AS punch_date,
    a.punchtime,
    0 AS column_1,
    0 AS column_2,
	''
FROM hr_rawdata_attend AS a
JOIN LATERAL (
    SELECT 'd5ba21d9-e99c-46a5-8ab0-191039dc4e06' AS comid
    FROM attendanceprocesseddata_temp
    WHERE companyid = a.comid
      AND empid = a.empid
) AS P ON TRUE
WHERE a.comid = 'd5ba21d9-e99c-46a5-8ab0-191039dc4e06'
  AND a.punchdate::date = '2024-10-24'
  --AND a.InOut = 'in'
GROUP BY a.comid, a.empid, a.punchtime;

RAISE NOTICE 'working for shift time';

RAISE NOTICE 'working for shiftname';

-- update shifts type
		UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '10 minutes')::time AND (s.shiftin + INTERVAL '10 minutes')::time;

				UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '15 minutes')::time AND (s.shiftin + INTERVAL '15 minutes')::time;

UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '20 minutes')::time AND (s.shiftin + INTERVAL '20 minutes')::time;

UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '30 minutes')::time AND (s.shiftin + INTERVAL '40 minutes')::time;
UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '50 minutes')::time AND (s.shiftin + INTERVAL '50 minutes')::time;

UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '120 minutes')::time AND (s.shiftin + INTERVAL '120 minutes')::time;

UPDATE hr_tempcount1_attend AS a
SET 
    shiftid = s.id,
    code = s.shiftname
FROM shifts AS s
WHERE a.comid = s.companyid
  AND a.shiftid IS NULL
  AND s.companyid = _comid
  AND s.shifttype = 'S'
  AND a.punchdate::date = curr_date
  AND a.timein::time BETWEEN (s.shiftin - INTERVAL '180 minutes')::time AND (s.shiftin + INTERVAL '180 minutes')::time;
RAISE NOTICE 'working for shiftname';

RAISE NOTICE 'working for hr_tempcount1_attend';
	DELETE FROM hr_tempcount1_attend WHERE comid = _comid;

	INSERT INTO hr_tempcount1_attend (comid, empid, timeout, countd, code,shiftid)
	SELECT a.comid, a.empid, a.punchtime, 0, 'D',''
	FROM hr_rawdata_attend AS a
	JOIN attendanceprocesseddata_temp AS p ON p.companyid = a.comid AND p.employeeid = a.empid
	WHERE a.comid = _comid AND a.punchdate::date = curr_date AND a.punchtime::time > '10:00'::time
	GROUP BY a.comid, a.empid, a.punchtime;

RAISE NOTICE 'working for hr_tempcount1_attend';


RAISE NOTICE 'working for out time hr_tempcount1_attend delete';


--DELETE FROM hr_tempcount1_attend USING (
--  SELECT comid, empid, timeout FROM hr_tempcount1_attend  WHERE comid = _comid) AS t
--CROSS JOIN ( SELECT companyid AS comid,employeeid AS empid,inpunchtime AS timein,punchdate,
--    status AS adjusted
--  FROM
--    attendanceprocesseddata_temp
--  WHERE
--    companyid = _comid
--    AND punchdate = curr_date
--    AND status = '1'
--) AS p
--WHERE
--  hr_tempcount1_attend.comid = t.comid
--  AND hr_tempcount1_attend.empid = t.empid
--  AND t.comid = p.comid
--  AND t.empid = p.empid
--  AND to_char (t.timeout, 'HH24:MI:SS') = to_char (p.timein, 'HH24:MI:SS');



RAISE NOTICE 'working for hr_tempcount1_attend delete';
-- CALL public.prc_attendanceprocess('d5ba21d9-e99c-46a5-8ab0-191039dc4e06', '23-oct-2024' );
RAISE NOTICE 'working for hr_tempcount1_attend update';

 
  UPDATE attendanceprocesseddata_temp AS a
	SET     
    outpunchtime = ht.timeout 
	FROM hr_tempcount1_attend AS ht
	WHERE a.companyid = ht.comid   
    AND a.companyid = _comid 
    and a.shifttype ='G'
	and a.inpunchtime::time >'00:00:00'::time
    AND a.punchdate::date = curr_date
   AND a.inpunchtime::time <> ht.timeout ::time;



RAISE NOTICE 'working for hr_tempcount1_attend time out update';

UPDATE attendanceprocesseddata_temp AS a
	SET     
    inpunchtime = ht.timeout 
	FROM hr_tempcount1_attend AS ht
	WHERE a.companyid = ht.comid   
    AND a.companyid = _comid 
    and a.shifttype ='G'
	and a.inpunchtime::time ='00:00:00'::time
    AND a.punchdate::date = curr_date
  	AND a.inpunchtime::time <> ht.timeout ::time;

RAISE NOTICE 'working for hr_tempcount1_attend time out update';


		RAISE NOTICE 'working for night shift';
		DELETE FROM hr_tempcount1_attend WHERE comid = _comid;

		INSERT INTO hr_tempcount1_attend (comid, empid, timeout, countd, code,shiftid)  -- Code N For Day Duty
		SELECT a.comid, a.empid, a.punchtime, 0, 'D',''
			FROM hr_rawdata_attend AS a
			JOIN attendanceprocesseddata_temp AS p ON p.companyid = a.comid AND p.employeeid = a.empid
			WHERE a.comid = _comid AND a.punchdate::date = next_date AND a.punchtime::time <'05:30' ::time
			GROUP BY a.comid, a.empid, a.punchtime;

-- CALL public.prc_attendanceprocess('d5ba21d9-e99c-46a5-8ab0-191039dc4e06', '24-oct-2024' );
RAISE NOTICE 'working for night shift';

RAISE NOTICE 'For Manual shifting Selection from shift input--Start';

RAISE NOTICE 'For Manual shifting Selection from shift input--Start';
END;
$procedure$
;