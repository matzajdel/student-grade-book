CREATE OR REPLACE FUNCTION PredictExamGrade(
    p_user_id INT,
    p_target_exam_id INT
)
RETURNS TABLE (
    "ResultUserId" INT,
    "ResultTargetExamId" INT,
    "PredictedGrade" NUMERIC(3,1)
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_predicted_grade NUMERIC(4,2);
BEGIN
    SELECT 
        SUM(ssa.avg_grade * ep."RequiredLevel") / NULLIF(SUM(ep."RequiredLevel"), 0)
    INTO v_predicted_grade
    FROM "ExamPrerequisites" ep
    LEFT JOIN LATERAL (
        SELECT AVG(eg."Grade") AS avg_grade
        FROM "ExamGrades" eg
        JOIN "Exams" e ON eg."ExamId" = e."ExamId"
        WHERE e."SubjectId" = ep."SubjectId"
          AND eg."StudentId" = p_user_id
    ) AS ssa ON TRUE
    WHERE ep."ExamId" = p_target_exam_id
      AND ssa.avg_grade IS NOT NULL;

    IF v_predicted_grade IS NULL THEN
        RETURN;
    END IF;

    "ResultUserId" := p_user_id;
    "ResultTargetExamId" := p_target_exam_id;
    "PredictedGrade" := ROUND(v_predicted_grade, 1);

    RETURN NEXT;
END;
$$;