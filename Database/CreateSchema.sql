-- =============================================
-- E-VOTING SYSTEM - Database Schema
-- Gulf College - Oman
-- Database: Microsoft SQL Server 2019+
-- =============================================

USE master;
GO

-- Create Database if not exists
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EVotingSystem')
BEGIN
    CREATE DATABASE EVotingSystem;
END
GO

USE EVotingSystem;
GO

-- =============================================
-- TABLE 1: Students
-- Description: Stores student voter accounts
-- =============================================
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL
    DROP TABLE dbo.Students;
GO

CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentNumber NVARCHAR(50) NOT NULL UNIQUE,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL,
    CONSTRAINT CK_Students_Email CHECK (Email LIKE '%@%')
);
GO

-- Index for faster login queries
CREATE NONCLUSTERED INDEX IX_Students_StudentNumber ON Students(StudentNumber);
CREATE NONCLUSTERED INDEX IX_Students_Email ON Students(Email);
GO

-- =============================================
-- TABLE 2: Admins
-- Description: Stores administrator accounts
-- =============================================
IF OBJECT_ID('dbo.Admins', 'U') IS NOT NULL
    DROP TABLE dbo.Admins;
GO

CREATE TABLE Admins (
    AdminID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'ElectionAdmin',
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL,
    CONSTRAINT CK_Admins_Role CHECK (Role IN ('SuperAdmin', 'ElectionAdmin'))
);
GO

CREATE NONCLUSTERED INDEX IX_Admins_Username ON Admins(Username);
GO

-- =============================================
-- TABLE 3: Elections
-- Description: Stores election definitions
-- =============================================
IF OBJECT_ID('dbo.Elections', 'U') IS NOT NULL
    DROP TABLE dbo.Elections;
GO

CREATE TABLE Elections (
    ElectionID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    StartDateTime DATETIME NOT NULL,
    EndDateTime DATETIME NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedByAdminID INT NULL,
    CONSTRAINT CK_Elections_DateRange CHECK (EndDateTime > StartDateTime),
    CONSTRAINT FK_Elections_Admins FOREIGN KEY (CreatedByAdminID) REFERENCES Admins(AdminID) ON DELETE SET NULL
);
GO

-- Index for filtering active elections by date
CREATE NONCLUSTERED INDEX IX_Elections_Active_Dates ON Elections(IsActive, StartDateTime, EndDateTime);
GO

-- =============================================
-- TABLE 4: Candidates
-- Description: Stores candidates for each election
-- =============================================
IF OBJECT_ID('dbo.Candidates', 'U') IS NOT NULL
    DROP TABLE dbo.Candidates;
GO

