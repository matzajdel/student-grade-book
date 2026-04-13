import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './css/GradingEditor.css';

const GradingEditor = ({ exam, onClose, gradeType, subject }) => {
  // Mock students data for the specific exam
  // const [students, setStudents] = useState([
  //   { id: 101, name: 'Jan Kowalski', grade: 3.5 },
  //   { id: 102, name: 'Anna Nowak', grade: '' },
  //   { id: 103, name: 'Piotr Wiśniewski', grade: 4.0 },
  //   { id: 104, name: 'Maria Zielińska', grade: '' },
  // ]);
  const [students, setStudents] = useState([]);

  useEffect(() => {
    const fetchStudentsWithGrades = async () => {
      try {
        const url = gradeType === 'examGrade'
          ? `https://localhost:7023/api/exams/${exam.examId}/students`
          : `https://localhost:7023/api/subjects/${subject.subjectId}/final-grades`;

        const response = await axios.get(url);
        console.log(response);
        setStudents(response.data);
      } catch (error) {
        console.error('Error fetching students for exam:', error);
      }
    };

    fetchStudentsWithGrades();
  }, [])

  const handleGradeChange = (studentId, newGrade) => {
    setStudents(students.map(s => 
      s.studentId === studentId ? { ...s, grade: newGrade } : s
    ));
  };

  const handleSave = async () => {
    try {
      const url = gradeType === 'examGrade'
        ? `https://localhost:7023/api/exams/${exam.examId}`
        : `https://localhost:7023/api/subjects/${subject.subjectId}/final-grades`;
        
      const payload = students.map(student => ({
        studentId: student.studentId,
        grade: student.grade ? Number(student.grade) : null
      }))

      await axios.put(url, payload);

      console.log(`Zapisano oceny dla egzaminu: ${exam.description}`, students);
      alert('Zapisano oceny!');
      onClose();
    } catch (error) {
      console.error('Error saving grades:', error);
      alert('Wystąpił błąd podczas zapisywania zmian.');
    }
  };

  return (
    <div className="grading-editor-section">
      <div className="grading-editor-container">
        <div className="editor-header">
          <h3>Wpisz oceny</h3>
          <p><strong>Egzamin:</strong> {exam.description}</p>
          <p><strong>Data:</strong> {new Date(exam.examDate).toLocaleDateString()}</p>
        </div>
        
        <table className="grading-list">
          <thead>
            <tr>
              <th>Student</th>
              <th>Ocena (2.0 - 5.0)</th>
            </tr>
          </thead>
          <tbody>
            {students.map(student => (
              <tr key={student.studentId}>
                <td>{student.firstName} {student.lastName}</td>
                <td>
                  <input 
                    type="number" 
                    min="2" 
                    max="5" 
                    step="0.5"
                    value={student.grade} 
                    onChange={(e) => handleGradeChange(student.studentId, e.target.value)}
                    className="grade-input"
                    placeholder="-"
                  />
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        <div className="editor-actions">
          <button className="btn-cancel" onClick={onClose}>Anuluj</button>
          <button className="btn-save" onClick={handleSave}>Zapisz zmiany</button>
        </div>
      </div>
    </div>
  );
};

export default GradingEditor;
