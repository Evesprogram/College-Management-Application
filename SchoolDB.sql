USE SchoolDB;
ALTER TABLE Student
ADD CourseID INT;

UPDATE s
SET s.CourseID = c.CourseID
FROM Student s
INNER JOIN Course c ON s.CourseName = c.CourseName;

SELECT * FROM Student;
SELECT * FROM Course;
SELECT * FROM Module;
SELECT * FROM Department;
SELECT * FROM Lecturer;

UPDATE Student
SET CourseID = 1
WHERE FirstName = 'Lisa';

UPDATE Student
SET CourseID = 4
WHERE FirstName = 'Sebastian';

SELECT StudentID, FirstName FROM Student;
UPDATE Student
SET CourseID = 2
WHERE StudentID = 4;

INSERT INTO Student (StudentID, FirstName, LastName, Age, CourseName)
VALUES (5, 'Lisa', 'Smith', 20, 'Information Technology'),
       (6, 'Sebastian', 'Meyer', 22, 'Business Management');
-- Create new table correctly
CREATE TABLE Student_New
(
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    Age INT,
    CourseName VARCHAR(50),
    CourseID INT
);
SET IDENTITY_INSERT Student_New ON;

INSERT INTO Student_New (StudentID, FirstName, LastName, Age, CourseName, CourseID)
SELECT StudentID, FirstName, LastName, Age, CourseName, CourseID
FROM Student;

SET IDENTITY_INSERT Student_New OFF;

DROP TABLE Student;
EXEC sp_rename 'Student_New', 'Student';

INSERT INTO Department (DepartmentID,DepartmentName, Building)
VALUES 
(4,'Information Technology', 'Block A'),
(5,'Business Management', 'Block B'),
(6,'Engineering', 'Block C');

INSERT INTO Course (CourseName, DepartmentID)
VALUES 
('Software Development', 1),
('Networking', 1),
('Marketing', 2),
('Human Resources', 2),
('Mechanical Engineering', 3),
('Electrical Engineering', 3);

INSERT INTO Module (ModuleName)
VALUES 
('Programming 1'),
('Programming 2'),
('Database Systems'),
('Networking Fundamentals'),
('Digital Marketing'),
('HR Management'),
('Thermodynamics');

SELECT * FROM Department

USE SchoolDB;

-- 1) Show all lecturers with joined department name (NULL => no match)
SELECT l.LecturerID, l.FirstName, l.LastName, l.DepartmentID, d.DepartmentName
FROM Lecturer l
LEFT JOIN Department d ON l.DepartmentID = d.DepartmentID
ORDER BY l.FirstName;

-- 2) Lecturers with NULL DepartmentID
SELECT LecturerID, FirstName, LastName
FROM Lecturer
WHERE DepartmentID IS NULL;

-- 3) Lecturers with DepartmentID that has no matching Department row
SELECT l.LecturerID, l.FirstName, l.LastName, l.DepartmentID
FROM Lecturer l
LEFT JOIN Department d ON l.DepartmentID = d.DepartmentID
WHERE l.DepartmentID IS NOT NULL AND d.DepartmentID IS NULL;

SELECT * FROM Lecturer;

USE SchoolDB;

-- Preview rows to be updated
SELECT LecturerID, FirstName, LastName, DepartmentID
FROM Lecturer
WHERE DepartmentID IS NULL;

-- If preview is correct, run the update inside a transaction
BEGIN TRAN;
UPDATE Lecturer
SET DepartmentID = 4
WHERE DepartmentID IS NULL;

-- Verify changes (preview)
SELECT l.LecturerID, l.FirstName, l.LastName, l.DepartmentID, d.DepartmentName
FROM Lecturer l
LEFT JOIN Department d ON l.DepartmentID = d.DepartmentID
WHERE l.DepartmentID = 4;
-- COMMIT if OK:
COMMIT TRAN;
-- or ROLLBACK TRAN; if not OK

USE SchoolDB;
SET NOCOUNT ON;

-- row counts
SELECT 'Department' AS [Table], COUNT(*) AS Total FROM Department;
SELECT 'Course' AS [Table], COUNT(*) AS Total FROM Course;
SELECT 'Module' AS [Table], COUNT(*) AS Total FROM Module;
SELECT 'Lecturer' AS [Table], COUNT(*) AS Total FROM Lecturer;
SELECT 'Student' AS [Table], COUNT(*) AS Total FROM Student;

-- departments table
SELECT DepartmentID, DepartmentName, Building FROM Department ORDER BY DepartmentID;

-- courses with department names and distribution
SELECT c.CourseID, c.CourseName, c.DepartmentID, d.DepartmentName
FROM Course c
LEFT JOIN Department d ON c.DepartmentID = d.DepartmentID
ORDER BY c.CourseID;

-- count grouping by DepartmentID to see if many map to a single ID
SELECT c.DepartmentID, ISNULL(d.DepartmentName,'<no match>') AS DepartmentName, COUNT(*) AS CountCourses
FROM Course c
LEFT JOIN Department d ON c.DepartmentID = d.DepartmentID
GROUP BY c.DepartmentID, d.DepartmentName
ORDER BY COUNT(*) DESC;

