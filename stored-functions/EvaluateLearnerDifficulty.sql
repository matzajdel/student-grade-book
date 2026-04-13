CREATE OR REPLACE FUNCTION public.EvaluateLecturerDifficulty(
    p_lecturer_id INT
)
RETURNS TABLE (
    "OutLecturerName" TEXT,
    "OutTotalGrades" INT,
    "OutAverageGrade" NUMERIC(4,2),
    "OutGlobalAverage" NUMERIC(4,2),
    "OutPassRatePercent" NUMERIC(5,2),
    "OutComparison" TEXT,
    "OutDifficultyVerdict" TEXT
) 
LANGUAGE plpgsql
AS $$
DECLARE
    v_lecturer_name TEXT;
    v_lecturer_avg NUMERIC(4,2);
    v_global_avg NUMERIC(4,2);
    v_pass_rate NUMERIC(5,2);
    v_total_grades INT;
    v_difficulty TEXT;
    v_comparison TEXT;
BEGIN
    SELECT (l."FirstName" || ' ' || l."LastName")
    INTO v_lecturer_name
    FROM "Lecturers" l
    WHERE l."LecturerId" = p_lecturer_id;

    IF v_lecturer_name IS NULL THEN
        RETURN;
    END IF;

    SELECT
        AVG(eg."Grade")::NUMERIC(4,2),
        (SUM(CASE WHEN eg."Grade" >= 3.0 THEN 1 ELSE 0 END)::NUMERIC / NULLIF(COUNT(*), 0)) * 100,
        COUNT(*)
    INTO
        v_lecturer_avg,
        v_pass_rate,
        v_total_grades
    FROM "Subjects" s
    JOIN "Exams" e ON s."SubjectId" = e."SubjectId"
    JOIN "ExamGrades" eg ON e."ExamId" = eg."ExamId"
    WHERE s."LecturerId" = p_lecturer_id;

    IF v_lecturer_avg IS NULL THEN
        RETURN;
    END IF;

    SELECT AVG("Grade")::NUMERIC(4,2) INTO v_global_avg FROM "ExamGrades";

    IF v_lecturer_avg < v_global_avg - 0.5 THEN
        v_comparison := 'Znacznie surowszy niż średnia uczelni';
    ELSIF v_lecturer_avg > v_global_avg + 0.5 THEN
        v_comparison := 'Znacznie łagodniejszy niż średnia uczelni';
    ELSE
        v_comparison := 'Porównywalny ze średnią uczelni';
    END IF;

    IF v_pass_rate < 50.0 THEN
        v_difficulty := 'Egzaminator rygorystyczny';
    ELSIF v_lecturer_avg < 3.2 THEN
        v_difficulty := 'Bardzo trudny';
    ELSE
        v_difficulty := 'Średni';
    END IF;

    "OutLecturerName" := v_lecturer_name;
    "OutTotalGrades" := v_total_grades;
    "OutAverageGrade" := v_lecturer_avg;
    "OutGlobalAverage" := v_global_avg;
    "OutPassRatePercent" := v_pass_rate::NUMERIC(5,2);
    "OutComparison" := v_comparison;
    "OutDifficultyVerdict" := v_difficulty;

    RETURN NEXT;
END;
$$;