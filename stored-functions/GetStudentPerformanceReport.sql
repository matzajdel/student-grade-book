CREATE OR REPLACE FUNCTION GetStudentPerformanceReport(
    p_student_id INT
)
RETURNS TABLE (
    "StudentId" INT,
    "GlobalGPA" NUMERIC(4,2),
    "TotalAttendancePercent" NUMERIC(5,2),
    "ExamsPassed" INT,
    "ExamsFailed" INT,
    "Status" TEXT
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_exists BOOLEAN;
    v_global_avg NUMERIC(4,2);
    v_attendance NUMERIC(5,2);
    v_exams_passed INT;
    v_exams_failed INT;
BEGIN
    SELECT EXISTS (
        SELECT 1 FROM "Students" s
        WHERE s."StudentId" = p_student_id
    )
    INTO v_exists;

    IF NOT v_exists THEN
        RAISE NOTICE 'Nie znaleziono studenta o Id: %', p_student_id;
        RETURN;
    END IF;

    SELECT AVG(eg."Grade")::NUMERIC(4,2)
    INTO v_global_avg
    FROM "ExamGrades" eg 
    WHERE eg."StudentId" = p_student_id; 

    SELECT
        (SUM(CASE WHEN a."IsPresent" THEN 1 ELSE 0 END)::NUMERIC / NULLIF(COUNT(*), 0)) * 100
    INTO v_attendance
    FROM "Attendances" a
    WHERE a."StudentId" = p_student_id;

    SELECT
        SUM(CASE WHEN eg."Grade" >= 3.0 THEN 1 ELSE 0 END),
        SUM(CASE WHEN eg."Grade" < 3.0 THEN 1 ELSE 0 END)
    INTO v_exams_passed, v_exams_failed
    FROM "ExamGrades" eg 
    WHERE eg."StudentId" = p_student_id;

    "StudentId" := p_student_id; 
    "GlobalGPA" := COALESCE(v_global_avg, 0.0);
    "TotalAttendancePercent" := COALESCE(v_attendance, 0.0);
    "ExamsPassed" := COALESCE(v_exams_passed, 0);
    "ExamsFailed" := COALESCE(v_exams_failed, 0);
    "Status" := CASE
        WHEN "GlobalGPA" >= 4.5 THEN 'Excellent'
        WHEN "GlobalGPA" >= 3.0 THEN 'Good'
        ELSE 'At Risk'
    END;

    RETURN NEXT;
END;
$$;