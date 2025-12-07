-- Add sample election for testing
USE EVotingSystem;
GO

-- Check if any elections exist
IF NOT EXISTS (SELECT 1 FROM Elections)
BEGIN
    -- Add a sample active election
    INSERT INTO Elections (Title, Description, StartDateTime, EndDateTime, IsActive, IsArchived, CreatedDate)
    VALUES 
    (
        'Student Council President 2025',
        'Annual election for Student Council President position. Vote for your preferred candidate.',
        DATEADD(day, -1, GETDATE()), -- Started yesterday
        DATEADD(day, 7, GETDATE()),  -- Ends in 7 days
        1,  -- Active
        0,  -- Not archived
        GETDATE()
    );

    DECLARE @ElectionID INT = SCOPE_IDENTITY();

    -- Add sample candidates
    INSERT INTO Candidates (ElectionID, FullName, Position, Description, PhotoPath)
    VALUES 
    (@ElectionID, 'Ahmed Al-Balushi', 'President', 'Computer Science student with leadership experience.', NULL),
    (@ElectionID, 'Sara Al-Lawati', 'President', 'Business Administration student passionate about student welfare.', NULL),
    (@ElectionID, 'Mohammed Al-Kindi', 'President', 'Engineering student with innovative ideas for campus improvement.', NULL);

    PRINT '✓ Sample election and candidates created successfully!';
END
ELSE
BEGIN
    PRINT '- Elections already exist in database';
END
GO

-- Display current elections
SELECT 
    e.ElectionID,
    e.Title,
    e.StartDateTime,
    e.EndDateTime,
    e.IsActive,
    e.IsArchived,
    COUNT(c.CandidateID) as CandidateCount
FROM Elections e
LEFT JOIN Candidates c ON e.ElectionID = c.ElectionID
GROUP BY e.ElectionID, e.Title, e.StartDateTime, e.EndDateTime, e.IsActive, e.IsArchived;
GO






