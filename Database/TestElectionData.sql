-- =============================================
-- SMART VOTING SYSTEM - Test Election Data
-- Creates ONE realistic test election for student voting
-- =============================================

USE EVotingSystem;
GO

PRINT '========================================';
PRINT 'Creating Test Election for Student Dashboard';
PRINT '========================================';
PRINT '';

-- Get the admin ID (should be marwaadmin or any existing admin)
DECLARE @AdminID INT = (SELECT TOP 1 AdminID FROM Admins ORDER BY AdminID);

IF @AdminID IS NULL
BEGIN
    PRINT 'ERROR: No admin account found. Please create an admin first.';
    RETURN;
END

-- =============================================
-- 1. DELETE OLD TEST DATA (Clean slate)
-- =============================================
PRINT 'Step 1: Cleaning old test data...';

-- Delete in correct order due to foreign keys
DELETE FROM Votes WHERE ElectionID IN (SELECT ElectionID FROM Elections WHERE Title LIKE '%Student Council%');
DELETE FROM Candidates WHERE ElectionID IN (SELECT ElectionID FROM Elections WHERE Title LIKE '%Student Council%');
DELETE FROM Elections WHERE Title LIKE '%Student Council%';

PRINT '✓ Old test data cleaned';
PRINT '';

-- =============================================
-- 2. CREATE TEST ELECTION
-- =============================================
PRINT 'Step 2: Creating test election...';

DECLARE @ElectionID INT;

INSERT INTO Elections (Title, Description, StartDateTime, EndDateTime, IsActive, CreatedByAdminID, CreatedDate)
VALUES (
    'Student Council Election 2025',
    'Annual election to select the Student Council representatives who will advocate for student interests, organize campus events, and serve as liaisons between students and administration. Vote for your preferred candidates for President and Vice President positions.',
    DATEADD(HOUR, -2, GETDATE()),  -- Started 2 hours ago
    DATEADD(DAY, 5, GETDATE()),     -- Ends in 5 days
    1,                               -- Active
    @AdminID,
    GETDATE()
);

SET @ElectionID = SCOPE_IDENTITY();

PRINT '✓ Election created: Student Council Election 2025';
PRINT '  - Election ID: ' + CAST(@ElectionID AS VARCHAR);
PRINT '  - Start: ' + CONVERT(VARCHAR, DATEADD(HOUR, -2, GETDATE()), 120);
PRINT '  - End: ' + CONVERT(VARCHAR, DATEADD(DAY, 5, GETDATE()), 120);
PRINT '  - Status: ACTIVE ✓';
PRINT '';

-- =============================================
-- 3. CREATE TEST CANDIDATES
-- =============================================
PRINT 'Step 3: Creating test candidates...';

-- Presidential Candidates
INSERT INTO Candidates (ElectionID, FullName, Position, Description, DisplayOrder, VoteCount, CreatedDate)
VALUES 
(
    @ElectionID,
    'Sarah Johnson',
    'President',
    'Computer Science major with 3 years of leadership experience. Former president of the Technology Club, passionate about digital innovation and student welfare. Committed to improving campus facilities, expanding mental health resources, and creating more networking opportunities with industry professionals.',
    1,
    0,
    GETDATE()
),
(
    @ElectionID,
    'Michael Chen',
    'President',
    'Business Administration student and current Debate Club president. Strong advocate for student rights with proven track record in negotiation and event organization. Plans to focus on transparent communication, affordable campus services, and stronger alumni connections.',
    2,
    0,
    GETDATE()
);

PRINT '✓ Presidential candidates created:';
PRINT '  1. Sarah Johnson (President)';
PRINT '  2. Michael Chen (President)';
PRINT '';

