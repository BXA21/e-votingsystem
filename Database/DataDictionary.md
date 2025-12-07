# E-VOTING SYSTEM - Data Dictionary

## Database: EVotingSystem
**DBMS:** Microsoft SQL Server 2019+  
**Purpose:** Store and manage all data for Gulf College E-Voting System

---

## Table 1: Students

**Description:** Stores student voter accounts who are eligible to vote in elections.

| Column Name | Data Type | Constraints | Description |
|------------|-----------|-------------|-------------|
| StudentID | INT | PRIMARY KEY, IDENTITY(1,1) | Unique identifier for each student (auto-increment) |
| StudentNumber | NVARCHAR(50) | NOT NULL, UNIQUE | Official Gulf College student ID number (e.g., "S001", "GC2025001") |
| FullName | NVARCHAR(200) | NOT NULL | Student's complete name (e.g., "Ahmed Al-Balushi") |
| Email | NVARCHAR(200) | NOT NULL, UNIQUE, CHECK (Email LIKE '%@%') | Student's email address (must contain '@') |
| PasswordHash | NVARCHAR(255) | NOT NULL | BCrypt hashed password (never store plain text) |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Account status (1 = Active, 0 = Deactivated) |
| CreatedDate | DATETIME | NOT NULL, DEFAULT GETDATE() | Date/time when account was created |
| LastLoginDate | DATETIME | NULL | Last successful login timestamp |

**Indexes:**
- `IX_Students_StudentNumber` - Speed up login queries by StudentNumber
- `IX_Students_Email` - Speed up login queries by Email

**Business Rules:**
- StudentNumber must be unique (enforced by UNIQUE constraint)
- Email must be unique and contain '@' symbol
- Only active students (IsActive = 1) can vote

---

## Table 2: Admins

**Description:** Stores administrator accounts with different roles for managing the system.

| Column Name | Data Type | Constraints | Description |
|------------|-----------|-------------|-------------|
| AdminID | INT | PRIMARY KEY, IDENTITY(1,1) | Unique identifier for each admin |
| Username | NVARCHAR(100) | NOT NULL, UNIQUE | Admin login username |
| PasswordHash | NVARCHAR(255) | NOT NULL | BCrypt hashed password |
| FullName | NVARCHAR(200) | NOT NULL | Administrator's full name |
| Role | NVARCHAR(50) | NOT NULL, DEFAULT 'ElectionAdmin', CHECK | Admin role: 'SuperAdmin' or 'ElectionAdmin' |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Account status (1 = Active, 0 = Deactivated) |
| CreatedDate | DATETIME | NOT NULL, DEFAULT GETDATE() | Account creation date/time |
| LastLoginDate | DATETIME | NULL | Last successful login timestamp |

**Indexes:**
- `IX_Admins_Username` - Speed up login queries

**Business Rules:**
- Role must be either 'SuperAdmin' or 'ElectionAdmin'
- SuperAdmin can manage other admins; ElectionAdmin can only manage elections

---

## Table 3: Elections

**Description:** Stores election definitions including title, description, and time bounds.

| Column Name | Data Type | Constraints | Description |
|------------|-----------|-------------|-------------|
| ElectionID | INT | PRIMARY KEY, IDENTITY(1,1) | Unique identifier for each election |
| Title | NVARCHAR(200) | NOT NULL | Election title (e.g., "Student Council Election 2025") |
| Description | NVARCHAR(1000) | NULL | Detailed description of the election and positions |
| StartDateTime | DATETIME | NOT NULL | Date/time when voting opens |
| EndDateTime | DATETIME | NOT NULL | Date/time when voting closes |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Election status (1 = Active, 0 = Inactive) |
| CreatedDate | DATETIME | NOT NULL, DEFAULT GETDATE() | When election was created |
| CreatedByAdminID | INT | NULL, FOREIGN KEY → Admins(AdminID) | Admin who created the election |

**Indexes:**
- `IX_Elections_Active_Dates` - Composite index for filtering active elections by date range

**Business Rules:**
- EndDateTime must be after StartDateTime (enforced by CHECK constraint)
- Students can only vote when: `GETDATE() >= StartDateTime AND GETDATE() <= EndDateTime`
- IsActive controls visibility; inactive elections are hidden from students

---

## Table 4: Candidates

**Description:** Stores candidates running in each election.

| Column Name | Data Type | Constraints | Description |
|------------|-----------|-------------|-------------|
| CandidateID | INT | PRIMARY KEY, IDENTITY(1,1) | Unique identifier for each candidate |
| ElectionID | INT | NOT NULL, FOREIGN KEY → Elections(ElectionID) | Which election this candidate belongs to |
| FullName | NVARCHAR(200) | NOT NULL | Candidate's full name |
| Position | NVARCHAR(100) | NOT NULL | Position running for (e.g., "President", "Vice President") |
| PhotoPath | NVARCHAR(500) | NULL | Relative path to candidate's photo (e.g., "/uploads/candidate1.jpg") |
| Description | NVARCHAR(1000) | NULL | Candidate's bio/statement |
| DisplayOrder | INT | NOT NULL, DEFAULT 0 | Order for displaying candidates on ballot |
| CreatedDate | DATETIME | NOT NULL, DEFAULT GETDATE() | When candidate was added |

