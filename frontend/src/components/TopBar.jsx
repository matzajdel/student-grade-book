import React from 'react';
import './css/TopBar.css';

const TopBar = ({ userName, userType }) => {
  return (
    <div className="topbar">
      <div className="app-name">Dziennik Studencki</div>
      <div className="user-info">
        <span className="user-name">{userName}</span>
        <span className="user-type">({userType === 'Lecturer' ? 'Prowadzący' : userType})</span>
      </div>
    </div>
  );
};

export default TopBar;