-- modules with course info
SELECT m.ModuleID, m.ModuleName, m.CourseID, c.CourseName
FROM Module m
LEFT JOIN Course c ON m.CourseID = c.CourseID
ORDER BY m.ModuleID;

-- lecturers with department info
SELECT l.LecturerID, l.FirstName, l.LastName, l.DepartmentID, d.DepartmentName
FROM Lecturer l
LEFT JOIN Department d ON l.DepartmentID = d.DepartmentID
ORDER BY l.LecturerID;

-- show rows that have NULL foreign keys
SELECT 'Courses w/ NULL Dept' AS Issue, CourseID, CourseName FROM Course WHERE DepartmentID IS NULL;
SELECT 'Modules w/ NULL Course' AS Issue, ModuleID, ModuleName FROM Module WHERE CourseID IS NULL;
SELECT 'Lecturers w/ NULL Dept' AS Issue, LecturerID, FirstName, LastName FROM Lecturer WHERE DepartmentID IS NULL;

-- existing FK constraints (if any)
SELECT fk.name AS FKName, OBJECT_NAME(fk.parent_object_id) AS TableName,
       COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
       OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fc ON fk.object_id = fc.constraint_object_id;

USE SchoolDB;
GO

-- ============================================================================
-- New schema for additional modules: Admissions, Enrollment, Grades, Timetable,
-- Library (Books + Loans), Finance, Attendance, Users, ReportLog
-- Idempotent creates so script can be re-run safely.
-- ============================================================================
SET NOCOUNT ON;
GO

