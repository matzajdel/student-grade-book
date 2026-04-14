# Student Gradebook

A complete academic gradebook system with two roles: Student and Lecturer.
The project combines a React frontend, an ASP.NET Core Web API backend, and PostgreSQL with PL/pgSQL functions for reporting and grade prediction.

## What the Application Does

The system supports the day-to-day academic workflow:

- user login as Student or Lecturer,
- browsing the list of subjects assigned to the logged-in user,
- working with the class calendar and attendance tracking,
- creating exams and managing prerequisites,
- entering partial and final grades,
- viewing statistics and reports calculated in the database,
- predicting grades based on history and subject dependencies.

## Table of Contents

1. [Architecture and Modular Design](#architecture-and-modular-design)
2. [Roles and Usage Scenarios](#roles-and-usage-scenarios)
3. [Business Logic for Grades and Attendance](#business-logic-for-grades-and-attendance)
4. [SQL Functions and Reporting](#sql-functions-and-reporting)
5. [API Map](#api-map)
6. [Technology Stack](#technology-stack)


## Architecture and Modular Design

### Frontend (React)

The UI consists of views that correspond to the main navigation including:

- Login - role-based authorization,
- Calendar - class list and attendance,
- Subjects -> SubjectDetails - exams, grades, prerequisites, and histogram,
- Statistics - student or lecturer reports.

The frontend communicates with the backend via Axios and REST endpoints under the /api prefix.

### Backend (ASP.NET Core)

The backend is divided into:

- Controllers - HTTP endpoint exposure,
- Services - domain logic (validation, group/subject context authorization, grade processing),
- Data (EF Core) - entity mapping and PostgreSQL queries,
- Exceptions + HTTP filter - mapping domain errors to API responses,
- Swagger - endpoint documentation and testing.

### Database (PostgreSQL)

The relational model includes, among others: Students, Lecturers, Groups, Terms, Subjects, Classes, Exams, ExamGrades, Attendances, and FinalGrades.
In addition to standard tables, the application uses PL/pgSQL functions for reporting and prediction.

## Roles and Usage Scenarios

### 1) Login

The user selects a role on the login screen:

- Student -> POST /api/login/student
- Lecturer -> POST /api/login/lecturer

After successful login, the frontend stores user data (id, first name, last name, email) and switches views according to the selected role.

### 2) Student - Typical Flow

1. Opens Subjects and fetches current subjects assigned by term/group.
2. In SubjectDetails, sees the exam list with:
   - their own grade (if already entered),
   - predicted exam grade,
   - exam prerequisites.
3. In Calendar, sees class schedule and attendance status for each class.
4. In Statistics, sees a global report: GPA, attendance, number of passed/failed exams, and risk status.
5. In the Final Grade row, receives information on whether the grade is assigned or predicted.

### 3) Lecturer - Typical Flow

1. Opens Calendar and fills attendance for selected classes.
2. In Subjects, selects a subject and goes to SubjectDetails.
3. Can create a new exam (date, description, weight, prerequisites).
4. Enters or updates student exam grades for the selected exam.
5. Can enter final grades for students assigned to the subject.
6. Can preview a grade distribution histogram for each exam.
7. In Statistics, receives a lecturer grading difficulty report against the university average.

## Business Logic for Grades and Attendance

### Exams and Partial Grades

- Exam creation validates weight correctness (backend validates range > 0 and <= 10).
- The exam is assigned to the group associated with the term of the given subject.
- Exam grade updates:
  - update existing entries,
  - create missing ones,
  - block grade entry for students outside the exam group.

### Attendance

- For a given class, the lecturer receives the list of students from the group.
- Attendance saving works as an upsert:
  - updates existing records,
  - adds new ones for students who actually belong to the class group.

### Final Grade

- If the final grade is already assigned, the student gets ASSIGNED status.
- If no final grade is assigned, the backend calculates a predicted value (PREDICTED status) using the CalculateFinalGrade SQL function.
- During manual final grade updates, the backend ensures that the student belongs to groups that take the subject.

## SQL Functions and Reporting

The stored-functions folder contains functions used by the backend.

### CalculateFinalGrade

Calculates the predicted final grade as:

- weighted average of exam grades,
- minus attendance penalty (0.5 for each absence),
- with a lower bound of 2.0.

### PredictExamGrade

Estimates the target exam result based on:

- required subjects (ExamPrerequisites),
- the student's average grades from those subjects,
- RequiredLevel values used as weights.

### GetStudentPerformanceReport

Returns a student report with:

- GlobalGPA,
- attendance percentage,
- number of passed/failed exams,
- status: Excellent / Good / At Risk.

### GetExamGradeHistogram

Builds a 2.0-5.0 grade distribution with counts and percentages for the specified exam.

### EvaluateLecturerDifficulty

Reports the lecturer grading profile:

- lecturer average grade,
- university-wide average grade,
- pass rate,
- difficulty verdict and comparison to university average.

## API Map

Below is the main set of endpoints used by the frontend:

### Login

- POST /api/login/student
- POST /api/login/lecturer

### Subjects

- GET /api/subjects
- GET /api/students/{studentId}/subjects
- GET /api/lecturers/{lecturerId}/subjects

### Classes and Attendance

- GET /api/students/{studentId}/classes
- GET /api/lecturers/{lecturerId}/classes
- GET /api/classes/{classId}/students
- PUT /api/classes/{classId}/attendances

### Exams and Exam Grades

- GET /api/students/{studentId}/subjects/{subjectId}/exams
- GET /api/subjects/{subjectId}/exams
- POST /api/exams
- PUT /api/exams/{examId}
- GET /api/exams/{examId}/students
- GET /api/exams/{examId}/histogram

### Final Grades

- GET /api/students/{studentId}/subjects/{subjectId}/final-grades
- GET /api/subjects/{subjectId}/students
- GET /api/subjects/{subjectId}/final-grades
- PUT /api/subjects/{subjectId}/final-grades

### Reports

- GET /api/students/{studentId}/report
- GET /api/lecturers/{lecturerId}/report

## Technology Stack

### Backend

- .NET 9 (ASP.NET Core Web API)
- Entity Framework Core
- Npgsql (PostgreSQL)
- Swagger (Swashbuckle)

### Frontend

- React 19
- Vite
- Axios
- ESLint