-- Vice Presidential Candidates
INSERT INTO Candidates (ElectionID, FullName, Position, Description, DisplayOrder, VoteCount, CreatedDate)
VALUES 
(
    @ElectionID,
    'Aisha Al-Rashid',
    'Vice President',
    'Engineering student dedicated to sustainability and campus infrastructure improvements. Led successful campaigns for recycling programs and eco-friendly initiatives. Wants to implement smart campus technologies and improve study spaces.',
    3,
    0,
    GETDATE()
),
(
    @ElectionID,
    'David Martinez',
    'Vice President',
    'Information Technology major focused on digital transformation. Created the popular student portal app and organized multiple hackathons. Aims to modernize student services, enhance online resources, and bridge the gap between different departments.',
    4,
    0,
    GETDATE()
);

PRINT '✓ Vice Presidential candidates created:';
PRINT '  3. Aisha Al-Rashid (Vice President)';
PRINT '  4. David Martinez (Vice President)';
PRINT '';

-- =============================================
-- 4. VERIFICATION & SUMMARY
-- =============================================
PRINT '========================================';
PRINT 'TEST ELECTION SETUP COMPLETE! ✓';
PRINT '========================================';
PRINT '';

-- Get summary statistics
DECLARE @TotalCandidates INT = (SELECT COUNT(*) FROM Candidates WHERE ElectionID = @ElectionID);
DECLARE @TotalVotes INT = (SELECT COUNT(*) FROM Votes WHERE ElectionID = @ElectionID);
DECLARE @ElectionStatus VARCHAR(20) = (
    SELECT CASE 
        WHEN IsActive = 1 AND GETDATE() BETWEEN StartDateTime AND EndDateTime THEN 'ACTIVE NOW ✓'
        WHEN IsActive = 1 AND GETDATE() < StartDateTime THEN 'UPCOMING'
        WHEN IsActive = 1 AND GETDATE() > EndDateTime THEN 'ENDED'
        ELSE 'INACTIVE'
    END
    FROM Elections 
    WHERE ElectionID = @ElectionID
);

PRINT 'ELECTION SUMMARY:';
PRINT '================';
PRINT 'Election ID: ' + CAST(@ElectionID AS VARCHAR);
PRINT 'Title: Student Council Election 2025';
PRINT 'Status: ' + @ElectionStatus;
PRINT 'Candidates: ' + CAST(@TotalCandidates AS VARCHAR) + ' candidates';
PRINT 'Votes Cast: ' + CAST(@TotalVotes AS VARCHAR) + ' votes';
PRINT '';

PRINT 'CANDIDATES:';
PRINT '===========';
SELECT 
    CAST(CandidateID AS VARCHAR(5)) AS ID,
    FullName AS [Candidate Name],
    Position,
    CAST(DisplayOrder AS VARCHAR(5)) AS [Order],
    CAST(VoteCount AS VARCHAR(10)) AS Votes
FROM Candidates 
WHERE ElectionID = @ElectionID
ORDER BY DisplayOrder;
PRINT '';

PRINT '⚠️ IMPORTANT NOTES:';
PRINT '==================';
PRINT '✓ This election is ACTIVE and will appear on student dashboards';
PRINT '✓ Students can vote immediately after logging in';
PRINT '✓ Election will automatically end in 5 days';
PRINT '✓ To view results, go to Admin > Manage Elections > Results';
PRINT '';

PRINT '📝 TO TEST AS STUDENT:';
PRINT '=====================';
PRINT '1. Register a new student account (or use existing)';
PRINT '2. Login to student dashboard';
PRINT '3. You will see "Student Council Election 2025"';
PRINT '4. Click "Vote Now" button';
PRINT '5. Select your candidates and submit';
PRINT '';

PRINT '👨‍💼 TO MANAGE AS ADMIN:';
PRINT '======================';
PRINT '1. Login as admin (marwaadmin / 123)';
PRINT '2. Go to "Manage Elections" tab';
PRINT '3. You will see the election with 4 candidates';
PRINT '4. Click "Results" to view vote counts';
PRINT '5. Click "Manage Candidates" to edit candidate info';
PRINT '';

PRINT '✅ Script execution completed successfully!';
PRINT '';

GO



