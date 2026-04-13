import React, { useState } from 'react';
import Sidebar from './components/Sidebar';
import TopBar from './components/TopBar';
import Calendar from './components/Calendar';
import Subjects from './components/Subjects';
import Statistics from './components/Statistics';
import Login from './components/Login';
import './App.css';

function App() {
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [userType, setUserType] = useState('Student');
  const [userData, setUserData] = useState(null);
  const [currentView, setCurrentView] = useState('home');
  
  const userId = userData?.userId;
  const userName = userData ? `${userData.firstName} ${userData.lastName}` : '';

  const handleLogin = (role, data) => {
    console.log('Login data received:', data);
    setUserType(role);
    setUserData(data);
    setIsLoggedIn(true);
  };

  const renderContent = () => {
    switch (currentView) {
      case 'calendar':
        return <Calendar userType={userType} userId={userId} />;
      case 'subjects':
        return <Subjects userType={userType} userId={userId} />;
      case 'stats':
        return <Statistics userType={userType} userId={userId} />;
      default:
        return (
          <div>
            <h1>Witamy w Dzienniku</h1>
            <p>Wybierz opcję z menu po lewej stronie.</p>
          </div>
        );
    }
  };

  if (!isLoggedIn) {
    return <Login onLogin={handleLogin} />;
  }

  return (
    <div className="app">
      <TopBar userName={userName} userType={userType} />
      <div className="main-container">
        <Sidebar onSelect={setCurrentView} />
        <div className="content">
          {renderContent()}
        </div>
      </div>
    </div>
  );
}

export default App;