**Indexes:**
- `IX_Candidates_ElectionID` - Speed up queries for candidates by election

**Business Rules:**
- Cascade delete: If election is deleted, all its candidates are deleted
- Candidates are displayed in order of DisplayOrder field

---

## Table 5: Votes

**Description:** Stores cast votes. CRITICAL for ensuring one vote per student per election.

| Column Name | Data Type | Constraints | Description |
|------------|-----------|-------------|-------------|
| VoteID | INT | PRIMARY KEY, IDENTITY(1,1) | Unique identifier for each vote record |
| ElectionID | INT | NOT NULL, FOREIGN KEY → Elections(ElectionID) | Which election this vote is for |
| StudentID | INT | NOT NULL, FOREIGN KEY → Students(StudentID) | Which student cast this vote |
| CandidateID | INT | NOT NULL, FOREIGN KEY → Candidates(CandidateID) | Which candidate received the vote |
| TimeStamp | DATETIME | NOT NULL, DEFAULT GETDATE() | When the vote was cast |

**Indexes:**
- `IX_Votes_ElectionID` - For result calculations
- `IX_Votes_StudentID` - For checking if student has voted
- `IX_Votes_CandidateID` - For counting votes per candidate
- `IX_Votes_TimeStamp` - For time-based analytics

**Unique Constraint:**
- `UQ_Votes_StudentElection` on (StudentID, ElectionID) - **CRITICAL: Ensures one vote per student per election**

**Business Rules:**
- A student can vote only ONCE per election (enforced by unique constraint)
- Vote records are never deleted (maintain election integrity)
- Cascade delete with Elections and Students for data cleanup

---

## Table 6: ConfigurationSettings

**Description:** Stores system configuration as key-value pairs.

| Column Name | Data Type | Constraints | Description |
|------------|-----------|-------------|-------------|
| ConfigKey | NVARCHAR(100) | PRIMARY KEY | Unique configuration key name |
| ConfigValue | NVARCHAR(1000) | NOT NULL | Configuration value |
| Description | NVARCHAR(500) | NULL | Human-readable description of setting |
| LastModified | DATETIME | NOT NULL, DEFAULT GETDATE() | When setting was last changed |

**Sample Configuration Keys:**
- `SystemName` - Display name of the system
- `MinPasswordLength` - Minimum password length requirement
- `SessionTimeoutMinutes` - Session timeout duration
- `EnableEmailNotifications` - Toggle email notifications

---

## Views

### vw_ElectionSummary

**Purpose:** Provides a summary of each election with vote counts and status.

**Columns:**
- ElectionID, Title, Description, StartDateTime, EndDateTime, IsActive
- TotalVotes - Count of votes cast
- TotalCandidates - Number of candidates
- Status - 'Upcoming', 'Active', or 'Ended' based on current date/time

### vw_CandidateVoteCount

**Purpose:** Shows vote counts for each candidate.

**Columns:**
- CandidateID, ElectionID, CandidateName, Position, ElectionTitle
- VoteCount - Number of votes received

---

## Stored Procedures

### sp_GetElectionResults (@ElectionID INT)

**Purpose:** Retrieve comprehensive results for a specific election.

**Returns 3 Result Sets:**
1. **Election Summary:** TotalRegisteredStudents, TotalVotesCast, TurnoutPercentage
2. **Candidate Results:** CandidateName, Position, VotesReceived, VotePercentage
3. **Voting Trend:** VotingHour (0-23), VotesCount per hour

### sp_HasStudentVoted (@StudentID INT, @ElectionID INT)

**Purpose:** Check if a student has already voted in an election.

**Returns:** HasVoted (BIT) - 1 if voted, 0 if not voted

### sp_GetVoterParticipation (@ElectionID INT)

**Purpose:** List all students and their participation status WITHOUT revealing vote choices.

**Returns:** StudentNumber, FullName, Email, ParticipationStatus ('Voted' or 'Not Voted'), VotedAt

**Security Note:** This procedure NEVER reveals which candidate a student voted for.

---

## Relationships Diagram

```
Admins (1) ----creates----> (many) Elections
Elections (1) ----has----> (many) Candidates
Elections (1) ----has----> (many) Votes
Students (1) ----casts----> (many) Votes
Candidates (1) ----receives----> (many) Votes

Key Constraint: (StudentID, ElectionID) is UNIQUE in Votes table
```

---

## Security Considerations

1. **Password Storage:** All passwords stored as BCrypt hashes (never plain text)
2. **Vote Privacy:** Individual votes cannot be traced back to students in results
3. **SQL Injection Prevention:** All queries use parameterized statements
4. **Data Integrity:** Foreign keys and constraints maintain referential integrity
5. **Audit Trail:** CreatedDate and TimeStamp fields for tracking

---

## Performance Optimization

1. **Indexes:** Strategic indexes on frequently queried columns
2. **Views:** Pre-computed aggregations for common queries
3. **Stored Procedures:** Optimized queries for complex operations
4. **Constraints:** Database-level validation for data integrity

---

**Last Updated:** November 24, 2025  
**Version:** 1.0






