-- =============================================
-- DIAGNOSTIC: Check Why Elections Not Showing
-- Run this to see what's wrong
-- =============================================

USE EVotingSystem;
GO

PRINT '========================================';
PRINT 'ELECTION DIAGNOSTIC REPORT';
PRINT '========================================';
PRINT '';

-- Check if any elections exist
DECLARE @TotalElections INT = (SELECT COUNT(*) FROM Elections);
PRINT '1. TOTAL ELECTIONS IN DATABASE:';
PRINT '   Count: ' + CAST(@TotalElections AS VARCHAR);
PRINT '';

IF @TotalElections = 0
BEGIN
    PRINT '   ⚠️ NO ELECTIONS FOUND!';
    PRINT '   → You need to create an election first';
    PRINT '   → Go to Admin Panel > Manage Elections > Create New Election';
    PRINT '';
    RETURN;
END

-- Show all elections with their status
PRINT '2. ALL ELECTIONS:';
PRINT '================';
SELECT 
    ElectionID AS ID,
    Title,
    CASE 
        WHEN IsActive = 1 THEN 'Active ✓'
        ELSE 'Inactive ✗'
    END AS [IsActive],
    CONVERT(VARCHAR(20), StartDateTime, 120) AS [Start Date],
    CONVERT(VARCHAR(20), EndDateTime, 120) AS [End Date],
    CASE 
        WHEN GETDATE() < StartDateTime THEN 'Upcoming 🕐'
        WHEN GETDATE() > EndDateTime THEN 'Ended 🏁'
        ELSE 'Active Now ✓'
    END AS [Current Status]
FROM Elections
ORDER BY ElectionID DESC;
PRINT '';

-- Check active elections
DECLARE @ActiveElections INT = (SELECT COUNT(*) FROM Elections WHERE IsActive = 1);
PRINT '3. ACTIVE ELECTIONS (IsActive = 1):';
PRINT '   Count: ' + CAST(@ActiveElections AS VARCHAR);
PRINT '';

IF @ActiveElections = 0
BEGIN
    PRINT '   ⚠️ NO ACTIVE ELECTIONS!';
    PRINT '   → All elections have IsActive = 0 (disabled)';
    PRINT '   → Go to Admin Panel > Manage Elections';
    PRINT '   → Click the toggle button to activate';
    PRINT '';
END

-- Check elections visible to students (current logic)
DECLARE @VisibleNow INT = (
    SELECT COUNT(*) 
    FROM Elections 
    WHERE IsActive = 1 
    AND StartDateTime <= GETDATE() 
    AND EndDateTime >= GETDATE()
);

PRINT '4. ELECTIONS VISIBLE TO STUDENTS (OLD LOGIC):';
PRINT '   Count: ' + CAST(@VisibleNow AS VARCHAR);
PRINT '   (IsActive=1 AND Started AND Not Ended)';
PRINT '';

IF @VisibleNow = 0 AND @ActiveElections > 0
BEGIN
    PRINT '   ⚠️ PROBLEM FOUND!';
    PRINT '   → Elections exist but are not visible';
    PRINT '   → Likely reason: Election has future start date';
    PRINT '   → OR: Election has already ended';
    PRINT '';
END

-- Check elections that SHOULD be visible (new logic)
DECLARE @ShouldBeVisible INT = (
    SELECT COUNT(*) 
    FROM Elections 
    WHERE IsActive = 1 
    AND EndDateTime >= GETDATE()
);

PRINT '5. ELECTIONS THAT SHOULD BE VISIBLE (NEW LOGIC):';
PRINT '   Count: ' + CAST(@ShouldBeVisible AS VARCHAR);
PRINT '   (IsActive=1 AND Not Yet Ended)';
PRINT '';

-- Detailed analysis
PRINT '6. DETAILED ANALYSIS:';
PRINT '===================';

