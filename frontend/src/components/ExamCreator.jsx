import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './css/ExamCreator.css';

const ExamCreator = ({ subjectId, onClose, onExamCreated, userId }) => {
  const [formData, setFormData] = useState({
    examDate: '',
    description: '',
    weight: 0,
    prerequisites: []
  });
  const [availableSubjects, setAvailableSubjects] = useState([]);

  useEffect(() => {
    const fetchSubjects = async () => {
      try {
        const url = `https://localhost:7023/api/subjects`;

        const response = await axios.get(url); 
        setAvailableSubjects(response.data);
      } catch (error) {
        console.error('Error fetching subjects:', error);
        // Fallback mock data if endpoint fails or doesn't exist
        // setAvailableSubjects([
        //     { subjectId: 10, subjectName: "Wstęp do matematyki" },
        //     { subjectId: 11, subjectName: "Logika dla informatyków" }
        // ]);
      }
    };
    fetchSubjects();
  }, []);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handlePrerequisiteChange = (index, field, value) => {
    const newPrerequisites = [...formData.prerequisites];
    newPrerequisites[index] = {
      ...newPrerequisites[index],
      [field]: Number(value)
    };
    setFormData(prev => ({ ...prev, prerequisites: newPrerequisites }));
  };

  const addPrerequisite = () => {
    setFormData(prev => ({
      ...prev,
      prerequisites: [...prev.prerequisites, { requiredLevel: 1, prerequisiteSubjectId: 0 }]
    }));
  };

  const removePrerequisite = (index) => {
    setFormData(prev => ({
      ...prev,
      prerequisites: prev.prerequisites.filter((_, i) => i !== index)
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const url = `https://localhost:7023/api/exams`;
      
      const payload = {
        examDate: new Date(formData.examDate).toISOString(),
        description: formData.description,
        weight: Number(formData.weight),
        subjectId: Number(subjectId),
        prerequisites: formData.prerequisites.map(p => ({
            requiredLevel: Number(p.requiredLevel),
            prerequisiteSubjectId: Number(p.prerequisiteSubjectId)
        }))
      };

      await axios.post(url, payload);
      if (onExamCreated) onExamCreated();
      alert('Exam created successfully');
      onClose();
    } catch (error) {
      console.error('Error creating exam:', error);
      alert('Failed to create exam');
    }
  };

  return (
    <div className="modal-overlay">
      <div className="modal-content exam-creator-modal">
        <h2>Dodaj nowy egzamin</h2>
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Data egzaminu:</label>
            <input
              type="datetime-local"
              name="examDate"
              value={formData.examDate}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>Opis:</label>
            <input
              type="text"
              name="description"
              value={formData.description}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>Waga:</label>
            <input
              type="number"
              name="weight"
              value={formData.weight}
              onChange={handleChange}
              min="0"
              required
            />
          </div>

          <div className="prerequisites-section">
            <h3>Wymagania wstępne</h3>
            {formData.prerequisites.map((prereq, index) => (
              <div key={index} className="prerequisite-row">
                <select
                  value={prereq.prerequisiteSubjectId}
                  onChange={(e) => handlePrerequisiteChange(index, 'prerequisiteSubjectId', e.target.value)}
                  required
                >
                  <option value={0}>Wybierz przedmiot</option>
                  {availableSubjects.map(sub => (
                    <option key={sub.subjectId} value={sub.subjectId}>
                      {sub.subjectName}
                    </option>
                  ))}
                </select>
                <input
                  type="number"
                  placeholder="Poziom (1-10)"
                  value={prereq.requiredLevel}
                  onChange={(e) => handlePrerequisiteChange(index, 'requiredLevel', e.target.value)}
                  min="1"
                  max="10"
                  required
                />
                <button type="button" className="remove-btn" onClick={() => removePrerequisite(index)}>Usuń</button>
              </div>
            ))}
            <button type="button" className="add-btn" onClick={addPrerequisite}>+ Dodaj wymaganie</button>
          </div>

          <div className="form-actions">
            <button type="button" className="cancel-btn" onClick={onClose}>Anuluj</button>
            <button type="submit" className="submit-btn">Zapisz</button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default ExamCreator;
