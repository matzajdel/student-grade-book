import React, { useState, useEffect } from 'react';
import axios from 'axios';
import GradingEditor from './GradingEditor';
import GradeHistogram from './GradeHistogram';
import ExamCreator from './ExamCreator';
import './css/SubjectDetails.css';

const SubjectDetails = ({ subject, userType, userId, onBack }) => {
  const isStudent = userType === 'Student';
  const [exams, setExams] = useState([]);
  const [finalGrade, setFinalGrade] = useState([]);
  const [selectedExam, setSelectedExam] = useState(null);
  const [viewingHistogram, setViewingHistogram] = useState(null);
  const [isCreatingExam, setIsCreatingExam] = useState(false);

  // Mock data based on provided JSON structure
  // const exams = [
  //   {
  //     "examId": 1,
  //     "examDate": "2025-01-15T09:00:00.000Z",
  //     "description": "Kolokwium 1 - Grafy",
  //     "weight": 2,
  //     "subject": {
  //       "subjectId": subject.id,
  //       "subjectName": subject.name
  //     },
  //     "grade": {
  //       "examGradeId": 1,
  //       "grade": 4.5
  //     },
  //     "examPrerequisites": [
  //       {
  //         "examPrerequisiteId": 1,
  //         "requiredLevel": 1,
  //         "subject": {
  //           "subjectId": 10,
  //           "subjectName": "Wstęp do matematyki"
  //         }
  //       },
  //       {
  //         "examPrerequisiteId": 2,
  //         "requiredLevel": 2,
  //         "subject": {
  //           "subjectId": 11,
  //           "subjectName": "Logika dla informatyków"
  //         }
  //       }
  //     ],
  //     "predictedGrade": 4.5
  //   },
  //   {
  //     "examId": 2,
  //     "examDate": "2025-02-01T10:00:00.000Z",
  //     "description": "Egzamin końcowy",
  //     "weight": 5,
  //     "subject": {
  //       "subjectId": subject.id,
  //       "subjectName": subject.name
  //     },
  //     "grade": {
  //       "examGradeId": 2,
  //       "grade": null // Not graded yet
  //     },
  //     "examPrerequisites": [],
  //     "predictedGrade": 4.0
  //   }
  // ];
  const fetchExams = async () => {
    try {
      const url = userType === 'Student'
        ? `https://localhost:7023/api/students/${userId}/subjects/${subject.subjectId}/exams`
        : `https://localhost:7023/api/subjects/${subject.subjectId}/exams`;

      const response = await axios.get(url);
      console.log(response);
      setExams(response.data);
    } catch (error) {
      console.error('Error fetching exams:', error);
    }
  };

  useEffect(() => {
    const fetchFinalGrade = async () => {
      try {
        const url = `https://localhost:7023/api/students/${userId}/subjects/${subject.subjectId}/final-grades`;

        const response = await axios.get(url);
        console.log(response);
        setFinalGrade(response.data);
      } catch (error) {
        console.error('Error fetching final grade:', error);
      }
    };

    fetchExams();
    if (isStudent)  fetchFinalGrade();
  }, []);

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleString('pl-PL', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  if (selectedExam) {
    const gradeType = selectedExam.id === 'final' ? 'finalGrade' : 'examGrade';
    return <GradingEditor exam={selectedExam} onClose={() => setSelectedExam(null)} gradeType={gradeType} subject={subject} />;
  }

  if (viewingHistogram) {
    return <GradeHistogram exam={viewingHistogram} onClose={() => setViewingHistogram(null)} />;
  }

  if (isCreatingExam) {
    return (
      <ExamCreator 
        subjectId={subject.subjectId} 
        onClose={() => setIsCreatingExam(false)} 
        onExamCreated={() => {
          fetchExams();
          setIsCreatingExam(false);
        }}
        userId={userId}
      />
    );
  }

  return (
    <div className="subject-details-section">
      <div className="header-actions">
        <button className="back-btn" onClick={onBack}>&larr; Powrót do listy</button>
        {!isStudent && (
          <button className="add-exam-btn" onClick={() => setIsCreatingExam(true)}>
            + Dodaj egzamin
          </button>
        )}
      </div>
      <h2>{subject.subjectName} - Egzaminy</h2>
      
      <table className="exams-table">
        <thead>
          <tr>
            <th>Data egzaminu</th>
            <th>Opis</th>
            <th>Waga</th>
            <th>Wymagania</th>
            {isStudent && <th>Ocena</th>}
            {isStudent && <th>Przewidywana ocena</th>}
            <th>Statystyki</th>
          </tr>
        </thead>
        <tbody>
          {exams.map((exam) => (
            <tr 
              key={exam.examId} 
              onClick={() => !isStudent && setSelectedExam(exam)}
              className={!isStudent ? "clickable-row" : ""}
            >
              <td>{formatDate(exam.examDate)}</td>
              <td>{exam.description}</td>
              <td>{exam.weight}</td>
              <td>
                {exam.examPrerequisites.length > 0 ? (
                  <ul className="prerequisites-list">
                    {exam.examPrerequisites.map(req => (
                      <li key={req.examPrerequisiteId}>
                        {req.subject.subjectName} (Poziom: {req.requiredLevel}/10)
                      </li>
                    ))}
                  </ul>
                ) : (
                  <span className="text-muted">Brak</span>
                )}
              </td>
              {isStudent && (
                <td>
                  {exam.grade && exam.grade.grade ? (
                    <span className="grade-badge">{exam.grade.grade}</span>
                  ) : (
                    <span className="text-muted">-</span>
                  )}
                </td>
              )}
              {isStudent && (
                <td>
                  {exam.predictedGrade === 0 ? 'Brak' : exam.predictedGrade}
                </td>
              )}
              <td>
                <button 
                  className="icon-btn" 
                  onClick={(e) => {
                    e.stopPropagation();
                    setViewingHistogram(exam);
                  }}
                  title="Zobacz histogram"
                >
                  📊
                </button>
              </td>
            </tr>
          ))}
          <tr 
            className={`final-grade-row ${!isStudent ? "clickable-row" : ""}`}
            onClick={() => !isStudent && setSelectedExam({
              description: "Ocena końcowa",
              examDate: new Date().toISOString(),
              id: 'final'
            })}
          >
            <td>-</td>
            <td><strong>Ocena końcowa</strong></td>
            <td>-</td>
            <td>-</td>
            {isStudent && (
              <td>
                <span className="predicted-grade-badge">
                  {finalGrade.grade}
                </span>
              </td>
            )}
            {isStudent && (
              <td>
                {finalGrade.status === "ASSIGNED" ? "Wystawiona" : "Przewidywana"}
              </td>
            )}
            <td>-</td>
          </tr>
        </tbody>
      </table>
    </div>
  );
};

export default SubjectDetails;
