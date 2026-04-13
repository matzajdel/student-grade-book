import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './css/AttendanceEditor.css';

const AttendanceEditor = ({ event, onClose }) => {
  // Mock students data
  // const [students, setStudents] = useState([
  //   { id: 101, name: 'Jan Kowalski', status: null },
  //   { id: 102, name: 'Anna Nowak', status: null },
  //   { id: 103, name: 'Piotr Wiśniewski', status: null },
  //   { id: 104, name: 'Maria Zielińska', status: null },
  // ]);
  const [students, setStudents] = useState([]);

  useEffect(() => {
    const fetchStudents = async () => {
      try {
        const url = `https://localhost:7023/api/classes/${event.classId}/students`;
        
        const response = await axios.get(url);
        setStudents(response.data)
        console.log(response)
      } catch (error) {
        console.error('Error fetching students:', error);
      }
    }
    
    fetchStudents();
  }, [event]);

  const handleStatusChange = (studentId, isPresent) => {
    setStudents(students.map(s => 
      s.studentId === studentId ? { ...s, isPresent } : s
    ));
  };

  const handleSave = async () => {
    try {
      const url = `https://localhost:7023/api/classes/${event.classId}/attendances`;
      const payload = students.map(student => ({
        studentId: student.studentId,
        isPresent: student.isPresent
      }))

      await axios.put(url, payload);
      alert('Zmiany zostały zapisane!');
      onClose();
    } catch (error) {
      console.error('Error saving attendance:', error);
      alert('Wystąpił błąd podczas zapisywania zmian.');
    }
  };

  return (
    <div className="attendance-editor">
      <div className="editor-header">
        <h3>Uzupełnij obecność</h3>
        <p>{event.subject?.subjectName || 'Przedmiot'} - {new Date(event.classDate).toLocaleString('pl-PL')}</p>
      </div>
      
      <table className="attendance-list">
        <thead>
          <tr>
            <th>Student</th>
            <th className="text-center">Obecny</th>
            <th className="text-center">Nieobecny</th>
            <th className="text-center">Brak wpisu</th>
          </tr>
        </thead>
        <tbody>
          {students.map(student => (
            <tr key={student.studentId}>
              <td>{student.firstName} {student.lastName}</td>
              <td className="text-center">
                <input 
                  type="radio" 
                  name={`status-${student.studentId}`}
                  checked={student.isPresent === true}
                  onChange={() => handleStatusChange(student.studentId, true)}
                />
              </td>
              <td className="text-center">
                <input 
                  type="radio" 
                  name={`status-${student.studentId}`}
                  checked={student.isPresent === false}
                  onChange={() => handleStatusChange(student.studentId, false)}
                />
              </td>
              <td className="text-center">
                <input 
                  type="radio" 
                  name={`status-${student.studentId}`}
                  checked={student.isPresent === null}
                  onChange={() => handleStatusChange(student.studentId, null)}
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
  );
};

export default AttendanceEditor;
