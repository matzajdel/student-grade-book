CREATE OR REPLACE FUNCTION CalculateFinalGrade(
    p_user_id INT,
    p_subject_id INT
)
RETURNS TABLE (
    "ResultUserId" INT,
    "ResultSubjectId" INT,
    "ExamWeightedAvg" NUMERIC(5,2),
    "AbsencePenalty" NUMERIC(5,2),
    "FinalGrade" NUMERIC(5,2)
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_weighted_avg NUMERIC(5,2);
    v_absence_penalty NUMERIC(5,2);
BEGIN
    SELECT COALESCE(SUM(eg."Grade" * e."Weight") / NULLIF(SUM(e."Weight"), 0), 0.0)
    INTO v_weighted_avg
    FROM "ExamGrades" eg
    JOIN "Exams" e ON eg."ExamId" = e."ExamId"
    WHERE eg."StudentId" = p_user_id
      AND e."SubjectId" = p_subject_id;

    SELECT (COUNT(*) * 0.5)::NUMERIC(5,2)
    INTO v_absence_penalty
    FROM "Attendances" a
    JOIN "Classes" c ON a."ClassId" = c."ClassId"
    WHERE a."StudentId" = p_user_id
        AND c."SubjectId" = p_subject_id
        AND a."IsPresent" = FALSE;

    "ResultUserId" := p_user_id;
    "ResultSubjectId" := p_subject_id;
    "ExamWeightedAvg" := v_weighted_avg;
    "AbsencePenalty" := v_absence_penalty;
    "FinalGrade" := GREATEST(v_weighted_avg - v_absence_penalty, 2.0);

    RETURN NEXT;
END;
$$;