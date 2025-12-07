-- ===================================================
-- UPDATE SCHEMA FOR NEW FEATURES
-- E-Voting System Enhancement
-- ===================================================

USE EVotingSystem;
GO

-- 1. Add Department to Students table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'Department')
BEGIN
    ALTER TABLE Students ADD Department NVARCHAR(100) NULL;
    PRINT '✓ Added Department column to Students table';
END
ELSE
    PRINT '- Department column already exists in Students table';
GO

-- 2. Add LastLoginDate to Students table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Students') AND name = 'LastLoginDate')
BEGIN
    ALTER TABLE Students ADD LastLoginDate DATETIME NULL;
    PRINT '✓ Added LastLoginDate column to Students table';
END
ELSE
    PRINT '- LastLoginDate column already exists in Students table';
GO

-- 3. Add DeviceType to Votes table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Votes') AND name = 'DeviceType')
BEGIN
    ALTER TABLE Votes ADD DeviceType NVARCHAR(20) NULL;
    PRINT '✓ Added DeviceType column to Votes table';
END
ELSE
    PRINT '- DeviceType column already exists in Votes table';
GO

-- 4. Add IsArchived to Elections table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Elections') AND name = 'IsArchived')
BEGIN
    ALTER TABLE Elections ADD IsArchived BIT NOT NULL DEFAULT 0;
    PRINT '✓ Added IsArchived column to Elections table';
END
ELSE
    PRINT '- IsArchived column already exists in Elections table';
GO

-- 5. Create AuditLog table for Admin Activity Logging
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        AuditLogID INT IDENTITY(1,1) PRIMARY KEY,
        AdminID INT NOT NULL FOREIGN KEY REFERENCES Admins(AdminID),
        Action NVARCHAR(100) NOT NULL,
        EntityType NVARCHAR(50) NOT NULL,
        EntityID INT NULL,
        Details NVARCHAR(MAX) NULL,
        IPAddress NVARCHAR(50) NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_AuditLogs_AdminID ON AuditLogs(AdminID);
    CREATE INDEX IX_AuditLogs_CreatedDate ON AuditLogs(CreatedDate DESC);
    CREATE INDEX IX_AuditLogs_EntityType ON AuditLogs(EntityType);
    
    PRINT '✓ Created AuditLogs table with indexes';
END
ELSE
    PRINT '- AuditLogs table already exists';
GO

-- 6. Update existing data with default values
UPDATE Students SET Department = 'General' WHERE Department IS NULL;
UPDATE Votes SET DeviceType = 'Unknown' WHERE DeviceType IS NULL;
UPDATE Elections SET IsArchived = 0 WHERE IsArchived IS NULL;
GO

PRINT '';
PRINT '========================================';
PRINT 'Database schema updated successfully!';
PRINT '========================================';
PRINT 'New Features Added:';
PRINT '1. ✓ Student Department field';
PRINT '2. ✓ Student Last Login tracking';
PRINT '3. ✓ Device Type tracking for votes';
PRINT '4. ✓ Election Archiving capability';
PRINT '5. ✓ Admin Activity Audit Log';
PRINT '========================================';
GO






