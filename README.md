# Dziennik Studencki

Kompletny system dziennika akademickiego z podzialem na role Student i Prowadzacy.
Projekt laczy frontend React, backend ASP.NET Core Web API oraz PostgreSQL z funkcjami PL/pgSQL do raportowania i predykcji ocen.

## Co robi aplikacja

System obsluguje codzienny obieg informacji w dzienniku:

- logowanie uzytkownika jako Student lub Prowadzacy,
- przeglad listy przedmiotow przypisanych do zalogowanej osoby,
- praca na kalendarzu zajec i ewidencja obecnosci,
- tworzenie egzaminow i zarzadzanie wymaganiami wstepnymi,
- wpisywanie ocen czastkowych i koncowych,
- podglad statystyk i raportow liczonych w bazie danych,
- predykcja ocen na podstawie historii i zaleznosci miedzy przedmiotami.

## Spis tresci

1. [Architektura i modulowe dzialanie](#architektura-i-modulowe-dzialanie)
2. [Role i scenariusze uzycia](#role-i-scenariusze-uzycia)
3. [Logika biznesowa ocen i frekwencji](#logika-biznesowa-ocen-i-frekwencji)
4. [Funkcje SQL i raportowanie](#funkcje-sql-i-raportowanie)
5. [Mapa API](#mapa-api)
6. [Stack technologiczny](#stack-technologiczny)
7. [Struktura repozytorium](#struktura-repozytorium)
8. [Uruchomienie lokalne](#uruchomienie-lokalne)
9. [Konfiguracja bazy danych](#konfiguracja-bazy-danych)
10. [Przydatne komendy](#przydatne-komendy)

## Architektura i modulowe dzialanie

### Frontend (React)

Interfejs sklada sie z widokow, ktore odpowiadaja glownej nawigacji:

- Login - autoryzacja na podstawie roli,
- Calendar - lista zajec i obecnosc,
- Subjects -> SubjectDetails - egzaminy, oceny, wymagania i histogram,
- Statistics - raporty studenta lub prowadzacego.

Frontend komunikuje sie z backendem przez Axios i endpointy REST pod prefiksem /api.

### Backend (ASP.NET Core)

Backend jest podzielony na:

- Controllers - wystawienie endpointow HTTP,
- Services - logika domenowa (walidacje, autoryzacja kontekstu grupy/przedmiotu, przetwarzanie ocen),
- Data (EF Core) - mapowanie encji i zapytania do PostgreSQL,
- Exceptions + filtr HTTP - mapowanie bledow domenowych na odpowiedzi API,
- Swagger - dokumentacja i testowanie endpointow.

### Baza danych (PostgreSQL)

Relacyjny model obejmuje m.in. Students, Lecturers, Groups, Terms, Subjects, Classes, Exams, ExamGrades, Attendances, FinalGrades.
Obok standardowych tabel aplikacja korzysta z funkcji PL/pgSQL do raportow i predykcji.

## Role i scenariusze uzycia

### 1) Logowanie

Uzytkownik wybiera role na ekranie logowania:

- Student -> POST /api/login/student
- Prowadzacy -> POST /api/login/lecturer

Po poprawnym logowaniu frontend trzyma dane uzytkownika (id, imie, nazwisko, email) i przelacza widoki zgodnie z rola.

### 2) Student - typowy przeplyw

1. Otwiera Subjects i pobiera aktualne przedmioty przypisane przez termin/grupe.
2. W SubjectDetails widzi liste egzaminow z:
   - swoja ocena (jezeli juz wpisana),
   - przewidywana ocena egzaminu,
   - wymaganiami wstepnymi egzaminu.
3. W Calendar widzi harmonogram zajec i status obecnosci dla kazdych zajec.
4. W Statistics widzi raport globalny: GPA, frekwencja, liczba zaliczonych/niezaliczonych egzaminow i status ryzyka.
5. W wierszu Ocena koncowa dostaje informacje, czy ocena jest wystawiona czy przewidywana.

### 3) Prowadzacy - typowy przeplyw

1. Otwiera Calendar i dla wybranych zajec uzupelnia obecnosci studentow.
2. W Subjects wybiera przedmiot i przechodzi do SubjectDetails.
3. Moze utworzyc nowy egzamin (data, opis, waga, wymagania wstepne).
4. Dla egzaminu wpisuje lub aktualizuje oceny studentow.
5. Moze wpisywac oceny koncowe dla studentow przypisanych do przedmiotu.
6. Dla kazdego egzaminu moze podejrzec histogram rozkladu ocen.
7. W Statistics otrzymuje raport trudnosci oceniania wzgledem sredniej uczelni.

## Logika biznesowa ocen i frekwencji

### Egzaminy i oceny czastkowe

- Tworzenie egzaminu sprawdza poprawna wage (backend waliduje zakres > 0 i <= 10).
- Egzamin jest przypisywany do grupy powiazanej z terminem danego przedmiotu.
- Aktualizacja ocen egzaminu:
  - aktualizuje istniejace wpisy,
  - tworzy brakujace,
  - blokuje wpisywanie ocen studentom spoza grupy egzaminu.

### Frekwencja

- Prowadzacy dla danych zajec dostaje liste studentow z grupy.
- Zapis obecnosci dziala jako upsert:
  - aktualizuje istniejace rekordy,
  - dodaje nowe dla studentow faktycznie nalezacych do danej grupy zajeciowej.

### Ocena koncowa

- Jezeli ocena koncowa jest juz wystawiona, student dostaje status ASSIGNED.
- Jezeli nie ma oceny wystawionej, backend liczy wartosc przewidywana (status PREDICTED) z funkcji SQL CalculateFinalGrade.
- Przy recznej aktualizacji ocen koncowych backend pilnuje, aby student nalezal do grup realizujacych ten przedmiot.

## Funkcje SQL i raportowanie

W folderze stored-functions znajduja sie funkcje obslugiwane przez backend.

### CalculateFinalGrade

Liczy przewidywana ocene koncowa jako:

- srednia wazona ocen egzaminacyjnych,
- minus kara za nieobecnosci (0.5 za kazda nieobecnosc),
- z dolnym progiem 2.0.

### PredictExamGrade

Szacuje wynik egzaminu docelowego na podstawie:

- przedmiotow wymaganych (ExamPrerequisites),
- srednich ocen studenta z tych przedmiotow,
- poziomow RequiredLevel jako wag.

### GetStudentPerformanceReport

Zwraca raport studenta:

- GlobalGPA,
- procent frekwencji,
- liczbe egzaminow zdanych/niezdanych,
- status: Excellent / Good / At Risk.

### GetExamGradeHistogram

Buduje rozklad ocen 2.0-5.0 z liczebnoscia i procentem dla wskazanego egzaminu.

### EvaluateLecturerDifficulty

Raportuje profil oceniania prowadzacego:

- srednia ocen prowadzacego,
- srednia globalna uczelni,
- pass rate,
- werdykt trudnosci i porownanie do sredniej uczelni.

## Mapa API

Ponizej glowny zakres endpointow wykorzystywanych przez frontend:

### Logowanie

- POST /api/login/student
- POST /api/login/lecturer

### Przedmioty

- GET /api/subjects
- GET /api/students/{studentId}/subjects
- GET /api/lecturers/{lecturerId}/subjects

### Zajecia i frekwencja

- GET /api/students/{studentId}/classes
- GET /api/lecturers/{lecturerId}/classes
- GET /api/classes/{classId}/students
- PUT /api/classes/{classId}/attendances

### Egzaminy i oceny egzaminacyjne

- GET /api/students/{studentId}/subjects/{subjectId}/exams
- GET /api/subjects/{subjectId}/exams
- POST /api/exams
- PUT /api/exams/{examId}
- GET /api/exams/{examId}/students
- GET /api/exams/{examId}/histogram

### Oceny koncowe

- GET /api/students/{studentId}/subjects/{subjectId}/final-grades
- GET /api/subjects/{subjectId}/students
- GET /api/subjects/{subjectId}/final-grades
- PUT /api/subjects/{subjectId}/final-grades

### Raporty

- GET /api/students/{studentId}/report
- GET /api/lecturers/{lecturerId}/report

## Stack technologiczny

### Backend

- .NET 9 (ASP.NET Core Web API)
- Entity Framework Core 9
- Npgsql (PostgreSQL)
- AutoMapper
- Swagger (Swashbuckle)

### Frontend

- React 19
- Vite
- Axios
- ESLint

### Baza i narzedzia

- PostgreSQL 14
- Docker Compose
- pgAdmin 4