DECLARE @ElectionID INT;
DECLARE @Title NVARCHAR(200);
DECLARE @IsActive BIT;
DECLARE @StartDate DATETIME;
DECLARE @EndDate DATETIME;
DECLARE @Issue NVARCHAR(500);

DECLARE election_cursor CURSOR FOR
SELECT ElectionID, Title, IsActive, StartDateTime, EndDateTime
FROM Elections
ORDER BY ElectionID DESC;

OPEN election_cursor;
FETCH NEXT FROM election_cursor INTO @ElectionID, @Title, @IsActive, @StartDate, @EndDate;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT '';
    PRINT 'Election #' + CAST(@ElectionID AS VARCHAR) + ': ' + @Title;
    PRINT '-------------------------------------------';
    
    -- Check IsActive
    IF @IsActive = 0
    BEGIN
        PRINT '   ✗ IsActive = 0 (INACTIVE)';
        PRINT '   → FIX: Activate this election in Admin Panel';
    END
    ELSE
    BEGIN
        PRINT '   ✓ IsActive = 1 (ACTIVE)';
    END
    
    -- Check dates
    PRINT '   Start: ' + CONVERT(VARCHAR(20), @StartDate, 120);
    PRINT '   End:   ' + CONVERT(VARCHAR(20), @EndDate, 120);
    PRINT '   Now:   ' + CONVERT(VARCHAR(20), GETDATE(), 120);
    
    -- Check status
    IF GETDATE() < @StartDate
    BEGIN
        DECLARE @HoursUntilStart INT = DATEDIFF(HOUR, GETDATE(), @StartDate);
        PRINT '   ⏰ UPCOMING (starts in ' + CAST(@HoursUntilStart AS VARCHAR) + ' hours)';
        IF @IsActive = 1
        BEGIN
            PRINT '   → Students will see it but cannot vote yet';
        END
    END
    ELSE IF GETDATE() > @EndDate
    BEGIN
        PRINT '   🏁 ENDED (voting closed)';
        PRINT '   → Students cannot see this';
    END
    ELSE
    BEGIN
        PRINT '   ✓ ACTIVE NOW (students can vote)';
    END
    
    -- Overall visibility
    IF @IsActive = 1 AND GETDATE() < @StartDate
    BEGIN
        PRINT '   📌 STATUS: Will show on student dashboard (upcoming)';
    END
    ELSE IF @IsActive = 1 AND GETDATE() <= @EndDate AND GETDATE() >= @StartDate
    BEGIN
        PRINT '   📌 STATUS: Showing on student dashboard (can vote)';
    END
    ELSE IF @IsActive = 1 AND GETDATE() > @EndDate
    BEGIN
        PRINT '   📌 STATUS: Hidden (ended)';
    END
    ELSE
    BEGIN
        PRINT '   📌 STATUS: Hidden (inactive)';
    END
    
    FETCH NEXT FROM election_cursor INTO @ElectionID, @Title, @IsActive, @StartDate, @EndDate;
END

CLOSE election_cursor;
DEALLOCATE election_cursor;

PRINT '';
PRINT '========================================';
PRINT 'SUMMARY & RECOMMENDATIONS';
PRINT '========================================';
PRINT '';

IF @TotalElections = 0
BEGIN
    PRINT '❌ Create an election first!';
END
ELSE IF @ActiveElections = 0
BEGIN
    PRINT '❌ Activate at least one election!';
END
ELSE IF @ShouldBeVisible = 0
BEGIN
    PRINT '❌ All active elections have ended!';
    PRINT '   → Create a new election or extend existing ones';
END
ELSE
BEGIN
    PRINT '✅ You have ' + CAST(@ShouldBeVisible AS VARCHAR) + ' election(s) ready for students!';
    PRINT '';
    PRINT 'TO VERIFY:';
    PRINT '1. Login as student';
    PRINT '2. Go to student dashboard';
    PRINT '3. Press F5 to refresh';
    PRINT '4. You should see the election(s)';
END

PRINT '';
PRINT '========================================';

GO



