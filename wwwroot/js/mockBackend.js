/**
 * Smart Voting System - Frontend Mock Backend
 * This script bypasses the backend completely and makes the system work
 * entirely on the frontend using localStorage for data persistence.
 * 
 * Features:
 * - Realistic authentication with success/failure scenarios
 * - Complete CRUD operations for elections, candidates, students
 * - Vote casting with validation
 * - Session management
 * - Dashboard statistics
 */

(function() {
    'use strict';

    // ============================================
    // MOCK DATA STORE
    // ============================================
    const STORAGE_KEYS = {
        ADMINS: 'evoting_admins',
        STUDENTS: 'evoting_students',
        ELECTIONS: 'evoting_elections',
        CANDIDATES: 'evoting_candidates',
        VOTES: 'evoting_votes',
        AUDIT_LOGS: 'evoting_audit_logs',
        SESSION: 'evoting_session'
    };

    // Initialize default data
    function initializeData() {
        // Default Admin
        if (!localStorage.getItem(STORAGE_KEYS.ADMINS)) {
            const defaultAdmins = [
                {
                    AdminID: 1,
                    Username: 'marwaadmin',
                    PasswordHash: 'MarwaAdmin@2025!', // In real app this would be hashed
                    FullName: 'Marwa - System Administrator',
                    Role: 'SuperAdmin',
                    IsActive: true,
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                },
                {
                    AdminID: 2,
                    Username: 'admin',
                    PasswordHash: 'Admin@123',
                    FullName: 'Administrator',
                    Role: 'SuperAdmin',
                    IsActive: true,
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                }
            ];
            localStorage.setItem(STORAGE_KEYS.ADMINS, JSON.stringify(defaultAdmins));
        }

        // Default Students
        if (!localStorage.getItem(STORAGE_KEYS.STUDENTS)) {
            const defaultStudents = [
                {
                    StudentID: 1,
                    StudentNumber: 'GC2025001',
                    FullName: 'Ahmed Al-Rashid',
                    Email: 'ahmed@student.gulfcollege.edu.om',
                    PasswordHash: 'password123',
                    IsActive: true,
                    Department: 'Computer Science',
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                },
                {
                    StudentID: 2,
                    StudentNumber: 'GC2025002',
                    FullName: 'Fatima Al-Balushi',
                    Email: 'fatima@student.gulfcollege.edu.om',
                    PasswordHash: 'password123',
                    IsActive: true,
                    Department: 'Business Administration',
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                },
                {
                    StudentID: 3,
                    StudentNumber: 'GC2025003',
                    FullName: 'Mohammed Al-Habsi',
                    Email: 'mohammed@student.gulfcollege.edu.om',
                    PasswordHash: 'password123',
                    IsActive: true,
                    Department: 'Engineering',
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                },
                {
                    StudentID: 4,
                    StudentNumber: 'GC2025004',
                    FullName: 'Sara Al-Lawati',
                    Email: 'sara@student.gulfcollege.edu.om',
                    PasswordHash: 'password123',
                    IsActive: true,
                    Department: 'Information Technology',
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                },
                {
                    StudentID: 5,
                    StudentNumber: 'GC2025005',
                    FullName: 'Omar Al-Kindi',
                    Email: 'omar@student.gulfcollege.edu.om',
                    PasswordHash: 'password123',
                    IsActive: true,
                    Department: 'Computer Science',
                    CreatedDate: new Date().toISOString(),
                    LastLoginDate: null
                }
            ];
            localStorage.setItem(STORAGE_KEYS.STUDENTS, JSON.stringify(defaultStudents));
        }

        // Default Elections
        if (!localStorage.getItem(STORAGE_KEYS.ELECTIONS)) {
            const now = new Date();
            const defaultElections = [
                {
                    ElectionID: 1,
                    Title: 'Student Council President 2025',
                    Description: 'Vote for your next Student Council President who will represent student interests and lead various initiatives throughout the academic year.',
                    StartDateTime: new Date(now.getTime() - 2 * 24 * 60 * 60 * 1000).toISOString(), // 2 days ago
                    EndDateTime: new Date(now.getTime() + 5 * 24 * 60 * 60 * 1000).toISOString(), // 5 days from now
                    IsActive: true,
                    IsArchived: false,
                    CreatedDate: new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000).toISOString(),
                    CreatedByAdminID: 1
                },
                {
                    ElectionID: 2,
                    Title: 'Computer Science Club Leader',
                    Description: 'Elect the new leader for the Computer Science Club who will organize tech events, coding competitions, and workshops.',
                    StartDateTime: new Date(now.getTime() - 1 * 24 * 60 * 60 * 1000).toISOString(), // 1 day ago
                    EndDateTime: new Date(now.getTime() + 6 * 24 * 60 * 60 * 1000).toISOString(), // 6 days from now
                    IsActive: true,
                    IsArchived: false,
                    CreatedDate: new Date(now.getTime() - 5 * 24 * 60 * 60 * 1000).toISOString(),
                    CreatedByAdminID: 1
                },
                {
                    ElectionID: 3,
                    Title: 'Sports Committee Head',
                    Description: 'Choose your Sports Committee Head who will organize inter-college tournaments, sports day events, and fitness activities.',
                    StartDateTime: new Date(now.getTime() + 3 * 24 * 60 * 60 * 1000).toISOString(), // 3 days from now
                    EndDateTime: new Date(now.getTime() + 10 * 24 * 60 * 60 * 1000).toISOString(), // 10 days from now
                    IsActive: true,
                    IsArchived: false,
                    CreatedDate: new Date(now.getTime() - 2 * 24 * 60 * 60 * 1000).toISOString(),
                    CreatedByAdminID: 1
                }
            ];
            localStorage.setItem(STORAGE_KEYS.ELECTIONS, JSON.stringify(defaultElections));
        }

        // Default Candidates
        if (!localStorage.getItem(STORAGE_KEYS.CANDIDATES)) {
            const defaultCandidates = [
                // Election 1 - Student Council President
                {
                    CandidateID: 1,
                    ElectionID: 1,
                    FullName: 'Khalid Al-Suleimani',
                    Position: 'Presidential Candidate',
                    PhotoPath: null,
                    Description: 'Experienced student leader with 2 years in student government. Promises better campus facilities and more student events.',
                    DisplayOrder: 1,
                    CreatedDate: new Date().toISOString()
                },
                {
                    CandidateID: 2,
                    ElectionID: 1,
                    FullName: 'Maryam Al-Zadjali',
                    Position: 'Presidential Candidate',
                    PhotoPath: null,
                    Description: 'Passionate about student welfare and academic excellence. Plans to introduce mentorship programs and career fairs.',
                    DisplayOrder: 2,
                    CreatedDate: new Date().toISOString()
                },
                {
                    CandidateID: 3,
                    ElectionID: 1,
                    FullName: 'Yusuf Al-Harthi',
                    Position: 'Presidential Candidate',
                    PhotoPath: null,
                    Description: 'Tech enthusiast aiming to digitize student services and create an innovative campus environment.',
                    DisplayOrder: 3,
                    CreatedDate: new Date().toISOString()
                },
                // Election 2 - CS Club Leader
                {
                    CandidateID: 4,
                    ElectionID: 2,
                    FullName: 'Aisha Al-Maamari',
                    Position: 'Club Leader Candidate',
                    PhotoPath: null,
                    Description: 'Full-stack developer with experience in organizing hackathons. Plans to host monthly coding challenges.',
                    DisplayOrder: 1,
                    CreatedDate: new Date().toISOString()
                },
                {
                    CandidateID: 5,
                    ElectionID: 2,
                    FullName: 'Rashid Al-Busaidi',
                    Position: 'Club Leader Candidate',
                    PhotoPath: null,
                    Description: 'AI/ML enthusiast who wants to bring cutting-edge workshops and industry partnerships.',
                    DisplayOrder: 2,
                    CreatedDate: new Date().toISOString()
                },
                // Election 3 - Sports Committee
                {
                    CandidateID: 6,
                    ElectionID: 3,
                    FullName: 'Hassan Al-Jahwari',
                    Position: 'Sports Head Candidate',
                    PhotoPath: null,
                    Description: 'Former football team captain with extensive sports management experience.',
                    DisplayOrder: 1,
                    CreatedDate: new Date().toISOString()
                },
                {
                    CandidateID: 7,
                    ElectionID: 3,
                    FullName: 'Layla Al-Riyami',
                    Position: 'Sports Head Candidate',
                    PhotoPath: null,
                    Description: 'Advocate for diverse sports activities and inclusive fitness programs for all students.',
                    DisplayOrder: 2,
                    CreatedDate: new Date().toISOString()
                }
            ];
            localStorage.setItem(STORAGE_KEYS.CANDIDATES, JSON.stringify(defaultCandidates));
        }

        // Default Votes
        if (!localStorage.getItem(STORAGE_KEYS.VOTES)) {
            const defaultVotes = [
                // Some pre-existing votes for realistic data
                {
                    VoteID: 1,
                    ElectionID: 1,
                    StudentID: 2, // Fatima voted for Khalid in Election 1
                    CandidateID: 1,
                    TimeStamp: new Date(Date.now() - 1 * 24 * 60 * 60 * 1000).toISOString(),
                    DeviceType: 'Desktop'
                },
                {
                    VoteID: 2,
                    ElectionID: 1,
                    StudentID: 3, // Mohammed voted for Maryam in Election 1
                    CandidateID: 2,
                    TimeStamp: new Date(Date.now() - 12 * 60 * 60 * 1000).toISOString(),
                    DeviceType: 'Mobile'
                },
                {
                    VoteID: 3,
                    ElectionID: 2,
                    StudentID: 5, // Omar voted for Aisha in Election 2
                    CandidateID: 4,
                    TimeStamp: new Date(Date.now() - 6 * 60 * 60 * 1000).toISOString(),
                    DeviceType: 'Desktop'
                }
            ];
            localStorage.setItem(STORAGE_KEYS.VOTES, JSON.stringify(defaultVotes));
        }

        // Audit Logs
        if (!localStorage.getItem(STORAGE_KEYS.AUDIT_LOGS)) {
            localStorage.setItem(STORAGE_KEYS.AUDIT_LOGS, JSON.stringify([]));
        }
    }

    // ============================================
    // DATA ACCESS FUNCTIONS
    // ============================================

    function getAdmins() {
        return JSON.parse(localStorage.getItem(STORAGE_KEYS.ADMINS) || '[]');
    }

    function getStudents() {
        return JSON.parse(localStorage.getItem(STORAGE_KEYS.STUDENTS) || '[]');
    }

    function getElections() {
        return JSON.parse(localStorage.getItem(STORAGE_KEYS.ELECTIONS) || '[]');
    }

    function getCandidates() {
        return JSON.parse(localStorage.getItem(STORAGE_KEYS.CANDIDATES) || '[]');
    }

    function getVotes() {
        return JSON.parse(localStorage.getItem(STORAGE_KEYS.VOTES) || '[]');
    }

    function getSession() {
        return JSON.parse(localStorage.getItem(STORAGE_KEYS.SESSION) || 'null');
    }

    function setSession(session) {
        if (session) {
            localStorage.setItem(STORAGE_KEYS.SESSION, JSON.stringify(session));
        } else {
            localStorage.removeItem(STORAGE_KEYS.SESSION);
        }
    }

    function saveAdmins(admins) {
        localStorage.setItem(STORAGE_KEYS.ADMINS, JSON.stringify(admins));
    }

    function saveStudents(students) {
        localStorage.setItem(STORAGE_KEYS.STUDENTS, JSON.stringify(students));
    }

    function saveElections(elections) {
        localStorage.setItem(STORAGE_KEYS.ELECTIONS, JSON.stringify(elections));
    }

    function saveCandidates(candidates) {
        localStorage.setItem(STORAGE_KEYS.CANDIDATES, JSON.stringify(candidates));
    }

    function saveVotes(votes) {
        localStorage.setItem(STORAGE_KEYS.VOTES, JSON.stringify(votes));
    }

    function addAuditLog(adminId, action, entityType, entityId, details) {
        const logs = JSON.parse(localStorage.getItem(STORAGE_KEYS.AUDIT_LOGS) || '[]');
        logs.push({
            AuditLogID: logs.length + 1,
            AdminID: adminId,
            Action: action,
            EntityType: entityType,
            EntityID: entityId,
            Details: details,
            IPAddress: '127.0.0.1',
            CreatedDate: new Date().toISOString()
        });
        localStorage.setItem(STORAGE_KEYS.AUDIT_LOGS, JSON.stringify(logs));
    }

    // ============================================
    // UTILITY FUNCTIONS
    // ============================================

    function getElectionStatus(election) {
        // Simplified status: Only Active or Inactive based on IsActive flag
        return election.IsActive ? 'Active' : 'Inactive';
    }

    function isElectionOpen(election) {
        // Election is open for voting only if IsActive is true
        return election.IsActive === true;
    }

    function detectDeviceType() {
        const ua = navigator.userAgent;
        if (/Mobile|Android|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(ua)) {
            return 'Mobile';
        }
        return 'Desktop';
    }

    function showAlert(message, type = 'success') {
        // Remove existing alerts
        const existingAlerts = document.querySelectorAll('.mock-alert');
        existingAlerts.forEach(a => a.remove());

        const alertDiv = document.createElement('div');
        alertDiv.className = `alert alert-${type} alert-dismissible fade show mock-alert shadow-lg`;
        alertDiv.style.cssText = 'position: fixed; top: 20px; left: 50%; transform: translateX(-50%); z-index: 9999; min-width: 300px; animation: slideDown 0.3s ease;';
        alertDiv.innerHTML = `
            <i class="bi bi-${type === 'success' ? 'check-circle-fill' : type === 'danger' ? 'exclamation-triangle-fill' : 'info-circle-fill'} me-2"></i>
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        `;
        document.body.appendChild(alertDiv);

        // Auto remove after 5 seconds
        setTimeout(() => {
            alertDiv.remove();
        }, 5000);
    }

    // ============================================
    // AUTHENTICATION FUNCTIONS
    // ============================================

    function authenticateAdmin(username, password) {
        const admins = getAdmins();
        const admin = admins.find(a => 
            a.Username.toLowerCase() === username.toLowerCase() && 
            a.PasswordHash === password &&
            a.IsActive
        );

        if (admin) {
            // Update last login
            admin.LastLoginDate = new Date().toISOString();
            saveAdmins(admins);
            
            // Set session
            setSession({
                type: 'Admin',
                AdminID: admin.AdminID,
                AdminFullName: admin.FullName,
                AdminRole: admin.Role
            });

            addAuditLog(admin.AdminID, 'Login', 'Admin', admin.AdminID, 'Admin logged in successfully');
            return { success: true, admin: admin };
        }

        // Simulate different error scenarios for realism
        const adminExists = admins.find(a => a.Username.toLowerCase() === username.toLowerCase());
        if (adminExists && !adminExists.IsActive) {
            return { success: false, message: 'This admin account has been deactivated. Please contact the system administrator.' };
        }
        if (adminExists) {
            return { success: false, message: 'Invalid password. Please try again.' };
        }
        return { success: false, message: 'Admin account not found. Please check your username.' };
    }

    function authenticateStudent(loginIdentifier, password) {
        const students = getStudents();
        const student = students.find(s => 
            (s.StudentNumber.toLowerCase() === loginIdentifier.toLowerCase() || 
             s.Email.toLowerCase() === loginIdentifier.toLowerCase()) &&
            s.PasswordHash === password &&
            s.IsActive
        );

        if (student) {
            // Update last login
            student.LastLoginDate = new Date().toISOString();
            saveStudents(students);
            
            // Set session
            setSession({
                type: 'Student',
                StudentID: student.StudentID,
                StudentName: student.FullName,
                StudentNumber: student.StudentNumber
            });

            return { success: true, student: student };
        }

        // Simulate different error scenarios
        const studentExists = students.find(s => 
            s.StudentNumber.toLowerCase() === loginIdentifier.toLowerCase() || 
            s.Email.toLowerCase() === loginIdentifier.toLowerCase()
        );
        if (studentExists && !studentExists.IsActive) {
            return { success: false, message: 'Your account has been deactivated. Please contact administration.' };
        }
        if (studentExists) {
            return { success: false, message: 'Invalid password. Please try again.' };
        }
        return { success: false, message: 'Student account not found. Please check your student number or email.' };
    }

    function registerStudent(data) {
        const students = getStudents();
        
        // Check if student number already exists
        if (students.find(s => s.StudentNumber.toLowerCase() === data.StudentNumber.toLowerCase())) {
            return { success: false, message: 'Student number already registered.' };
        }
        
        // Check if email already exists
        if (students.find(s => s.Email.toLowerCase() === data.Email.toLowerCase())) {
            return { success: false, message: 'Email address already registered.' };
        }

        const newStudent = {
            StudentID: students.length > 0 ? Math.max(...students.map(s => s.StudentID)) + 1 : 1,
            StudentNumber: data.StudentNumber,
            FullName: data.FullName,
            Email: data.Email,
            PasswordHash: data.Password,
            IsActive: true,
            Department: data.Department,
            CreatedDate: new Date().toISOString(),
            LastLoginDate: null
        };

        students.push(newStudent);
        saveStudents(students);

        return { success: true, message: 'Registration successful! You can now log in.' };
    }

    function logout() {
        setSession(null);
    }

    // ============================================
    // ELECTION FUNCTIONS
    // ============================================

    function createElection(data) {
        const elections = getElections();
        const session = getSession();
        
        const newElection = {
            ElectionID: elections.length > 0 ? Math.max(...elections.map(e => e.ElectionID)) + 1 : 1,
            Title: data.Title,
            Description: data.Description || '',
            StartDateTime: data.StartDateTime,
            EndDateTime: data.EndDateTime,
            IsActive: data.IsActive !== undefined ? data.IsActive : true,
            IsArchived: false,
            CreatedDate: new Date().toISOString(),
            CreatedByAdminID: session ? session.AdminID : 1
        };

        elections.push(newElection);
        saveElections(elections);

        if (session) {
            addAuditLog(session.AdminID, 'Create', 'Election', newElection.ElectionID, `Created election: ${data.Title}`);
        }

        return { success: true, message: 'Election created successfully!', election: newElection };
    }

    function updateElection(id, data) {
        const elections = getElections();
        const session = getSession();
        const index = elections.findIndex(e => e.ElectionID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Election not found.' };
        }

        elections[index] = {
            ...elections[index],
            Title: data.Title,
            Description: data.Description || '',
            StartDateTime: data.StartDateTime,
            EndDateTime: data.EndDateTime,
            IsActive: data.IsActive !== undefined ? data.IsActive : elections[index].IsActive
        };

        saveElections(elections);

        if (session) {
            addAuditLog(session.AdminID, 'Update', 'Election', id, `Updated election: ${data.Title}`);
        }

        return { success: true, message: 'Election updated successfully!' };
    }

    function toggleElectionStatus(id) {
        const elections = getElections();
        const session = getSession();
        const index = elections.findIndex(e => e.ElectionID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Election not found.' };
        }

        elections[index].IsActive = !elections[index].IsActive;
        saveElections(elections);

        const status = elections[index].IsActive ? 'activated' : 'deactivated';
        
        if (session) {
            addAuditLog(session.AdminID, 'Toggle', 'Election', id, `${status} election: ${elections[index].Title}`);
        }

        return { success: true, message: `Election ${status} successfully!` };
    }

    function deleteElection(id) {
        const elections = getElections();
        const votes = getVotes();
        const candidates = getCandidates();
        const session = getSession();
        
        // Check if election has votes
        if (votes.some(v => v.ElectionID === parseInt(id))) {
            return { success: false, message: 'Cannot delete election with existing votes.' };
        }

        const election = elections.find(e => e.ElectionID === parseInt(id));
        const index = elections.findIndex(e => e.ElectionID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Election not found.' };
        }

        // Delete related candidates
        const filteredCandidates = candidates.filter(c => c.ElectionID !== parseInt(id));
        saveCandidates(filteredCandidates);

        // Delete election
        elections.splice(index, 1);
        saveElections(elections);

        if (session) {
            addAuditLog(session.AdminID, 'Delete', 'Election', id, `Deleted election: ${election.Title}`);
        }

        return { success: true, message: 'Election deleted successfully!' };
    }

    // ============================================
    // CANDIDATE FUNCTIONS
    // ============================================

    function createCandidate(data) {
        const candidates = getCandidates();
        const session = getSession();
        
        const newCandidate = {
            CandidateID: candidates.length > 0 ? Math.max(...candidates.map(c => c.CandidateID)) + 1 : 1,
            ElectionID: parseInt(data.ElectionID),
            FullName: data.FullName,
            Position: data.Position,
            PhotoPath: data.PhotoPath || null,
            Description: data.Description || '',
            DisplayOrder: parseInt(data.DisplayOrder) || 0,
            CreatedDate: new Date().toISOString()
        };

        candidates.push(newCandidate);
        saveCandidates(candidates);

        if (session) {
            addAuditLog(session.AdminID, 'Create', 'Candidate', newCandidate.CandidateID, `Added candidate: ${data.FullName}`);
        }

        return { success: true, message: 'Candidate added successfully!', candidate: newCandidate };
    }

    function updateCandidate(id, data) {
        const candidates = getCandidates();
        const session = getSession();
        const index = candidates.findIndex(c => c.CandidateID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Candidate not found.' };
        }

        candidates[index] = {
            ...candidates[index],
            FullName: data.FullName,
            Position: data.Position,
            Description: data.Description || '',
            DisplayOrder: parseInt(data.DisplayOrder) || 0,
            PhotoPath: data.PhotoPath || candidates[index].PhotoPath
        };

        saveCandidates(candidates);

        if (session) {
            addAuditLog(session.AdminID, 'Update', 'Candidate', id, `Updated candidate: ${data.FullName}`);
        }

        return { success: true, message: 'Candidate updated successfully!' };
    }

    function deleteCandidate(id) {
        const candidates = getCandidates();
        const votes = getVotes();
        const session = getSession();
        
        // Check if candidate has votes
        if (votes.some(v => v.CandidateID === parseInt(id))) {
            return { success: false, message: 'Cannot delete candidate with existing votes.' };
        }

        const candidate = candidates.find(c => c.CandidateID === parseInt(id));
        const index = candidates.findIndex(c => c.CandidateID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Candidate not found.' };
        }

        candidates.splice(index, 1);
        saveCandidates(candidates);

        if (session) {
            addAuditLog(session.AdminID, 'Delete', 'Candidate', id, `Deleted candidate: ${candidate.FullName}`);
        }

        return { success: true, message: 'Candidate deleted successfully!' };
    }

    // ============================================
    // VOTING FUNCTIONS
    // ============================================

    function castVote(electionId, candidateId) {
        const session = getSession();
        if (!session || session.type !== 'Student') {
            return { success: false, message: 'You must be logged in to vote.' };
        }

        const elections = getElections();
        const candidates = getCandidates();
        const votes = getVotes();

        const election = elections.find(e => e.ElectionID === parseInt(electionId));
        if (!election) {
            return { success: false, message: 'Election not found.' };
        }

        if (!isElectionOpen(election)) {
            return { success: false, message: 'This election is not currently open for voting.' };
        }

        const candidate = candidates.find(c => c.CandidateID === parseInt(candidateId) && c.ElectionID === parseInt(electionId));
        if (!candidate) {
            return { success: false, message: 'Invalid candidate selection.' };
        }

        // Check if already voted
        if (votes.some(v => v.StudentID === session.StudentID && v.ElectionID === parseInt(electionId))) {
            return { success: false, message: 'You have already voted in this election.' };
        }

        const newVote = {
            VoteID: votes.length > 0 ? Math.max(...votes.map(v => v.VoteID)) + 1 : 1,
            ElectionID: parseInt(electionId),
            StudentID: session.StudentID,
            CandidateID: parseInt(candidateId),
            TimeStamp: new Date().toISOString(),
            DeviceType: detectDeviceType()
        };

        votes.push(newVote);
        saveVotes(votes);

        return { 
            success: true, 
            message: 'Your vote has been recorded successfully!',
            vote: newVote,
            candidate: candidate,
            election: election
        };
    }

    function hasStudentVoted(electionId) {
        const session = getSession();
        if (!session || session.type !== 'Student') return false;
        
        const votes = getVotes();
        return votes.some(v => v.StudentID === session.StudentID && v.ElectionID === parseInt(electionId));
    }

    // ============================================
    // STUDENT MANAGEMENT FUNCTIONS
    // ============================================

    function toggleStudentStatus(id) {
        const students = getStudents();
        const session = getSession();
        const index = students.findIndex(s => s.StudentID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Student not found.' };
        }

        students[index].IsActive = !students[index].IsActive;
        saveStudents(students);

        const status = students[index].IsActive ? 'activated' : 'deactivated';
        
        if (session) {
            addAuditLog(session.AdminID, 'Toggle', 'Student', id, `${status} student: ${students[index].FullName}`);
        }

        return { success: true, message: `Student account ${status} successfully.` };
    }

    function resetStudentPassword(id) {
        const students = getStudents();
        const session = getSession();
        const index = students.findIndex(s => s.StudentID === parseInt(id));
        
        if (index === -1) {
            return { success: false, message: 'Student not found.' };
        }

        const tempPassword = Math.random().toString(36).substring(2, 10);
        students[index].PasswordHash = tempPassword;
        saveStudents(students);

        if (session) {
            addAuditLog(session.AdminID, 'Reset Password', 'Student', id, `Reset password for student: ${students[index].FullName}`);
        }

        return { success: true, message: `Password reset successfully. Temporary password: ${tempPassword}` };
    }

    // ============================================
    // DASHBOARD DATA FUNCTIONS
    // ============================================

    function getAdminDashboardData() {
        const elections = getElections();
        const students = getStudents();
        const votes = getVotes();

        const now = new Date();
        const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());

        const activeElections = elections.filter(e => getElectionStatus(e) === 'Active' && e.IsActive);
        const votesToday = votes.filter(v => new Date(v.TimeStamp) >= today);
        const mobileVotes = votes.filter(v => v.DeviceType === 'Mobile').length;
        const desktopVotes = votes.filter(v => v.DeviceType === 'Desktop').length;

        const recentElections = elections.map(e => {
            const electionVotes = votes.filter(v => v.ElectionID === e.ElectionID);
            return {
                ElectionID: e.ElectionID,
                Title: e.Title,
                Status: getElectionStatus(e),
                TotalVotes: electionVotes.length,
                StartDateTime: e.StartDateTime,
                EndDateTime: e.EndDateTime
            };
        }).sort((a, b) => b.ElectionID - a.ElectionID).slice(0, 5);

        return {
            TotalElections: elections.length,
            ActiveElections: activeElections.length,
            TotalStudents: students.filter(s => s.IsActive).length,
            TotalVotesOverall: votes.length,
            TotalVotesToday: votesToday.length,
            MobileVotes: mobileVotes,
            DesktopVotes: desktopVotes,
            RecentElections: recentElections
        };
    }

    function getStudentDashboardData() {
        const session = getSession();
        if (!session || session.type !== 'Student') return [];

        const elections = getElections();
        const votes = getVotes();
        const candidates = getCandidates();

        // Only return elections that have IsActive = true
        // This makes the status purely based on admin toggle, not dates
        return elections.filter(e => e.IsActive === true).map(e => {
            const hasVoted = votes.some(v => v.StudentID === session.StudentID && v.ElectionID === e.ElectionID);

            return {
                ElectionID: e.ElectionID,
                Title: e.Title,
                Description: e.Description,
                StartDateTime: e.StartDateTime,
                EndDateTime: e.EndDateTime,
                IsActive: true, // Always true since we only return active elections
                HasVoted: hasVoted
            };
        });
    }

    function getElectionResults(electionId) {
        const elections = getElections();
        const candidates = getCandidates();
        const votes = getVotes();
        const students = getStudents();

        const election = elections.find(e => e.ElectionID === parseInt(electionId));
        if (!election) return null;

        const electionCandidates = candidates.filter(c => c.ElectionID === parseInt(electionId));
        const electionVotes = votes.filter(v => v.ElectionID === parseInt(electionId));

        const candidateResults = electionCandidates.map(c => {
            const candidateVotes = electionVotes.filter(v => v.CandidateID === c.CandidateID);
            return {
                CandidateID: c.CandidateID,
                FullName: c.FullName,
                Position: c.Position,
                VoteCount: candidateVotes.length,
                Percentage: electionVotes.length > 0 ? ((candidateVotes.length / electionVotes.length) * 100).toFixed(1) : 0
            };
        }).sort((a, b) => b.VoteCount - a.VoteCount);

        return {
            Election: election,
            TotalVotes: electionVotes.length,
            TotalEligibleVoters: students.filter(s => s.IsActive).length,
            Turnout: students.filter(s => s.IsActive).length > 0 ? 
                ((electionVotes.length / students.filter(s => s.IsActive).length) * 100).toFixed(1) : 0,
            Candidates: candidateResults,
            Status: getElectionStatus(election)
        };
    }

    // ============================================
    // FORM INTERCEPTOR
    // ============================================

    function interceptForms() {
        document.addEventListener('submit', function(e) {
            const form = e.target;
            const action = form.getAttribute('action') || '';
            const formData = new FormData(form);
            const data = {};
            formData.forEach((value, key) => {
                if (!key.startsWith('__')) { // Skip anti-forgery tokens
                    data[key] = value;
                }
            });

            // Admin Login
            if (action.includes('Admin/Login') || (form.closest('.card-header')?.textContent.includes('Admin Login'))) {
                e.preventDefault();
                const result = authenticateAdmin(data.Username, data.Password);
                if (result.success) {
                    showAlert('Welcome, ' + result.admin.FullName + '!', 'success');
                    setTimeout(() => window.location.href = '/Admin/Dashboard', 1000);
                } else {
                    showAlert(result.message, 'danger');
                    // Re-enable submit button
                    const btn = form.querySelector('button[type="submit"]');
                    if (btn) {
                        btn.innerHTML = '<i class="bi bi-box-arrow-in-right"></i> Login';
                        btn.disabled = false;
                    }
                }
                return;
            }

            // Student Login
            if (action.includes('Account/Login')) {
                e.preventDefault();
                const result = authenticateStudent(data.LoginIdentifier, data.Password);
                if (result.success) {
                    showAlert('Welcome back, ' + result.student.FullName + '!', 'success');
                    setTimeout(() => window.location.href = '/Student/Dashboard', 1000);
                } else {
                    showAlert(result.message, 'danger');
                    const btn = form.querySelector('button[type="submit"]');
                    if (btn) {
                        btn.innerHTML = '<i class="bi bi-box-arrow-in-right me-2"></i> Sign In';
                        btn.disabled = false;
                    }
                }
                return;
            }

            // Student Registration
            if (action.includes('Account/Register')) {
                e.preventDefault();
                if (data.Password !== data.ConfirmPassword) {
                    showAlert('Passwords do not match!', 'danger');
                    return;
                }
                const result = registerStudent(data);
                if (result.success) {
                    showAlert(result.message, 'success');
                    setTimeout(() => window.location.href = '/Account/Login', 1500);
                } else {
                    showAlert(result.message, 'danger');
                    const btn = form.querySelector('button[type="submit"]');
                    if (btn) {
                        btn.innerHTML = '<i class="bi bi-check-circle me-2"></i> Create Account';
                        btn.disabled = false;
                    }
                }
                return;
            }

            // Create Election
            if (action.includes('Admin/CreateElection')) {
                e.preventDefault();
                const result = createElection(data);
                if (result.success) {
                    showAlert(result.message, 'success');
                    setTimeout(() => window.location.href = '/Admin/Elections', 1000);
                } else {
                    showAlert(result.message, 'danger');
                }
                return;
            }

            // Edit Election
            if (action.includes('Admin/EditElection')) {
                e.preventDefault();
                const idMatch = action.match(/\/(\d+)/) || window.location.pathname.match(/\/(\d+)/);
                const id = data.ElectionID || (idMatch ? idMatch[1] : null);
                if (id) {
                    const result = updateElection(id, data);
                    if (result.success) {
                        showAlert(result.message, 'success');
                        setTimeout(() => window.location.href = '/Admin/Elections', 1000);
                    } else {
                        showAlert(result.message, 'danger');
                    }
                }
                return;
            }

            // Toggle Election Status
            if (action.includes('ToggleElectionStatus')) {
                e.preventDefault();
                const idMatch = action.match(/\/(\d+)/);
                if (idMatch) {
                    const result = toggleElectionStatus(idMatch[1]);
                    showAlert(result.message, result.success ? 'success' : 'danger');
                    setTimeout(() => location.reload(), 1000);
                }
                return;
            }

            // Delete Election
            if (action.includes('DeleteElection')) {
                e.preventDefault();
                const idMatch = action.match(/\/(\d+)/);
                if (idMatch) {
                    const result = deleteElection(idMatch[1]);
                    showAlert(result.message, result.success ? 'success' : 'danger');
                    if (result.success) {
                        setTimeout(() => location.reload(), 1000);
                    }
                }
                return;
            }

            // Create Candidate
            if (action.includes('Admin/CreateCandidate')) {
                e.preventDefault();
                const result = createCandidate(data);
                if (result.success) {
                    showAlert(result.message, 'success');
                    setTimeout(() => window.location.href = '/Admin/Candidates?electionId=' + data.ElectionID, 1000);
                } else {
                    showAlert(result.message, 'danger');
                }
                return;
            }

            // Edit Candidate
            if (action.includes('Admin/EditCandidate')) {
                e.preventDefault();
                const id = data.CandidateID;
                if (id) {
                    const result = updateCandidate(id, data);
                    if (result.success) {
                        showAlert(result.message, 'success');
                        setTimeout(() => window.location.href = '/Admin/Candidates?electionId=' + data.ElectionID, 1000);
                    } else {
                        showAlert(result.message, 'danger');
                    }
                }
                return;
            }

            // Delete Candidate
            if (action.includes('DeleteCandidate')) {
                e.preventDefault();
                const idMatch = action.match(/\/(\d+)/);
                if (idMatch) {
                    const result = deleteCandidate(idMatch[1]);
                    showAlert(result.message, result.success ? 'success' : 'danger');
                    if (result.success) {
                        setTimeout(() => location.reload(), 1000);
                    }
                }
                return;
            }

            // Cast Vote
            if (action.includes('Student/Vote') && data.selectedCandidateId) {
                e.preventDefault();
                const result = castVote(data.electionId, data.selectedCandidateId);
                if (result.success) {
                    showAlert(result.message, 'success');
                    // Show confirmation page content
                    setTimeout(() => {
                        window.location.href = '/Student/Dashboard';
                    }, 2000);
                } else {
                    showAlert(result.message, 'danger');
                }
                return;
            }

            // Toggle Student Status
            if (action.includes('ToggleStudentStatus')) {
                e.preventDefault();
                const idMatch = action.match(/\/(\d+)/);
                if (idMatch) {
                    const result = toggleStudentStatus(idMatch[1]);
                    showAlert(result.message, result.success ? 'success' : 'danger');
                    setTimeout(() => location.reload(), 1000);
                }
                return;
            }

            // Reset Student Password
            if (action.includes('ResetStudentPassword')) {
                e.preventDefault();
                const idMatch = action.match(/\/(\d+)/);
                if (idMatch) {
                    const result = resetStudentPassword(idMatch[1]);
                    showAlert(result.message, result.success ? 'success' : 'danger');
                }
                return;
            }

            // Logout
            if (action.includes('Logout')) {
                e.preventDefault();
                logout();
                showAlert('You have been logged out successfully.', 'success');
                setTimeout(() => window.location.href = '/', 1000);
                return;
            }
        });
    }

    // ============================================
    // SESSION CHECK AND PAGE INITIALIZATION
    // ============================================

    function initializeSession() {
        const session = getSession();
        
        // Update session-dependent UI elements
        if (session) {
            // Set session data in sessionStorage for the server-side to read
            sessionStorage.setItem('UserType', session.type);
            
            if (session.type === 'Admin') {
                sessionStorage.setItem('AdminID', session.AdminID);
                sessionStorage.setItem('AdminFullName', session.AdminFullName);
                sessionStorage.setItem('AdminRole', session.AdminRole);
            } else if (session.type === 'Student') {
                sessionStorage.setItem('StudentID', session.StudentID);
                sessionStorage.setItem('StudentName', session.StudentName);
                sessionStorage.setItem('StudentNumber', session.StudentNumber);
            }
        }
    }

    // ============================================
    // EXPOSE API
    // ============================================

    window.MockBackend = {
        // Auth
        authenticateAdmin,
        authenticateStudent,
        registerStudent,
        logout,
        getSession,
        
        // Data
        getAdmins,
        getStudents,
        getElections,
        getCandidates,
        getVotes,
        
        // Elections
        createElection,
        updateElection,
        toggleElectionStatus,
        deleteElection,
        getElectionStatus,
        isElectionOpen,
        
        // Candidates
        createCandidate,
        updateCandidate,
        deleteCandidate,
        
        // Voting
        castVote,
        hasStudentVoted,
        
        // Students
        toggleStudentStatus,
        resetStudentPassword,
        
        // Dashboard
        getAdminDashboardData,
        getStudentDashboardData,
        getElectionResults,
        
        // Utils
        showAlert,
        
        // Initialize
        init: function() {
            initializeData();
            initializeSession();
            interceptForms();
            console.log('✅ Mock Backend initialized successfully');
            console.log('📊 Demo Credentials:');
            console.log('   Admin: marwaadmin / MarwaAdmin@2025!');
            console.log('   Admin: admin / Admin@123');
            console.log('   Student: GC2025001 / password123');
            console.log('   Student: fatima@student.gulfcollege.edu.om / password123');
        }
    };

    // Auto-initialize on DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => MockBackend.init());
    } else {
        MockBackend.init();
    }

})();

