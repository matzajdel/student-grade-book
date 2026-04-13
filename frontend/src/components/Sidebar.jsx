import React from 'react';
import './css/Sidebar.css';

const Sidebar = ({ onSelect }) => {
  return (
    <div className="sidebar">
      <ul>
        <li onClick={() => onSelect('calendar')}>Kalendarz</li>
        <li onClick={() => onSelect('subjects')}>Przedmioty</li>
        <li onClick={() => onSelect('stats')}>Statystyki</li>
      </ul>
    </div>
  );
};

export default Sidebar;
