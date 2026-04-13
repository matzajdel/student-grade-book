import React, { useState, useEffect } from 'react';
import axios from 'axios';
import AttendanceEditor from './AttendanceEditor';
import './css/Calendar.css';

const Calendar = ({ userType, userId }) => {
  const [selectedEvent, setSelectedEvent] = useState(null);
  const [events, setEvents] = useState([]);
  const isStudent = userType === 'Student';

  useEffect(() => {
    if (userId === undefined || userId === null) return;

    const fetchClasses = async () => {
      try {
        console.log('Fetching classes for:', { userType, userId, isStudent });
        const url = isStudent 
          ? `https://localhost:7023/api/students/${userId}/classes`
          : `https://localhost:7023/api/lecturers/${userId}/classes`;

        const response = await axios.get(url);
        setEvents(response.data);
        console.log(response)
      } catch (error) {
        console.error('Error fetching classes:', error);
      }
    };

    fetchClasses();
  }, [userId, userType, isStudent]);

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleString('pl-PL', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  if (selectedEvent) {
    return (
      <AttendanceEditor 
        event={selectedEvent} 
        onClose={() => setSelectedEvent(null)} 
      />
    );
  }

  return (
    <div className="calendar-section">
      <h2>Kalendarz Zajęć</h2>
      <table className="calendar-table">
        <thead>
          <tr>
            <th>Data zajęć</th>
            <th>Nazwa przedmiotu</th>
            <th>{isStudent ? 'Obecność' : 'Akcja'}</th>
          </tr>
        </thead>
        <tbody>
          {events.map((event) => (
            <tr key={event.classId}>
              <td>{formatDate(event.classDate)}</td>
              <td>{event.subject.subjectName}</td>
              <td>
                {isStudent ? (
                  <span className={`presence ${
                    event.isPresent === true ? 'status-obecny' : 
                    event.isPresent === false ? 'status-nieobecny' : ''
                  }`}>
                    {event.isPresent === true ? 'Obecny' : 
                     event.isPresent === false ? 'Nieobecny' : '-'}
                  </span>
                ) : (
                  <button className="action-btn" onClick={() => setSelectedEvent(event)}>
                    Uzupełnij obecność
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default Calendar;