-- Admissions
IF OBJECT_ID('dbo.Admissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admissions
    (
        AdmissionID    INT IDENTITY(1,1) PRIMARY KEY,
        ApplicantName  NVARCHAR(200) NOT NULL,
        CourseID       INT NULL,
        DateApplied    DATE NOT NULL DEFAULT(GETDATE()),
        Status         NVARCHAR(50) NOT NULL DEFAULT('Pending'),
        Notes          NVARCHAR(MAX) NULL,
        CreatedAt      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    

    ALTER TABLE dbo.Admissions
    ADD CONSTRAINT FK_Admissions_Course FOREIGN KEY (CourseID) REFERENCES dbo.Course(CourseID);
    CREATE INDEX IX_Admissions_CourseID ON dbo.Admissions(CourseID);

-- Enrollment
IF OBJECT_ID('dbo.Enrollment', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Enrollment
    (
        EnrollmentID   INT IDENTITY(1,1) PRIMARY KEY,
        StudentID      INT NOT NULL,
        CourseID       INT NOT NULL,
        EnrollmentDate DATE NOT NULL DEFAULT(GETDATE()),
        Status         NVARCHAR(50) NOT NULL DEFAULT('Enrolled'),
        Semester       NVARCHAR(50) NULL,
        CreatedAt      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.Enrollment
    ADD CONSTRAINT FK_Enrollment_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student(StudentID);

    ALTER TABLE dbo.Enrollment
    ADD CONSTRAINT FK_Enrollment_Course FOREIGN KEY (CourseID) REFERENCES dbo.Course(CourseID);

    CREATE UNIQUE INDEX UX_Enrollment_Student_Course ON dbo.Enrollment(StudentID, CourseID);
    CREATE INDEX IX_Enrollment_CourseID ON dbo.Enrollment(CourseID);

-- Grades / Assessments
IF OBJECT_ID('dbo.Grades', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Grades
    (
        GradeID     INT IDENTITY(1,1) PRIMARY KEY,
        StudentID   INT NOT NULL,
        ModuleID    INT NOT NULL,
        LecturerID  INT NULL,
        GradeValue  NVARCHAR(20) NULL,      -- e.g. A, 75, Pass
        NumericMark DECIMAL(5,2) NULL,      -- optional numeric mark
        DateAwarded DATE NULL,
        Comments    NVARCHAR(MAX) NULL,
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.Grades ADD CONSTRAINT FK_Grades_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student(StudentID);
    ALTER TABLE dbo.Grades ADD CONSTRAINT FK_Grades_Module  FOREIGN KEY (ModuleID)  REFERENCES dbo.Module(ModuleID);
    ALTER TABLE dbo.Grades ADD CONSTRAINT FK_Grades_Lecturer FOREIGN KEY (LecturerID) REFERENCES dbo.Lecturer(LecturerID);

    CREATE INDEX IX_Grades_Student ON dbo.Grades(StudentID);
    CREATE INDEX IX_Grades_Module  ON dbo.Grades(ModuleID);


-- Timetable
IF OBJECT_ID('dbo.Timetable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Timetable
    (
        TimetableID INT IDENTITY(1,1) PRIMARY KEY,
        ModuleID    INT NOT NULL,
        CourseID    INT NULL,
        LecturerID  INT NULL,
        Room        NVARCHAR(100) NULL,
        StartTime   DATETIME2 NOT NULL,
        EndTime     DATETIME2 NOT NULL,
        DayOfWeek   TINYINT NOT NULL, -- 1=Monday .. 7=Sunday
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.Timetable ADD CONSTRAINT FK_Timetable_Module FOREIGN KEY (ModuleID) REFERENCES dbo.Module(ModuleID);
    ALTER TABLE dbo.Timetable ADD CONSTRAINT FK_Timetable_Course  FOREIGN KEY (CourseID)  REFERENCES dbo.Course(CourseID);
    ALTER TABLE dbo.Timetable ADD CONSTRAINT FK_Timetable_Lecturer FOREIGN KEY (LecturerID) REFERENCES dbo.Lecturer(LecturerID);

    CREATE INDEX IX_Timetable_Module ON dbo.Timetable(ModuleID);
    CREATE INDEX IX_Timetable_Lecturer ON dbo.Timetable(LecturerID);

-- Library: Books and Loans
IF OBJECT_ID('dbo.Book', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Book
    (
        BookID         INT IDENTITY(1,1) PRIMARY KEY,
        Title          NVARCHAR(300) NOT NULL,
        Author         NVARCHAR(200) NULL,
        ISBN           NVARCHAR(50) NULL,
        CopiesTotal    INT NOT NULL DEFAULT(1),
        CopiesAvailable INT NOT NULL DEFAULT(1),
        CreatedAt      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    CREATE INDEX IX_Book_ISBN ON dbo.Book(ISBN);

IF OBJECT_ID('dbo.BookLoan', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BookLoan
    (
        LoanID      INT IDENTITY(1,1) PRIMARY KEY,
        BookID      INT NOT NULL,
        StudentID   INT NOT NULL,
        LoanDate    DATE NOT NULL DEFAULT(GETDATE()),
        DueDate     DATE NOT NULL,
        ReturnedDate DATE NULL,
        Status      NVARCHAR(50) NOT NULL DEFAULT('On Loan'), -- On Loan, Returned, Overdue
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.BookLoan ADD CONSTRAINT FK_BookLoan_Book    FOREIGN KEY (BookID)    REFERENCES dbo.Book(BookID);
    ALTER TABLE dbo.BookLoan ADD CONSTRAINT FK_BookLoan_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student(StudentID);

    CREATE INDEX IX_BookLoan_Student ON dbo.BookLoan(StudentID);
    CREATE INDEX IX_BookLoan_Book ON dbo.BookLoan(BookID);

-- Finance (tuition invoices/payments)
IF OBJECT_ID('dbo.Finance', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Finance
    (
        InvoiceID   INT IDENTITY(1,1) PRIMARY KEY,
        StudentID   INT NULL,
        Amount      DECIMAL(18,2) NOT NULL,
        DueDate     DATE NULL,
        PaidDate    DATE NULL,
        Status      NVARCHAR(50) NOT NULL DEFAULT('Unpaid'), -- Unpaid, Paid, PartiallyPaid
        Description NVARCHAR(500) NULL,
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.Finance ADD CONSTRAINT FK_Finance_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student(StudentID);
    CREATE INDEX IX_Finance_Student ON dbo.Finance(StudentID);

-- Attendance
IF OBJECT_ID('dbo.Attendance', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Attendance
    (
        AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
        StudentID    INT NOT NULL,
        ModuleID     INT NOT NULL,
        DateTaken    DATE NOT NULL,
        Present      BIT NOT NULL DEFAULT(0),
        Remarks      NVARCHAR(500) NULL,
        CreatedAt    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.Attendance ADD CONSTRAINT FK_Attendance_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student(StudentID);
    ALTER TABLE dbo.Attendance ADD CONSTRAINT FK_Attendance_Module  FOREIGN KEY (ModuleID)  REFERENCES dbo.Module(ModuleID);

    CREATE INDEX IX_Attendance_Student ON dbo.Attendance(StudentID);
    CREATE INDEX IX_Attendance_Module  ON dbo.Attendance(ModuleID);

-- Users / Accounts and Roles
IF OBJECT_ID('dbo.Role', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Role
    (
        RoleID   INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(100) NOT NULL UNIQUE
    );

    INSERT INTO dbo.Role (RoleName) SELECT 'Admin' WHERE NOT EXISTS (SELECT 1 FROM dbo.Role WHERE RoleName='Admin');
    INSERT INTO dbo.Role (RoleName) SELECT 'Lecturer' WHERE NOT EXISTS (SELECT 1 FROM dbo.Role WHERE RoleName='Lecturer');
    INSERT INTO dbo.Role (RoleName) SELECT 'Staff' WHERE NOT EXISTS (SELECT 1 FROM dbo.Role WHERE RoleName='Staff');

IF OBJECT_ID('dbo.[User]', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.[User]
    (
        UserID      INT IDENTITY(1,1) PRIMARY KEY,
        Username    NVARCHAR(150) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL, -- store hashed password
        FullName    NVARCHAR(200) NULL,
        RoleID      INT NOT NULL,
        IsActive    BIT NOT NULL DEFAULT(1),
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    ALTER TABLE dbo.[User] ADD CONSTRAINT FK_User_Role FOREIGN KEY (RoleID) REFERENCES dbo.Role(RoleID);
    CREATE INDEX IX_User_Role ON dbo.[User](RoleID);


-- Report Log (tracks generated reports)
IF OBJECT_ID('dbo.ReportLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportLog
    (
        ReportID    INT IDENTITY(1,1) PRIMARY KEY,
        ReportName  NVARCHAR(200) NOT NULL,
        GeneratedBy INT NULL, -- UserID
        GeneratedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        Parameters  NVARCHAR(MAX) NULL,
        FilePath    NVARCHAR(1000) NULL
    );

    ALTER TABLE dbo.ReportLog ADD CONSTRAINT FK_ReportLog_User FOREIGN KEY (GeneratedBy) REFERENCES dbo.[User](UserID);
    CREATE INDEX IX_ReportLog_GeneratedBy ON dbo.ReportLog(GeneratedBy);


-- ====================================================================
-- Basic data consistency checks / small helpful defaults
-- ====================================================================
-- Ensure at least one Admin user exists (password placeholder; replace after creation)
IF NOT EXISTS(SELECT 1 FROM dbo.[User] WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.[User] (Username, PasswordHash, FullName, RoleID)
    SELECT 'admin', 'CHANGE_ME', 'System Administrator', r.RoleID
    FROM dbo.Role r WHERE r.RoleName = 'Admin';

-- Quick confirm counts for new tables (friendly output)
SELECT 'Admissions' AS [Table], COUNT(*) AS Total FROM dbo.Admissions;
SELECT 'Enrollment' AS [Table], COUNT(*) AS Total FROM dbo.Enrollment;
SELECT 'Grades' AS [Table], COUNT(*) AS Total FROM dbo.Grades;
SELECT 'Timetable' AS [Table], COUNT(*) AS Total FROM dbo.Timetable;
SELECT 'Book' AS [Table], COUNT(*) AS Total FROM dbo.Book;
SELECT 'BookLoan' AS [Table], COUNT(*) AS Total FROM dbo.BookLoan;
SELECT 'Finance' AS [Table], COUNT(*) AS Total FROM dbo.Finance;
SELECT 'Attendance' AS [Table], COUNT(*) AS Total FROM dbo.Attendance;
SELECT 'User' AS [Table], COUNT(*) AS Total FROM dbo.[User];
SELECT 'ReportLog' AS [Table], COUNT(*) AS Total FROM dbo.ReportLog;

---
ALTER TABLE Student
DROP COLUMN CourseName;

ALTER TABLE Student
ADD
    StudentNumber VARCHAR(20),
    Email NVARCHAR(150),
    Phone VARCHAR(20),
    Gender VARCHAR(10),
    DateRegistered DATE DEFAULT GETDATE();

    UPDATE Student
SET StudentNumber =
    'ST2026' + RIGHT('000' + CAST(StudentID AS VARCHAR(3)), 3);

UPDATE Student
SET CourseID = 2
WHERE FirstName = 'Sabestian';

UPDATE Student
SET CourseID = 8
WHERE FirstName = 'Bob';

UPDATE Student
SET CourseID = 8
WHERE FirstName = 'Arial';


ALTER TABLE Course
ADD CourseCode VARCHAR(20);

UPDATE Course
SET CourseCode = 'CSC101'
WHERE CourseName = 'BSc Computer Science';

UPDATE Course
SET CourseCode = 'MTH101'
WHERE CourseName = 'BSc Mathematics';

UPDATE Course
SET CourseCode = 'PHY101'
WHERE CourseName = 'BSc Physics';


SELECT *
INTO Module_Backup
FROM Module;

DROP TABLE Grades;
DROP TABLE Attendance;
DROP TABLE Timetable;
DROP TABLE Module;

CREATE TABLE Module
(
    ModuleID INT IDENTITY(1,1) PRIMARY KEY,
    ModuleCode VARCHAR(20) UNIQUE NOT NULL,
    ModuleName NVARCHAR(200) NOT NULL,
    Credits INT NOT NULL,
    CourseID INT NOT NULL,

    FOREIGN KEY (CourseID)
    REFERENCES Course(CourseID)
);


ALTER TABLE Lecturer
DROP COLUMN DepartmentName;

ALTER TABLE Lecturer
ADD
    LecturerNumber VARCHAR(20),
    Email NVARCHAR(150),
    Phone VARCHAR(20),
    HireDate DATE DEFAULT GETDATE();

UPDATE Lecturer
SET DepartmentID = 1
WHERE FirstName = 'Dr. John';

UPDATE Lecturer
SET DepartmentID = 2
WHERE FirstName = 'Dr. Jane';

UPDATE Lecturer
SET DepartmentID = 3
WHERE FirstName = 'Dr. Emily';

UPDATE Lecturer
SET DepartmentID = 1
WHERE FirstName = 'Ashely';

CREATE TABLE LecturerModule
(
    LecturerModuleID INT IDENTITY(1,1) PRIMARY KEY,
    LecturerID INT NOT NULL,
    ModuleID INT NOT NULL,

    FOREIGN KEY (LecturerID)
    REFERENCES Lecturer(LecturerID),

    FOREIGN KEY (ModuleID)
    REFERENCES Module(ModuleID)
);

----- Having problems with Department Identity so starting fresh with new table and copying data over
DROP TABLE IF EXISTS LecturerModule;
DROP TABLE IF EXISTS Grades;
DROP TABLE IF EXISTS Attendance;
DROP TABLE IF EXISTS Timetable;
DROP TABLE IF EXISTS Enrollment;
DROP TABLE IF EXISTS Module;
DROP TABLE IF EXISTS Course;

EXEC sp_fkeys @pktable_name = 'Course';

SELECT
    fk.name AS ForeignKey,
    tp.name AS ParentTable,
    tr.name AS ReferencedTable
FROM sys.foreign_keys fk
INNER JOIN sys.tables tp
    ON fk.parent_object_id = tp.object_id
INNER JOIN sys.tables tr
    ON fk.referenced_object_id = tr.object_id
WHERE tr.name = 'Course';

ALTER TABLE Student
DROP CONSTRAINT FK_Student_Course;

SELECT
    fk.name AS FK_Name,
    tp.name AS ParentTable,
    tr.name AS ReferencedTable
FROM sys.foreign_keys fk
INNER JOIN sys.tables tp
    ON fk.parent_object_id = tp.object_id
INNER JOIN sys.tables tr
    ON fk.referenced_object_id = tr.object_id
WHERE tr.name = 'Course';

ALTER TABLE Admissions
DROP CONSTRAINT FK_Admissions_Course;

DROP TABLE Course;

INSERT INTO Department (DepartmentName, Building)
VALUES
('Computer Science', 'Building A'),
('Mathematics', 'Building B'),
('Physics', 'Building C'),
('Business Administration', 'Building D'),
('Cyber Security', 'Building E'),
('Data Science', 'Building F'),
('Information Technology', 'Building G'),
('Engineering', 'Building H');

CREATE TABLE Course
(
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode VARCHAR(20) UNIQUE NOT NULL,
    CourseName NVARCHAR(200) NOT NULL,
    DurationYears INT NOT NULL,
    DepartmentID INT NOT NULL,

    CONSTRAINT FK_Course_Department
    FOREIGN KEY (DepartmentID)
    REFERENCES Department(DepartmentID)
);

INSERT INTO Course
(CourseCode, CourseName, DurationYears, DepartmentID)
VALUES
('CSC101', 'BSc Computer Science', 3, 1),
('SWE201', 'Software Engineering', 4, 1),
('DS501', 'Data Science', 3, 6),

('MTH101', 'BSc Mathematics', 3, 2),

('PHY101', 'BSc Physics', 3, 3),

('BUS101', 'Business Administration', 3, 4),

('CYB401', 'Cyber Security', 3, 5),

('IT301', 'Information Technology', 3, 7),

('ENG101', 'Mechanical Engineering', 4, 8);

CREATE TABLE Module
(
    ModuleID INT IDENTITY(1,1) PRIMARY KEY,
    ModuleCode VARCHAR(20) UNIQUE NOT NULL,
    ModuleName NVARCHAR(200) NOT NULL,
    Credits INT NOT NULL,
    Semester INT NOT NULL,
    CourseID INT NOT NULL,

    CONSTRAINT FK_Module_Course
    FOREIGN KEY (CourseID)
    REFERENCES Course(CourseID)
);

INSERT INTO Module
(ModuleCode, ModuleName, Credits, Semester, CourseID)
VALUES

-- Computer Science
('CSC111', 'Programming Fundamentals', 15, 1, 1),
('CSC112', 'Database Systems', 15, 1, 1),
('CSC113', 'Data Structures', 15, 2, 1),
('CSC114', 'Operating Systems', 15, 2, 1),

-- Software Engineering
('SWE211', 'Software Testing', 15, 1, 2),
('SWE212', 'Web Development', 15, 1, 2),
('SWE213', 'System Analysis', 15, 2, 2),

-- Data Science
('DS511', 'Machine Learning', 20, 1, 3),
('DS512', 'Data Analytics', 20, 2, 3),

-- Mathematics
('MTH111', 'Calculus', 15, 1, 4),
('MTH112', 'Linear Algebra', 15, 2, 4),

-- Physics
('PHY111', 'Quantum Mechanics', 20, 1, 5),
('PHY112', 'Thermodynamics', 20, 2, 5),

-- Business
('BUS111', 'Business Management', 15, 1, 6),
('BUS112', 'Accounting Principles', 15, 2, 6),

-- Cyber Security
('CYB411', 'Ethical Hacking', 20, 1, 7),
('CYB412', 'Digital Forensics', 20, 2, 7),

-- IT
('IT311', 'Networking', 15, 1, 8),
('IT312', 'Cloud Computing', 15, 2, 8),

-- Engineering
('ENG111', 'Engineering Drawing', 20, 1, 9),
('ENG112', 'Fluid Mechanics', 20, 2, 9);

ALTER TABLE Lecturer
ADD
    LecturerNumber VARCHAR(20),
    Email NVARCHAR(150),
    Phone VARCHAR(20),
    HireDate DATE DEFAULT GETDATE();

    UPDATE Lecturer
SET DepartmentID = 1
WHERE LecturerID = 1;

UPDATE Lecturer
SET DepartmentID = 2
WHERE LecturerID = 2;

UPDATE Lecturer
SET DepartmentID = 3
WHERE LecturerID = 3;

UPDATE Lecturer
SET DepartmentID = 1
WHERE LecturerID = 4;

CREATE TABLE LecturerModule
(
    LecturerModuleID INT IDENTITY(1,1) PRIMARY KEY,

    LecturerID INT NOT NULL,
    ModuleID INT NOT NULL,

    CONSTRAINT FK_LecturerModule_Lecturer
    FOREIGN KEY (LecturerID)
    REFERENCES Lecturer(LecturerID),

    CONSTRAINT FK_LecturerModule_Module
    FOREIGN KEY (ModuleID)
    REFERENCES Module(ModuleID)
);

INSERT INTO LecturerModule
(LecturerID, ModuleID)
VALUES
(1,1),
(1,2),
(1,3),
(1,4),

(2,10),
(2,11),

(3,12),
(3,13),

(4,5),
(4,6),
(4,7);

DROP TABLE IF EXISTS LecturerModule;
DROP TABLE IF EXISTS Module;
DROP TABLE IF EXISTS Course;
DROP TABLE IF EXISTS Department;

SELECT
    fk.name AS FK_Name,
    tp.name AS TableName
FROM sys.foreign_keys fk
INNER JOIN sys.tables tp
    ON fk.parent_object_id = tp.object_id
WHERE fk.referenced_object_id = OBJECT_ID('Department');

ALTER TABLE Lecturer
DROP CONSTRAINT FK_Lecturer_Department;

DROP TABLE Department;

CREATE TABLE Department
(
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    Building NVARCHAR(100)
);

INSERT INTO Department (DepartmentName, Building)
VALUES
('Computer Science', 'Building A'),
('Mathematics', 'Building B'),
('Physics', 'Building C'),
('Business Administration', 'Building D'),
('Cyber Security', 'Building E'),
('Data Science', 'Building F'),
('Information Technology', 'Building G');

SELECT * FROM Department;

CREATE TABLE Course
(
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode VARCHAR(20) UNIQUE NOT NULL,
    CourseName NVARCHAR(200) NOT NULL,
    DurationYears INT NOT NULL,
    DepartmentID INT NOT NULL,

    CONSTRAINT FK_Course_Department
    FOREIGN KEY (DepartmentID)
    REFERENCES Department(DepartmentID)
);

INSERT INTO Course (CourseCode, CourseName, DurationYears, DepartmentID)
VALUES
('CSC101', 'Computer Science', 3, 1),
('MTH101', 'Mathematics', 3, 2),
('PHY101', 'Physics', 3, 3),
('BUS101', 'Business Admin', 3, 4),
('CYB101', 'Cyber Security', 3, 5),
('DS101', 'Data Science', 3, 6),
('IT101', 'Information Technology', 3, 7);

CREATE TABLE Module
(
    ModuleID INT IDENTITY(1,1) PRIMARY KEY,
    ModuleCode VARCHAR(20) UNIQUE NOT NULL,
    ModuleName NVARCHAR(200) NOT NULL,
    Credits INT NOT NULL,
    CourseID INT NOT NULL,

    CONSTRAINT FK_Module_Course
    FOREIGN KEY (CourseID)
    REFERENCES Course(CourseID)
);

INSERT INTO Module (ModuleCode, ModuleName, Credits, CourseID)
VALUES
('CSC111', 'Programming Fundamentals', 15, 1),
('CSC112', 'Databases', 15, 1),
('CSC113', 'Data Structures', 15, 1),

('MTH111', 'Calculus', 15, 2),
('MTH112', 'Algebra', 15, 2),

('PHY111', 'Mechanics', 15, 3),

('BUS111', 'Management', 15, 4),

('CYB111', 'Ethical Hacking', 20, 5),

('DS111', 'Machine Learning', 20, 6),

('IT111', 'Networking', 15, 7);

EXEC sp_help Lecturer;

IF COL_LENGTH('Lecturer', 'LecturerNumber') IS NULL
ALTER TABLE Lecturer ADD LecturerNumber VARCHAR(20);

CREATE TABLE LecturerModule
(
    LecturerModuleID INT IDENTITY(1,1) PRIMARY KEY,
    LecturerID INT NOT NULL,
    ModuleID INT NOT NULL,

    CONSTRAINT FK_LecturerModule_Lecturer
    FOREIGN KEY (LecturerID) REFERENCES Lecturer(LecturerID),

    CONSTRAINT FK_LecturerModule_Module
    FOREIGN KEY (ModuleID) REFERENCES Module(ModuleID)
);

INSERT INTO LecturerModule (LecturerID, ModuleID)
VALUES
(1,1),
(1,2),
(2,3),
(2,4),
(3,5);

UPDATE Lecturer
SET Email = CONCAT('lecturer', LecturerID, '@college.edu')
WHERE Email IS NULL;

UPDATE Lecturer
SET Phone = '0000000000'
WHERE Phone IS NULL;

UPDATE Lecturer
SET HireDate = GETDATE()
WHERE HireDate IS NULL;

UPDATE Lecturer
SET LecturerNumber = CONCAT('LEC2026', FORMAT(LecturerID, '000'))
WHERE LecturerNumber IS NULL;

UPDATE Student
SET Email = CONCAT('student', StudentID, '@college.edu')
WHERE Email IS NULL;

UPDATE Student
SET Phone = '0000000000'
WHERE Phone IS NULL;

UPDATE Student
SET Gender = 'Unknown'
WHERE Gender IS NULL;

UPDATE Student
SET DateRegistered = GETDATE()
WHERE DateRegistered IS NULL;

SELECT * FROM Lecturer;
SELECT * FROM Student;

ALTER TABLE Lecturer
ALTER COLUMN Email NVARCHAR(150) NOT NULL;

ALTER TABLE Lecturer
ALTER COLUMN Phone NVARCHAR(20) NOT NULL;

ALTER TABLE Lecturer
ALTER COLUMN HireDate DATE NOT NULL;

ALTER TABLE Lecturer
ALTER COLUMN LecturerNumber NVARCHAR(20) NOT NULL;

ALTER TABLE Student
ALTER COLUMN Email NVARCHAR(150) NOT NULL;

ALTER TABLE Student
ALTER COLUMN Phone NVARCHAR(20) NOT NULL;

ALTER TABLE Student
ALTER COLUMN Gender NVARCHAR(10) NOT NULL;

ALTER TABLE Student
ALTER COLUMN DateRegistered DATE NOT NULL;

CREATE UNIQUE INDEX UX_Student_Email ON Student(Email);
CREATE UNIQUE INDEX UX_Lecturer_Email ON Lecturer(Email);

UPDATE Student
SET Phone = '07' + CAST(10000000 + StudentID AS VARCHAR)
WHERE Phone = '0000000000';

SELECT * FROM Admissions;
SELECT * FROM BOOK;
SELECT * FROM BookLoan;
SELECT * FROM Finance;
SELECT * FROM LecturerModule;
SELECT * FROM ReportLog;
SELECT * FROM ROLE;
SELECT * FROM Users

INSERT INTO Admissions
(ApplicantName, CourseID, DateApplied, Status, Notes)
VALUES
('Michael Brown', 1, '2026-01-10', 'Accepted', 'Excellent academic results'),
('Sarah Johnson', 2, '2026-01-12', 'Pending', 'Awaiting documents'),
('David Smith', 5, '2026-01-15', 'Rejected', 'Incomplete application'),
('Amanda Lee', 7, '2026-01-18', 'Accepted', 'Scholarship candidate'),
('James Wilson', 3, '2026-01-20', 'Pending', 'Interview scheduled');

INSERT INTO Book
(Title, Author, ISBN, CopiesTotal, CopiesAvailable)
VALUES
('Database System Concepts', 'Silberschatz', '9780073523323', 10, 8),

('Clean Code', 'Robert C. Martin', '9780132350884', 5, 4),

('Introduction to Algorithms', 'Thomas H. Cormen', '9780262033848', 7, 6),

('Computer Networks', 'Andrew Tanenbaum', '9780132126953', 6, 5),

('Artificial Intelligence', 'Stuart Russell', '9780136042594', 4, 3);

SELECT * FROM Book;
SELECT * FROM Admissions;
SELECT * FROM Student;
SELECT * FROM Book;

INSERT INTO BookLoan
(BookID, StudentID, LoanDate, DueDate, ReturnedDate, Status)
VALUES
(1, 1, '2026-05-01', '2026-05-15', NULL, 'On Loan'),

(2, 2, '2026-05-02', '2026-05-16', '2026-05-10', 'Returned'),

(3, 3, '2026-05-03', '2026-05-17', NULL, 'On Loan'),

(4, 4, '2026-05-04', '2026-05-18', NULL, 'Overdue'),

(5, 5, '2026-05-05', '2026-05-19', NULL, 'On Loan');

SELECT * FROM BookLoan;
INSERT INTO Finance
(StudentID, Amount, DueDate, PaidDate, Status, Description)
VALUES
(1, 45000.00, '2026-02-01', '2026-01-28', 'Paid', 'Tuition Fee Semester 1'),

(2, 47000.00, '2026-02-01', NULL, 'Unpaid', 'Tuition Fee Semester 1'),

(3, 39000.00, '2026-02-01', '2026-02-03', 'Paid', 'Tuition Fee Semester 1'),

(4, 52000.00, '2026-02-01', NULL, 'PartiallyPaid', 'Tuition + Residence'),

(5, 41000.00, '2026-02-01', NULL, 'Unpaid', 'Tuition Fee Semester 1');

SELECT * FROM Finance;

INSERT INTO ReportLog
(ReportName, GeneratedBy, Parameters, FilePath)
VALUES
('Student Enrollment Report', 1, 'Semester=1', 'C:\Reports\EnrollmentReport.pdf'),

('Finance Summary Report', 1, 'Year=2026', 'C:\Reports\FinanceSummary.pdf'),

('Attendance Report', 1, 'Month=May', 'C:\Reports\Attendance.pdf'),

('Library Usage Report', 1, 'Semester=1', 'C:\Reports\LibraryUsage.pdf');

CREATE TABLE Enrollment
(
    EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,

    StudentID INT NOT NULL,
    CourseID INT NOT NULL,

    EnrollmentDate DATE NOT NULL DEFAULT GETDATE(),

    AcademicYear INT NOT NULL,
    Semester INT NOT NULL,

    Status VARCHAR(20) NOT NULL DEFAULT 'Active',

    CONSTRAINT FK_Enrollment_Student
    FOREIGN KEY (StudentID)
    REFERENCES Student(StudentID),

    CONSTRAINT FK_Enrollment_Course
    FOREIGN KEY (CourseID)
    REFERENCES Course(CourseID)
);

CREATE TABLE Assessment
(
    AssessmentID INT IDENTITY(1,1) PRIMARY KEY,

    StudentID INT NOT NULL,
    ModuleID INT NOT NULL,
    LecturerID INT NOT NULL,

    AssessmentType VARCHAR(50) NOT NULL,
    MarksObtained DECIMAL(5,2) NOT NULL,
    TotalMarks DECIMAL(5,2) NOT NULL,

    AssessmentDate DATE NOT NULL,

    Remarks NVARCHAR(255),

    CONSTRAINT FK_Assessment_Student
    FOREIGN KEY (StudentID)
    REFERENCES Student(StudentID),

    CONSTRAINT FK_Assessment_Module
    FOREIGN KEY (ModuleID)
    REFERENCES Module(ModuleID),

    CONSTRAINT FK_Assessment_Lecturer
    FOREIGN KEY (LecturerID)
    REFERENCES Lecturer(LecturerID)
);

CREATE TABLE Timetable
(
    TimetableID INT IDENTITY(1,1) PRIMARY KEY,

    ModuleID INT NOT NULL,
    LecturerID INT NOT NULL,

    Room VARCHAR(50) NOT NULL,

    DayOfWeek VARCHAR(20) NOT NULL,

    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,

    CONSTRAINT FK_Timetable_Module
    FOREIGN KEY (ModuleID)
    REFERENCES Module(ModuleID),

    CONSTRAINT FK_Timetable_Lecturer
    FOREIGN KEY (LecturerID)
    REFERENCES Lecturer(LecturerID)
);

CREATE TABLE Attendance
(
    AttendanceID INT IDENTITY(1,1) PRIMARY KEY,

    StudentID INT NOT NULL,
    ModuleID INT NOT NULL,

    AttendanceDate DATE NOT NULL,

    Status VARCHAR(20) NOT NULL,

    Remarks NVARCHAR(255),

    CONSTRAINT FK_Attendance_Student
    FOREIGN KEY (StudentID)
    REFERENCES Student(StudentID),

    CONSTRAINT FK_Attendance_Module
    FOREIGN KEY (ModuleID)
    REFERENCES Module(ModuleID)
);

INSERT INTO Enrollment
(StudentID, CourseID, EnrollmentDate, AcademicYear, Semester, Status)
VALUES
(1, 1, '2026-01-15', 2026, 1, 'Active'),

(2, 2, '2026-01-16', 2026, 1, 'Active'),

(3, 5, '2026-01-17', 2026, 1, 'Active'),

(4, 7, '2026-01-18', 2026, 1, 'Active'),

(5, 3, '2026-01-19', 2026, 1, 'Active');

INSERT INTO Assessment
(StudentID, ModuleID, LecturerID, AssessmentType,
 MarksObtained, TotalMarks, AssessmentDate, Remarks)
VALUES

(1, 1, 1, 'Assignment', 85, 100, '2026-03-10', 'Excellent work'),

(1, 2, 1, 'Test', 78, 100, '2026-03-15', 'Good understanding'),

(2, 4, 2, 'Quiz', 67, 100, '2026-03-11', 'Needs improvement'),

(3, 6, 3, 'Exam', 88, 100, '2026-03-20', 'Outstanding'),

(4, 7, 4, 'Practical', 91, 100, '2026-03-18', 'Very strong practical skills'),

(5, 8, 4, 'Assignment', 74, 100, '2026-03-14', 'Good effort');

INSERT INTO Timetable
(ModuleID, LecturerID, Room, DayOfWeek, StartTime, EndTime)
VALUES

(1, 1, 'Lab A', 'Monday', '08:00', '10:00'),

(2, 1, 'Lab B', 'Tuesday', '10:00', '12:00'),

(4, 2, 'Math Hall', 'Wednesday', '09:00', '11:00'),

(6, 3, 'Physics Lab', 'Thursday', '11:00', '13:00'),

(7, 4, 'Room 204', 'Friday', '08:00', '10:00'),

(8, 4, 'Room 205', 'Friday', '11:00', '13:00');

INSERT INTO Attendance
(StudentID, ModuleID, AttendanceDate, Status, Remarks)
VALUES

(1, 1, '2026-05-01', 'Present', 'On time'),

(1, 2, '2026-05-02', 'Present', 'Participated actively'),

(2, 4, '2026-05-03', 'Absent', 'Medical leave'),

(3, 6, '2026-05-04', 'Present', 'Excellent participation'),

(4, 7, '2026-05-05', 'Late', 'Arrived 15 minutes late'),

(5, 8, '2026-05-06', 'Present', 'Completed lab work');

SELECT * FROM Enrollment;
SELECT * FROM Assessment;
SELECT * FROM Timetable;
SELECT * FROM Attendance;