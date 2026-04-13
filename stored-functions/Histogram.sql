CREATE OR REPLACE FUNCTION GetExamGradeHistogram(
    p_exam_id INT
)
RETURNS TABLE (
    Grade NUMERIC(3,1),
    StudentCount INT,
    Percentage NUMERIC(5,2)
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_total_students INT;
BEGIN
    SELECT COUNT(*)
    INTO v_total_students
    FROM "ExamGrades"
    WHERE "ExamId" = p_exam_id;

    IF v_total_students = 0 THEN
        RAISE NOTICE 'Brak ocen dla egzaminu %.', p_exam_id;
        RETURN;
    END IF;

    RETURN QUERY
    WITH grade_scale AS (
        SELECT g::NUMERIC(3,1) AS grade
        FROM (VALUES (2.0),(3.0),(3.5),(4.0),(4.5),(5.0)) AS grades(g)
    ),
    stats AS (
        SELECT eg."Grade", COUNT(*) AS student_count
        FROM "ExamGrades" eg
        WHERE eg."ExamId" = p_exam_id
        GROUP BY eg."Grade"
    )
    SELECT
        gs.grade AS Grade,
        COALESCE(stats.student_count, 0)::INT AS StudentCount,
        (COALESCE(stats.student_count, 0) * 100.0 / v_total_students)::NUMERIC(5,2) AS Percentage
    FROM grade_scale gs
    LEFT JOIN stats ON stats."Grade" = gs.grade
    ORDER BY gs.grade DESC;
END;
$$;