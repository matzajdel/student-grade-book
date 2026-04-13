import React, { useState, useEffect } from 'react';
import axios from 'axios';
import SubjectDetails from './SubjectDetails';
import './css/Subjects.css';

const Subjects = ({ userType, userId }) => {
  const [selectedSubject, setSelectedSubject] = useState(null);
  const [subjects, setSubjects] = useState([]);

  // Przykładowe dane przedmiotów
  // const subjects = [
  //   { id: 1, name: 'Matematyka Dyskretna', teacher: 'dr Jan Kowalski', semester: 5 },
  //   { id: 2, name: 'Programowanie Obiektowe', teacher: 'mgr Anna Nowak', semester: 5 },
  //   { id: 3, name: 'Bazy Danych', teacher: 'dr Piotr Wiśniewski', semester: 5 },
  //   { id: 4, name: 'Algorytmy i Struktury Danych', teacher: 'prof. Maria Zielińska', semester: 5 },
  //   { id: 5, name: 'Język Angielski', teacher: 'mgr Tom Smith', semester: 5 },
  // ];

  useEffect(() => {
    if (userId === undefined || userId === null) return;

    const fetchSubjects = async () => {
      try {
        const url = userType === 'Student'
          ? `https://localhost:7023/api/students/${userId}/subjects`
          : `https://localhost:7023/api/lecturers/${userId}/subjects`;

        const response = await axios.get(url);
        console.log(response)
        setSubjects(response.data)
      } catch (error) {
        console.error('Error fetching subjects:', error);
      }
    };

    fetchSubjects();
  }, [userId, userType]);

  if (selectedSubject) {
    return <SubjectDetails subject={selectedSubject} userType={userType} userId={userId} onBack={() => setSelectedSubject(null)} />;
  }

  return (
    <div className="subjects-section">
      <h2>Lista Przedmiotów</h2>
      <div className="subjects-grid">
        {subjects.map((subject) => (
          <div key={subject.subjectId} className="subject-card" onClick={() => setSelectedSubject(subject)}>
            <div className="subject-header">
              <h3>{subject.subjectName}</h3>
            </div>
            <div className="subject-details">
              {userType === 'Student' && (
                <p><strong>Prowadzący:</strong> {subject.lecturer.firstName} {subject.lecturer.lastName}</p>
              )}
              <p><strong>Semestr:</strong> {subject.group.groupName}</p>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default Subjects;