CREATE TABLE Candidates (
    CandidateID INT IDENTITY(1,1) PRIMARY KEY,
    ElectionID INT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Position NVARCHAR(100) NOT NULL,
    PhotoPath NVARCHAR(500) NULL,
    Description NVARCHAR(1000) NULL,
    DisplayOrder INT NOT NULL DEFAULT 0,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Candidates_Elections FOREIGN KEY (ElectionID) REFERENCES Elections(ElectionID) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX IX_Candidates_ElectionID ON Candidates(ElectionID);
GO

-- =============================================
-- TABLE 5: Votes
-- Description: Stores cast votes
-- CRITICAL: Ensures ONE vote per student per election
-- =============================================
IF OBJECT_ID('dbo.Votes', 'U') IS NOT NULL
    DROP TABLE dbo.Votes;
GO

CREATE TABLE Votes (
    VoteID INT IDENTITY(1,1) PRIMARY KEY,
    ElectionID INT NOT NULL,
    StudentID INT NOT NULL,
    CandidateID INT NOT NULL,
    TimeStamp DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Votes_Elections FOREIGN KEY (ElectionID) REFERENCES Elections(ElectionID) ON DELETE CASCADE,
    CONSTRAINT FK_Votes_Students FOREIGN KEY (StudentID) REFERENCES Students(StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_Votes_Candidates FOREIGN KEY (CandidateID) REFERENCES Candidates(CandidateID) ON DELETE NO ACTION,
    -- CRITICAL CONSTRAINT: One vote per student per election
    CONSTRAINT UQ_Votes_StudentElection UNIQUE (StudentID, ElectionID)
);
GO

-- Indexes for performance
CREATE NONCLUSTERED INDEX IX_Votes_ElectionID ON Votes(ElectionID);
CREATE NONCLUSTERED INDEX IX_Votes_StudentID ON Votes(StudentID);
CREATE NONCLUSTERED INDEX IX_Votes_CandidateID ON Votes(CandidateID);
CREATE NONCLUSTERED INDEX IX_Votes_TimeStamp ON Votes(TimeStamp);
GO

-- =============================================
-- TABLE 6: ConfigurationSettings (Optional)
-- Description: Stores system configuration key-value pairs
-- =============================================
IF OBJECT_ID('dbo.ConfigurationSettings', 'U') IS NOT NULL
    DROP TABLE dbo.ConfigurationSettings;
GO

CREATE TABLE ConfigurationSettings (
    ConfigKey NVARCHAR(100) PRIMARY KEY,
    ConfigValue NVARCHAR(1000) NOT NULL,
    Description NVARCHAR(500) NULL,
    LastModified DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =============================================
-- VIEWS FOR REPORTING
-- =============================================

-- View: Election Summary
IF OBJECT_ID('dbo.vw_ElectionSummary', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ElectionSummary;
GO

CREATE VIEW vw_ElectionSummary AS
SELECT 
    e.ElectionID,
    e.Title,
    e.Description,
    e.StartDateTime,
    e.EndDateTime,
    e.IsActive,
    COUNT(DISTINCT v.VoteID) AS TotalVotes,
    COUNT(DISTINCT c.CandidateID) AS TotalCandidates,
    CASE 
        WHEN GETDATE() < e.StartDateTime THEN 'Upcoming'
        WHEN GETDATE() > e.EndDateTime THEN 'Ended'
        ELSE 'Active'
    END AS Status
FROM Elections e
LEFT JOIN Candidates c ON e.ElectionID = c.ElectionID
LEFT JOIN Votes v ON e.ElectionID = v.ElectionID
GROUP BY e.ElectionID, e.Title, e.Description, e.StartDateTime, e.EndDateTime, e.IsActive;
GO

-- View: Candidate Vote Counts
IF OBJECT_ID('dbo.vw_CandidateVoteCount', 'V') IS NOT NULL
    DROP VIEW dbo.vw_CandidateVoteCount;
GO

CREATE VIEW vw_CandidateVoteCount AS
SELECT 
    c.CandidateID,
    c.ElectionID,
    c.FullName AS CandidateName,
    c.Position,
    e.Title AS ElectionTitle,
    COUNT(v.VoteID) AS VoteCount
FROM Candidates c
INNER JOIN Elections e ON c.ElectionID = e.ElectionID
LEFT JOIN Votes v ON c.CandidateID = v.CandidateID
GROUP BY c.CandidateID, c.ElectionID, c.FullName, c.Position, e.Title;
GO

-- =============================================
-- STORED PROCEDURES
-- =============================================

-- SP: Get Election Results
IF OBJECT_ID('dbo.sp_GetElectionResults', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetElectionResults;
GO

CREATE PROCEDURE sp_GetElectionResults
    @ElectionID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Total registered students
    DECLARE @TotalStudents INT = (SELECT COUNT(*) FROM Students WHERE IsActive = 1);
    
    -- Total votes cast in this election
    DECLARE @TotalVotes INT = (SELECT COUNT(*) FROM Votes WHERE ElectionID = @ElectionID);
    
    -- Turnout percentage
    DECLARE @TurnoutPercentage DECIMAL(5,2) = 
        CASE 
            WHEN @TotalStudents > 0 THEN (@TotalVotes * 100.0 / @TotalStudents)
            ELSE 0
        END;
    
    -- Election info
    SELECT 
        e.ElectionID,
        e.Title,
        e.Description,
        e.StartDateTime,
        e.EndDateTime,
        @TotalStudents AS TotalRegisteredStudents,
        @TotalVotes AS TotalVotesCast,
        @TurnoutPercentage AS TurnoutPercentage
    FROM Elections e
    WHERE e.ElectionID = @ElectionID;
    
    -- Candidate results
    SELECT 
        c.CandidateID,
        c.FullName AS CandidateName,
        c.Position,
        c.PhotoPath,
        COUNT(v.VoteID) AS VotesReceived,
        CASE 
            WHEN @TotalVotes > 0 THEN (COUNT(v.VoteID) * 100.0 / @TotalVotes)
            ELSE 0
        END AS VotePercentage
    FROM Candidates c
    LEFT JOIN Votes v ON c.CandidateID = v.CandidateID
    WHERE c.ElectionID = @ElectionID
    GROUP BY c.CandidateID, c.FullName, c.Position, c.PhotoPath
    ORDER BY VotesReceived DESC;
    
    -- Time-based voting trend (grouped by hour)
    SELECT 
        DATEPART(HOUR, v.TimeStamp) AS VotingHour,
        COUNT(*) AS VotesCount
    FROM Votes v
    WHERE v.ElectionID = @ElectionID
    GROUP BY DATEPART(HOUR, v.TimeStamp)
    ORDER BY VotingHour;
END
GO

-- SP: Check if Student Has Voted
IF OBJECT_ID('dbo.sp_HasStudentVoted', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_HasStudentVoted;
GO

CREATE PROCEDURE sp_HasStudentVoted
    @StudentID INT,
    @ElectionID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CASE WHEN EXISTS (
            SELECT 1 FROM Votes 
            WHERE StudentID = @StudentID 
            AND ElectionID = @ElectionID
        ) THEN CAST(1 AS BIT)
        ELSE CAST(0 AS BIT)
        END AS HasVoted;
END
GO

-- SP: Get Voter Participation List (without revealing vote choices)
IF OBJECT_ID('dbo.sp_GetVoterParticipation', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetVoterParticipation;
GO

CREATE PROCEDURE sp_GetVoterParticipation
    @ElectionID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        s.StudentNumber,
        s.FullName,
        s.Email,
        CASE 
            WHEN v.VoteID IS NOT NULL THEN 'Voted'
            ELSE 'Not Voted'
        END AS ParticipationStatus,
        v.TimeStamp AS VotedAt
    FROM Students s
    LEFT JOIN Votes v ON s.StudentID = v.StudentID AND v.ElectionID = @ElectionID
    WHERE s.IsActive = 1
    ORDER BY s.FullName;
END
GO

PRINT 'Database schema created successfully!';
GO






