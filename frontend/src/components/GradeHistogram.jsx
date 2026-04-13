import React from 'react';
import { useState, useEffect } from 'react';
import axios from 'axios';
import './css/GradeHistogram.css';

const GradeHistogram = ({ exam, onClose }) => {
  // Mock data based on provided JSON structure
  // const histogramData = [
  //   { grade: 2.0, studentCount: 5, percentage: 10 },
  //   { grade: 3.0, studentCount: 15, percentage: 30 },
  //   { grade: 3.5, studentCount: 10, percentage: 20 },
  //   { grade: 4.0, studentCount: 12, percentage: 24 },
  //   { grade: 4.5, studentCount: 5, percentage: 10 },
  //   { grade: 5.0, studentCount: 3, percentage: 6 },
  // ];

  const [histogramData, setHistogramData] = useState([]);

  useEffect(() => {
    const fetchHistogramData = async () => {
      try {
        const url = `https://localhost:7023/api/exams/${exam.examId}/histogram`;

        const response = await axios.get(url);
        console.log(response);
        setHistogramData(response.data);
      } catch (error) {
        console.error('Error fetching histogram data:', error);
      }
    }

    fetchHistogramData();
  }, []);

  return (
    <div className="histogram-section">
      <div className="histogram-container">
        <div className="histogram-header">
          <h3>Rozkład ocen</h3>
          <p>{exam.description}</p>
        </div>
        
        <div className="chart-container">
          {histogramData.map((item) => (
            <div key={item.grade} className="bar-group">
              <div className="bar-container">
                <div 
                  className="bar" 
                  style={{ height: `${item.percentage}%` }}
                >
                  <span className="bar-tooltip">
                    {item.studentCount} stud. ({item.percentage}%)
                  </span>
                </div>
              </div>
              <div className="bar-label">{item.grade.toFixed(1)}</div>
            </div>
          ))}
        </div>

        <div className="histogram-legend">
          <p>Liczba studentów vs Ocena</p>
        </div>

        <div className="histogram-actions">
          <button className="btn-close" onClick={onClose}>Zamknij</button>
        </div>
      </div>
    </div>
  );
};

export default GradeHistogram;
