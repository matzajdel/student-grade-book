import { useState, useEffect } from 'react';
import axios from 'axios';
import './css/Statistics.css';

const Statistics = ({ userType, userId }) => {
  const isStudent = userType === 'Student';

  const [studentStats, setStudentStats] = useState([]);
  const [lecturerStats, setLecturerStats] = useState([]);
  // Mock data for Student
  // const studentStats = {
  //   studentId: 123456,
  //   globalGPA: 4.2,
  //   totalAttendancePercent: 85,
  //   examsPassed: 12,
  //   examsFailed: 1,
  //   status: "GOOD"
  // };
  useEffect(() => {
    if (userId === undefined || userId === null) return;

    const fetchStudentStats = async () => {
      try {
        const url = `https://localhost:7023/api/students/${userId}/report`
        
        const response = await axios.get(url);
        setStudentStats(response.data)
        console.log(response)
      } catch (error) {
        console.error('Error fetching student stats:', error);
      }
    };

    
    const fetchLecturerStats = async () => {
      try {
        const url = `https://localhost:7023/api/lecturers/${userId}/report`;

        const response = await axios.get(url);
        setLecturerStats(response.data)
        console.log(response)
      } catch (error) {
        console.error('Error fetching lecturer stats:', error);
      }
    };

    if (isStudent)  fetchStudentStats();
    else fetchLecturerStats();
  }, [userId, userType, isStudent])

  // Mock data for Lecturer
  // const lecturerStats = {
  //   Lecturer: "dr Jan Kowalski",
  //   TotalGradesGiven: 150,
  //   AverageGrade: 3.85,
  //   GlobalAverage: 3.50,
  //   PassRatePercent: 78.5,
  //   Comparison: "Powyżej średniej",
  //   DifficultyVerdict: "Umiarkowany"
  // };

  if (isStudent) {
    return (
      <div className="statistics-section">
        <h2>Statystyki Studenta</h2>
        <div className="stats-grid">
        <div className="stats-row full-width">
          <div className="stat-card">
            <h3>Średnia ocen (GPA)</h3>
            <div className="stat-value">{studentStats.globalGPA}</div>
          </div>
          <div className="stat-card">
            <h3>Frekwencja</h3>
            <div className="stat-value">{studentStats.totalAttendancePercent}%</div>
          </div>
          <div className="stat-card">
            <h3>Egzaminy Zaliczone</h3>
            <div className="stat-value success">{studentStats.examsPassed}</div>
          </div>
          <div className="stat-card">
            <h3>Egzaminy Niezdane</h3>
            <div className="stat-value danger">{studentStats.examsFailed}</div>
          </div>
        </div>
        <div className="stat-card full-width">
          <h3>Status Studenta</h3>
            <div className={`stat-value status-${studentStats.status}`}>
              {studentStats.status}
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="statistics-section">
      <h2>Statystyki Prowadzącego</h2>
      <div className="lecturer-info">
        <h3>{lecturerStats.outLecturerName}</h3>
      </div>
      <div className="stats-grid">
        <div className="stats-row full-width">
          <div className="stat-card">
            <h3>Wystawione oceny</h3>
            <div className="stat-value">{lecturerStats.outTotalGrades}</div>
          </div>
          <div className="stat-card">
            <h3>Średnia ocen</h3>
            <div className="stat-value">{lecturerStats.outAverageGrade}</div>
          </div>
          <div className="stat-card">
            <h3>Średnia globalna</h3>
            <div className="stat-value">{lecturerStats.outGlobalAverage}</div>
          </div>
        </div>
        <div className="stat-card full-width">
          <h3>Porównanie</h3>
          <div className="stat-value">{lecturerStats.outComparison}</div>
        </div>
        <div className="stat-card full-width">
          <h3>Werdykt trudności</h3>
          <div className="stat-value verdict">{lecturerStats.outDifficultyVerdict}</div>
        </div>
      </div>
    </div>
  );
};

export default Statistics;
