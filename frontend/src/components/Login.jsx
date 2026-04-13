import React, { useState } from 'react';
import axios from 'axios';
import './css/Login.css';

const Login = ({ onLogin }) => {
  const [role, setRole] = useState('Student');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    
    try {
      const endpoint = role === 'Student' ? 'https://localhost:7023/api/login/student' : 'https://localhost:7023/api/login/lecturer';
      const response = await axios.post(endpoint, {
        email: email,
        password: password
      });
      console.log(response)

      if (!response.data) {
        setError('Logowanie nie powiodło się.');
        return;
      }

      // Przekazujemy rolę i dane użytkownika do komponentu nadrzędnego
      onLogin(role, response.data);
    } catch (err) {
      console.error('Login error:', err);
      setError('Nie udało się zalogować. Sprawdź email i hasło.');
    }
  };

  return (
    <div className="login-container">
      <form className="login-form" onSubmit={handleSubmit}>
        <h2>Logowanie do Dziennika</h2>
        {error && <div className="error-message" style={{color: 'red', textAlign: 'center'}}>{error}</div>}
        <div className="form-group">
          <label>Wybierz rolę:</label>
          <div className="role-selection">
            <label>
              <input
                type="radio"
                value="Student"
                checked={role === 'Student'}
                onChange={(e) => setRole(e.target.value)}
              />
              Student
            </label>
            <label>
              <input
                type="radio"
                value="Lecturer"
                checked={role === 'Lecturer'}
                onChange={(e) => setRole(e.target.value)}
              />
              Prowadzący
            </label>
          </div>
        </div>
        <div className="form-group">
          <label htmlFor="email">Email:</label>
          <input
            type="email"
            id="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            placeholder="Wpisz email"
          />
        </div>
        <div className="form-group">
          <label htmlFor="password">Hasło:</label>
          <input
            type="password"
            id="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            placeholder="Wpisz hasło"
          />
        </div>
        <button type="submit" className="login-button">Zaloguj się</button>
      </form>
    </div>
  );
};

export default Login;
