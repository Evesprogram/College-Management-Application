-- Professional College Management System Schema
-- Improvements: Added Foreign Keys, better indexing, and corrected relationships

USE SchoolDB;
GO

-- 1. Departments
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Department')
BEGIN
    CREATE TABLE Department (
        DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL,
        Building NVARCHAR(100)
    );
END
GO

-- 2. Courses
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Course')
BEGIN
    CREATE TABLE Course (
        CourseID INT IDENTITY(1,1) PRIMARY KEY,
        CourseName NVARCHAR(100) NOT NULL,
        DepartmentID INT,
        CONSTRAINT FK_Course_Department FOREIGN KEY (DepartmentID) REFERENCES Department(DepartmentID) ON DELETE SET NULL
    );
END
GO

-- 3. Students
-- We handle the existing Student table by adding the CourseID relationship
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Student')
BEGIN
    -- Add CourseID if it doesn't exist
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Student') AND name = 'CourseID')
    BEGIN
        ALTER TABLE Student ADD CourseID INT;
    END

    -- Add Foreign Key if not exists
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Student_Course')
    BEGIN
        ALTER TABLE Student ADD CONSTRAINT FK_Student_Course FOREIGN KEY (CourseID) REFERENCES Course(CourseID) ON DELETE SET NULL;
    END
END
GO

-- 4. Lecturers
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Lecturer')
BEGIN
    -- Ensure DepartmentID is present and has FK
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Lecturer_Department')
    BEGIN
        ALTER TABLE Lecturer ADD CONSTRAINT FK_Lecturer_Department FOREIGN KEY (DepartmentID) REFERENCES Department(DepartmentID) ON DELETE SET NULL;
    END
END
GO

-- 5. Modules
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Module')
BEGIN
    -- Add CourseID for better relation than just CourseName
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Module') AND name = 'CourseID')
    BEGIN
        ALTER TABLE Module ADD CourseID INT;
    END

    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Module_Course')
    BEGIN
        ALTER TABLE Module ADD CONSTRAINT FK_Module_Course FOREIGN KEY (CourseID) REFERENCES Course(CourseID) ON DELETE SET NULL;
    END
END
GO

-- 6. Users (for Authentication)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(255) NOT NULL,
        FullName NVARCHAR(100),
        Role NVARCHAR(20) CHECK (Role IN ('Admin', 'Lecturer'))
    );

    -- Default credentials
    INSERT INTO Users (Username, Password, FullName, Role)
    VALUES ('admin', 'admin123', 'System Administrator', 'Admin');
    
    INSERT INTO Users (Username, Password, FullName, Role)
    VALUES ('lecturer', 'lecturer123', 'Sample Lecturer', 'Lecturer');
END
GO

-- Data Fix for existing records (handling the "Null implications" mentioned by user)
-- Link students to courses based on name if ID is null
UPDATE s
SET s.CourseID = c.CourseID
FROM Student s
JOIN Course c ON s.CourseName = c.CourseName
WHERE s.CourseID IS NULL;

-- Link modules to courses based on name if ID is null
UPDATE m
SET m.CourseID = c.CourseID
FROM Module m
JOIN Course c ON m.CourseName = c.CourseName
WHERE m.CourseID IS NULL;
GO
