/**
 * Smart Voting System - Page Renderer
 * This script dynamically populates pages with data from the mock backend.
 * It runs after the page loads and updates the content based on mock data.
 */

(function() {
    'use strict';

    // Wait for MockBackend to be available
    function waitForMockBackend(callback, maxAttempts = 50) {
        let attempts = 0;
        const check = () => {
            if (window.MockBackend) {
                callback();
            } else if (attempts < maxAttempts) {
                attempts++;
                setTimeout(check, 100);
            }
        };
        check();
    }

    function init() {
        const path = window.location.pathname.toLowerCase();
        
        // Determine which page we're on and render accordingly
        if (path.includes('/admin/dashboard')) {
            renderAdminDashboard();
        } else if (path.includes('/admin/elections') && !path.includes('create') && !path.includes('edit')) {
            renderElectionsPage();
        } else if (path.includes('/admin/candidates')) {
            renderCandidatesPage();
        } else if (path.includes('/admin/students')) {
            renderStudentsPage();
        } else if (path.includes('/admin/results')) {
            renderResultsPage();
        } else if (path.includes('/admin/auditlogs')) {
            renderAuditLogsPage();
        } else if (path.includes('/student/dashboard')) {
            renderStudentDashboard();
        } else if (path.includes('/student/vote')) {
            renderVotePage();
        } else if (path.includes('/student/profile')) {
            renderProfilePage();
        } else if (path.includes('/student/participationhistory')) {
            renderParticipationHistoryPage();
        }

        // Update session-based UI elements
        updateSessionUI();
    }

    // ============================================
    // SESSION UI UPDATES
    // ============================================

    function updateSessionUI() {
        const session = MockBackend.getSession();
        
        if (session) {
            // Update navbar user name
            if (session.type === 'Student') {
                const studentNameElements = document.querySelectorAll('[id*="studentDropdown"], .nav-link.dropdown-toggle');
                studentNameElements.forEach(el => {
                    if (el.textContent.includes('Student')) {
                        el.innerHTML = `<i class="bi bi-person-circle me-1"></i> ${session.StudentName}`;
                    }
                });
            } else if (session.type === 'Admin') {
                // Update admin name in sidebar
                const adminNameElements = document.querySelectorAll('.user-details-small strong, .admin-user-details strong');
                adminNameElements.forEach(el => {
                    el.textContent = session.AdminFullName;
                });
                
                const initialsElements = document.querySelectorAll('.user-avatar-small, .user-avatar');
                initialsElements.forEach(el => {
                    const initials = session.AdminFullName.split(' ').map(n => n[0]).join('');
                    el.textContent = initials;
                });
            }
        }
    }

    // ============================================
    // ADMIN DASHBOARD
    // ============================================

    function renderAdminDashboard() {
        const data = MockBackend.getAdminDashboardData();
        
        // Update stats cards
        const statsCards = document.querySelectorAll('.stats-card .animate-count, .stats-card h3');
        if (statsCards.length >= 4) {
            statsCards[0].textContent = data.TotalElections;
            statsCards[1].textContent = data.ActiveElections;
            statsCards[2].textContent = data.TotalStudents;
            statsCards[3].textContent = data.TotalVotesOverall;
        }

        // Update recent elections table
        const tableBody = document.querySelector('.modern-table tbody');
        if (tableBody && data.RecentElections.length > 0) {
            tableBody.innerHTML = data.RecentElections.map(election => `
                <tr>
                    <td>
                        <div class="d-flex align-items-center">
                            <div class="table-icon bg-primary">
                                <i class="bi bi-trophy"></i>
                            </div>
                            <div>
                                <strong style="color: #212529;">${election.Title}</strong>
                                <br><small class="text-muted">Election ${election.ElectionID}</small>
                            </div>
                        </div>
                    </td>
                    <td>
                        ${getStatusBadge(election.Status)}
                    </td>
                    <td style="color: #212529;">${formatDate(election.StartDateTime)}</td>
                    <td style="color: #212529;">${formatDate(election.EndDateTime)}</td>
                    <td><span class="badge bg-success">${election.TotalVotes}</span></td>
                    <td>
                        <div class="action-buttons">
                            <a href="/Admin/Results?electionId=${election.ElectionID}" class="btn btn-sm btn-primary" title="View Results">
                                <i class="bi bi-bar-chart"></i>
                            </a>
                            <a href="/Admin/EditElection/${election.ElectionID}" class="btn btn-sm btn-info" title="Edit">
                                <i class="bi bi-pencil"></i>
                            </a>
                        </div>
                    </td>
                </tr>
            `).join('');
        } else if (tableBody) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted py-5">
                        <i class="bi bi-inbox" style="font-size: 3rem; color: #dee2e6;"></i>
                        <p class="mt-3 mb-2" style="color: #6c757d; font-size: 1.1rem;">No elections created yet</p>
                        <p class="mb-3" style="color: #6c757d;">Create your first election to get started!</p>
                        <a href="/Admin/CreateElection" class="btn btn-primary">
                            <i class="bi bi-plus-circle"></i> Create Election
                        </a>
                    </td>
                </tr>
            `;
        }

        // Update charts if Chart.js is available
        setTimeout(() => {
            updateDashboardCharts(data);
        }, 500);
    }

    function updateDashboardCharts(data) {
        // Device Usage Chart
        const deviceCanvas = document.getElementById('deviceUsageChart');
        if (deviceCanvas && window.Chart) {
            const existingChart = Chart.getChart(deviceCanvas);
            if (existingChart) existingChart.destroy();

            if (data.DesktopVotes > 0 || data.MobileVotes > 0) {
                new Chart(deviceCanvas.getContext('2d'), {
                    type: 'doughnut',
                    data: {
                        labels: ['Desktop', 'Mobile'],
                        datasets: [{
                            data: [data.DesktopVotes, data.MobileVotes],
                            backgroundColor: ['#0d6efd', '#28a745'],
                            borderWidth: 3,
                            borderColor: '#fff',
                            hoverOffset: 10
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: true,
                        plugins: {
                            legend: {
                                position: 'bottom',
                                labels: { padding: 15, font: { size: 13, weight: '600' }, color: '#212529' }
                            }
                        }
                    }
                });
            }
        }

        // Votes Per Election Chart
        const votesCanvas = document.getElementById('votesPerElectionChart');
        if (votesCanvas && window.Chart) {
            const existingChart = Chart.getChart(votesCanvas);
            if (existingChart) existingChart.destroy();

            const activeElections = data.RecentElections.filter(e => e.Status === 'Active');
            if (activeElections.length > 0) {
                new Chart(votesCanvas.getContext('2d'), {
                    type: 'bar',
                    data: {
                        labels: activeElections.map(e => e.Title),
                        datasets: [{
                            label: 'Total Votes',
                            data: activeElections.map(e => e.TotalVotes),
                            backgroundColor: 'rgba(13, 110, 253, 0.8)',
                            borderColor: '#0d6efd',
                            borderWidth: 2,
                            borderRadius: 8
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: true,
                        scales: {
                            y: { beginAtZero: true, ticks: { stepSize: 1 } }
                        },
                        plugins: {
                            legend: { display: true, position: 'top' }
                        }
                    }
                });
            }
        }
    }

    // ============================================
    // ELECTIONS PAGE
    // ============================================

    function renderElectionsPage() {
        const elections = MockBackend.getElections();
        const votes = MockBackend.getVotes();
        const candidates = MockBackend.getCandidates();

        // Update stats
        const statsCards = document.querySelectorAll('.stats-card h3');
        if (statsCards.length >= 4) {
            statsCards[0].textContent = elections.length;
            statsCards[1].textContent = elections.filter(e => MockBackend.getElectionStatus(e) === 'Active' && e.IsActive).length;
            statsCards[2].textContent = elections.filter(e => MockBackend.getElectionStatus(e) === 'Upcoming').length;
            statsCards[3].textContent = votes.length;
        }

        // Update badge count in header
        const countBadge = document.querySelector('.page-header .badge');
        if (countBadge) countBadge.textContent = elections.length + ' Total';

        // Update table
        const tableBody = document.querySelector('.modern-table tbody');
        if (tableBody) {
            if (elections.length > 0) {
                tableBody.innerHTML = elections.sort((a, b) => b.ElectionID - a.ElectionID).map(election => {
                    const electionVotes = votes.filter(v => v.ElectionID === election.ElectionID);
                    const electionCandidates = candidates.filter(c => c.ElectionID === election.ElectionID);
                    const status = MockBackend.getElectionStatus(election);
                    
                    return `
                        <tr class="election-row">
                            <td>
                                <div class="election-id-badge" style="background: linear-gradient(135deg, #0d6efd, #0b5ed7); color: white; width: 45px; height: 45px; border-radius: 0.5rem; display: flex; align-items: center; justify-content: center; font-weight: 700;">
                                    #${election.ElectionID}
                                </div>
                            </td>
                            <td>
                                <div class="election-details">
                                    <h6 style="color: #212529 !important; font-weight: 700; margin: 0 0 0.5rem 0;">
                                        <i class="bi bi-trophy-fill text-primary me-2"></i>${election.Title}
                                    </h6>
                                    <p style="color: #6c757d !important; margin: 0; font-size: 0.9rem; line-height: 1.4;">
                                        ${election.Description ? (election.Description.length > 80 ? election.Description.substring(0, 80) + '...' : election.Description) : ''}
                                    </p>
                                </div>
                            </td>
                            <td>
                                <div class="timeline-info">
                                    <div class="mb-2">
                                        <i class="bi bi-calendar-check text-success me-1"></i>
                                        <strong style="color: #212529; font-size: 0.85rem;">Start:</strong>
                                        <span style="color: #6c757d; font-size: 0.85rem;">${formatDate(election.StartDateTime)}</span>
                                        <small style="color: #6c757d;">${formatTime(election.StartDateTime)}</small>
                                    </div>
                                    <div>
                                        <i class="bi bi-calendar-x text-danger me-1"></i>
                                        <strong style="color: #212529; font-size: 0.85rem;">End:</strong>
                                        <span style="color: #6c757d; font-size: 0.85rem;">${formatDate(election.EndDateTime)}</span>
                                        <small style="color: #6c757d;">${formatTime(election.EndDateTime)}</small>
                                    </div>
                                </div>
                            </td>
                            <td style="text-align: center;">
                                ${getStatusBadge(status)}
                                <div class="mt-2">
                                    <i class="bi bi-toggle-${election.IsActive ? 'on text-success' : 'off text-danger'}" style="font-size: 1.5rem;" title="${election.IsActive ? 'Active' : 'Inactive'}"></i>
                                </div>
                            </td>
                            <td style="text-align: center;">
                                <div class="stat-box" style="background: linear-gradient(135deg, #0dcaf0, #0aa2c0); color: white; border-radius: 0.5rem; padding: 0.75rem; display: inline-block; min-width: 80px;">
                                    <div style="font-size: 1.5rem; font-weight: 700; margin-bottom: 0.25rem;">${electionCandidates.length}</div>
                                    <small style="font-size: 0.75rem; opacity: 0.9;">Candidates</small>
                                </div>
                                <div class="mt-2">
                                    <a href="/Admin/Candidates?electionId=${election.ElectionID}" class="btn btn-sm btn-info">
                                        <i class="bi bi-pencil"></i> Manage
                                    </a>
                                </div>
                            </td>
                            <td style="text-align: center;">
                                <div class="stat-box" style="background: linear-gradient(135deg, #0d6efd, #0b5ed7); color: white; border-radius: 0.5rem; padding: 0.75rem; display: inline-block; min-width: 80px;">
                                    <div style="font-size: 1.5rem; font-weight: 700; margin-bottom: 0.25rem;">${electionVotes.length}</div>
                                    <small style="font-size: 0.75rem; opacity: 0.9;">Votes</small>
                                </div>
                            </td>
                            <td style="text-align: center;">
                                <div class="action-buttons-vertical d-flex flex-column gap-2">
                                    <a href="/Admin/EditElection/${election.ElectionID}" class="btn btn-sm btn-primary" title="Edit Election">
                                        <i class="bi bi-pencil-fill"></i> Edit
                                    </a>
                                    <a href="/Admin/Results?electionId=${election.ElectionID}" class="btn btn-sm btn-success" title="View Results">
                                        <i class="bi bi-bar-chart-fill"></i> Results
                                    </a>
                                    <form action="/Admin/ToggleElectionStatus/${election.ElectionID}" method="post" class="m-0">
                                        <input type="hidden" name="__RequestVerificationToken" value="mock">
                                        <button type="submit" class="btn btn-sm btn-warning w-100" title="${election.IsActive ? 'Deactivate' : 'Activate'}">
                                            <i class="bi bi-toggle-${election.IsActive ? 'off' : 'on'}"></i> ${election.IsActive ? 'Deactivate' : 'Activate'}
                                        </button>
                                    </form>
                                    ${electionVotes.length === 0 ? `
                                        <form action="/Admin/DeleteElection/${election.ElectionID}" method="post" class="m-0" onsubmit="return confirm('⚠️ Are you sure you want to delete this election? This action cannot be undone.');">
                                            <input type="hidden" name="__RequestVerificationToken" value="mock">
                                            <button type="submit" class="btn btn-sm btn-danger w-100" title="Delete">
                                                <i class="bi bi-trash-fill"></i> Delete
                                            </button>
                                        </form>
                                    ` : ''}
                                </div>
                            </td>
                        </tr>
                    `;
                }).join('');
            } else {
                // Show empty state - keep existing HTML
            }
        }
    }

    // ============================================
    // CANDIDATES PAGE
    // ============================================

    function renderCandidatesPage() {
        const urlParams = new URLSearchParams(window.location.search);
        const electionId = urlParams.get('electionId');
        
        if (!electionId) return;

        const elections = MockBackend.getElections();
        const candidates = MockBackend.getCandidates().filter(c => c.ElectionID === parseInt(electionId));
        const election = elections.find(e => e.ElectionID === parseInt(electionId));
        const votes = MockBackend.getVotes().filter(v => v.ElectionID === parseInt(electionId));

        // Update election title
        const pageHeader = document.querySelector('.page-header h1, .page-title');
        if (pageHeader && election) {
            pageHeader.innerHTML = `<i class="bi bi-people-fill"></i> Candidates for: ${election.Title}`;
        }

        // Update candidates table/cards
        const tableBody = document.querySelector('table tbody, .candidates-container');
        if (tableBody) {
            if (candidates.length > 0) {
                tableBody.innerHTML = candidates.map(candidate => {
                    const candidateVotes = votes.filter(v => v.CandidateID === candidate.CandidateID).length;
                    return `
                        <tr>
                            <td>
                                <div class="d-flex align-items-center">
                                    <div class="candidate-photo-placeholder rounded-circle bg-secondary d-flex align-items-center justify-content-center me-3" style="width: 50px; height: 50px;">
                                        <i class="bi bi-person-fill text-white" style="font-size: 1.5rem;"></i>
                                    </div>
                                    <div>
                                        <strong>${candidate.FullName}</strong>
                                        <br><small class="text-muted">${candidate.Position}</small>
                                    </div>
                                </div>
                            </td>
                            <td>${candidate.Description || '-'}</td>
                            <td class="text-center"><span class="badge bg-success">${candidateVotes}</span></td>
                            <td>
                                <a href="/Admin/EditCandidate/${candidate.CandidateID}" class="btn btn-sm btn-primary me-1">
                                    <i class="bi bi-pencil"></i>
                                </a>
                                ${candidateVotes === 0 ? `
                                    <form action="/Admin/DeleteCandidate/${candidate.CandidateID}?electionId=${electionId}" method="post" class="d-inline" onsubmit="return confirm('Delete this candidate?');">
                                        <input type="hidden" name="__RequestVerificationToken" value="mock">
                                        <button type="submit" class="btn btn-sm btn-danger">
                                            <i class="bi bi-trash"></i>
                                        </button>
                                    </form>
                                ` : ''}
                            </td>
                        </tr>
                    `;
                }).join('');
            }
        }
    }

    // ============================================
    // STUDENTS PAGE
    // ============================================

    function renderStudentsPage() {
        const students = MockBackend.getStudents();
        const votes = MockBackend.getVotes();

        const tableBody = document.querySelector('table tbody');
        if (tableBody) {
            tableBody.innerHTML = students.map(student => {
                const studentVotes = votes.filter(v => v.StudentID === student.StudentID).length;
                return `
                    <tr>
                        <td><strong>${student.StudentNumber}</strong></td>
                        <td>${student.FullName}</td>
                        <td>${student.Email}</td>
                        <td>${student.Department || '-'}</td>
                        <td class="text-center">
                            <span class="badge ${student.IsActive ? 'bg-success' : 'bg-danger'}">
                                ${student.IsActive ? 'Active' : 'Inactive'}
                            </span>
                        </td>
                        <td class="text-center"><span class="badge bg-primary">${studentVotes}</span></td>
                        <td>${student.LastLoginDate ? formatDateTime(student.LastLoginDate) : 'Never'}</td>
                        <td>
                            <form action="/Admin/ToggleStudentStatus/${student.StudentID}" method="post" class="d-inline">
                                <input type="hidden" name="__RequestVerificationToken" value="mock">
                                <button type="submit" class="btn btn-sm btn-${student.IsActive ? 'warning' : 'success'}" title="${student.IsActive ? 'Deactivate' : 'Activate'}">
                                    <i class="bi bi-toggle-${student.IsActive ? 'off' : 'on'}"></i>
                                </button>
                            </form>
                            <form action="/Admin/ResetStudentPassword/${student.StudentID}" method="post" class="d-inline" onsubmit="return confirm('Reset password for ${student.FullName}?');">
                                <input type="hidden" name="__RequestVerificationToken" value="mock">
                                <button type="submit" class="btn btn-sm btn-info" title="Reset Password">
                                    <i class="bi bi-key"></i>
                                </button>
                            </form>
                        </td>
                    </tr>
                `;
            }).join('');
        }
    }

    // ============================================
    // RESULTS PAGE
    // ============================================

    function renderResultsPage() {
        const urlParams = new URLSearchParams(window.location.search);
        const electionId = urlParams.get('electionId');
        
        if (!electionId) return;

        const results = MockBackend.getElectionResults(electionId);
        if (!results) return;

        // Update title
        const pageTitle = document.querySelector('h1, .page-title');
        if (pageTitle) {
            pageTitle.innerHTML = `<i class="bi bi-bar-chart-fill"></i> Results: ${results.Election.Title}`;
        }

        // Update stats
        const statsContainer = document.querySelector('.stats-container, .row');
        if (statsContainer) {
            // Find stat elements and update them
            const statElements = statsContainer.querySelectorAll('.stats-card h3, .card h3, .stat-value');
            if (statElements.length >= 3) {
                statElements[0].textContent = results.TotalVotes;
                statElements[1].textContent = results.TotalEligibleVoters;
                statElements[2].textContent = results.Turnout + '%';
            }
        }

        // Update results table/cards
        const resultsBody = document.querySelector('.results-table tbody, .candidates-results');
        if (resultsBody) {
            resultsBody.innerHTML = results.Candidates.map((candidate, index) => `
                <tr class="${index === 0 && results.Status === 'Ended' ? 'table-success' : ''}">
                    <td>
                        <div class="d-flex align-items-center">
                            ${index === 0 && results.Status === 'Ended' ? '<i class="bi bi-trophy-fill text-warning me-2" style="font-size: 1.5rem;"></i>' : ''}
                            <strong>${candidate.FullName}</strong>
                        </div>
                    </td>
                    <td>${candidate.Position}</td>
                    <td class="text-center"><span class="badge bg-primary fs-5">${candidate.VoteCount}</span></td>
                    <td>
                        <div class="progress" style="height: 25px;">
                            <div class="progress-bar ${index === 0 ? 'bg-success' : ''}" role="progressbar" style="width: ${candidate.Percentage}%;">
                                ${candidate.Percentage}%
                            </div>
                        </div>
                    </td>
                </tr>
            `).join('');
        }
    }

    // ============================================
    // AUDIT LOGS PAGE
    // ============================================

    function renderAuditLogsPage() {
        const logs = JSON.parse(localStorage.getItem('evoting_audit_logs') || '[]');
        const admins = MockBackend.getAdmins();

        const tableBody = document.querySelector('table tbody');
        if (tableBody) {
            if (logs.length > 0) {
                tableBody.innerHTML = logs.sort((a, b) => b.AuditLogID - a.AuditLogID).map(log => {
                    const admin = admins.find(a => a.AdminID === log.AdminID);
                    return `
                        <tr>
                            <td>${formatDateTime(log.CreatedDate)}</td>
                            <td>${admin ? admin.FullName : 'Unknown'}</td>
                            <td><span class="badge bg-info">${log.Action}</span></td>
                            <td>${log.EntityType}</td>
                            <td>${log.EntityID || '-'}</td>
                            <td>${log.Details || '-'}</td>
                        </tr>
                    `;
                }).join('');
            } else {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="6" class="text-center py-4 text-muted">
                            <i class="bi bi-journal-text" style="font-size: 3rem;"></i>
                            <p class="mt-2">No audit logs yet</p>
                        </td>
                    </tr>
                `;
            }
        }
    }

    // ============================================
    // STUDENT DASHBOARD
    // ============================================

    function renderStudentDashboard() {
        const session = MockBackend.getSession();
        if (!session || session.type !== 'Student') {
            window.location.href = '/Account/Login';
            return;
        }

        const elections = MockBackend.getStudentDashboardData();

        // Update student name
        const nameElements = document.querySelectorAll('.dashboard-subtitle strong, .info-card-header h4');
        nameElements.forEach(el => {
            if (el.textContent.includes('Student') || el.textContent.includes('Hello')) {
                el.textContent = session.StudentName;
            }
        });

        // Update stats
        const statsCards = document.querySelectorAll('.stats-card-student .stats-number, .stats-number');
        if (statsCards.length >= 3) {
            statsCards[0].textContent = elections.length;
            statsCards[1].textContent = elections.filter(e => e.HasVoted).length;
            statsCards[2].textContent = elections.filter(e => !e.HasVoted && e.IsActive).length;
        }

        // Update elections grid
        const electionsGrid = document.querySelector('.row.g-4');
        if (electionsGrid && elections.length > 0) {
            const gridParent = electionsGrid.closest('.card-body');
            if (gridParent) {
                const gridContainer = gridParent.querySelector('.row.g-4');
                if (gridContainer) {
                    gridContainer.innerHTML = elections.sort((a, b) => (!a.HasVoted && a.IsActive ? -1 : 1) - (!b.HasVoted && b.IsActive ? -1 : 1)).map(election => {
                        const start = new Date(election.StartDateTime);
                        const end = new Date(election.EndDateTime);
                        const now = new Date();
                        const timeRemaining = end - now;
                        const totalDuration = end - start;
                        const elapsed = now - start;
                        const progressPercent = election.IsActive ? Math.max(0, Math.min(100, (elapsed / totalDuration) * 100)) : 0;

                        return `
                            <div class="col-lg-6 col-xl-4">
                                <div class="card border-0 h-100 position-relative" 
                                     style="border-radius: 1.25rem; transition: all 0.3s ease; ${election.HasVoted ? 'opacity: 0.9;' : ''}"
                                     onmouseover="this.style.transform='translateY(-8px)'; this.style.boxShadow='0 20px 40px rgba(0,0,0,0.15)'"
                                     onmouseout="this.style.transform='translateY(0)'; this.style.boxShadow='0 4px 6px rgba(0,0,0,0.1)'">
                                    
                                    <div class="position-absolute top-0 end-0 m-3" style="z-index: 10;">
                                        ${election.HasVoted ? 
                                            '<span class="badge bg-success px-3 py-2" style="border-radius: 2rem; font-size: 0.9rem;"><i class="bi bi-check-circle-fill"></i> Voted</span>' :
                                            election.IsActive ?
                                            '<span class="badge px-3 py-2" style="background: linear-gradient(135deg, #10B981, #059669); border-radius: 2rem; font-size: 0.9rem;"><i class="bi bi-circle-fill"></i> Active Now</span>' :
                                            '<span class="badge bg-secondary px-3 py-2" style="border-radius: 2rem; font-size: 0.9rem;"><i class="bi bi-clock"></i> Inactive</span>'
                                        }
                                    </div>

                                    <div class="card-header border-0" style="background: linear-gradient(135deg, ${election.HasVoted ? '#28a745' : election.IsActive ? '#0d6efd' : '#6c757d'} 0%, ${election.HasVoted ? '#218838' : election.IsActive ? '#0b5ed7' : '#5a6268'} 100%); border-radius: 1.25rem 1.25rem 0 0; padding: 1.5rem;">
                                        <h5 class="fw-bold text-white mb-2" style="padding-right: 90px;">
                                            <i class="bi bi-trophy-fill"></i> ${election.Title}
                                        </h5>
                                        <p class="text-white mb-0" style="opacity: 0.9; font-size: 0.95rem;">
                                            ${election.Description ? (election.Description.length > 80 ? election.Description.substring(0, 80) + '...' : election.Description) : ''}
                                        </p>
                                    </div>

                                    <div class="card-body p-4">
                                        <div class="row g-3 mb-4">
                                            <div class="col-6">
                                                <div class="bg-light rounded-3 p-3">
                                                    <div class="d-flex align-items-center mb-2">
                                                        <i class="bi bi-calendar-check text-success me-2"></i>
                                                        <small class="text-muted fw-bold">START DATE</small>
                                                    </div>
                                                    <div class="fw-bold text-dark">${formatDate(election.StartDateTime)}</div>
                                                    <small class="text-muted">${formatTime(election.StartDateTime)}</small>
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="bg-light rounded-3 p-3">
                                                    <div class="d-flex align-items-center mb-2">
                                                        <i class="bi bi-calendar-x text-danger me-2"></i>
                                                        <small class="text-muted fw-bold">END DATE</small>
                                                    </div>
                                                    <div class="fw-bold text-dark">${formatDate(election.EndDateTime)}</div>
                                                    <small class="text-muted">${formatTime(election.EndDateTime)}</small>
                                                </div>
                                            </div>
                                        </div>

                                        ${election.IsActive && !election.HasVoted ? `
                                            <div class="mb-4">
                                                <div class="d-flex justify-content-between align-items-center mb-2">
                                                    <small class="text-muted fw-bold"><i class="bi bi-hourglass-split"></i> TIME REMAINING</small>
                                                    <span class="badge bg-warning text-dark px-3 py-2" style="border-radius: 2rem;">
                                                        <i class="bi bi-alarm"></i> ${formatTimeRemaining(timeRemaining)}
                                                    </span>
                                                </div>
                                                <div class="progress" style="height: 10px; border-radius: 1rem; background: #e9ecef;">
                                                    <div class="progress-bar" role="progressbar" 
                                                         style="width: ${progressPercent}%; background: linear-gradient(90deg, #ffc107, #ff9800); border-radius: 1rem;">
                                                    </div>
                                                </div>
                                            </div>
                                        ` : ''}

                                        ${election.HasVoted ?
                                            '<button class="btn btn-outline-success w-100 btn-lg" disabled style="border-radius: 0.75rem; border-width: 2px;"><i class="bi bi-check-circle-fill"></i> You Have Already Voted</button>' :
                                            election.IsActive ?
                                            `<a href="/Student/Vote/${election.ElectionID}" class="btn btn-primary w-100 btn-lg" style="border-radius: 0.75rem; background: linear-gradient(135deg, #0d6efd, #0b5ed7);"><i class="bi bi-hand-index-thumb"></i> Vote Now</a>` :
                                            '<button class="btn btn-outline-secondary w-100 btn-lg" disabled style="border-radius: 0.75rem; border-width: 2px;"><i class="bi bi-lock-fill"></i> Election Not Active</button>'
                                        }
                                    </div>
                                </div>
                            </div>
                        `;
                    }).join('');
                }
            }
        }
    }

    // ============================================
    // VOTE PAGE
    // ============================================

    function renderVotePage() {
        const session = MockBackend.getSession();
        if (!session || session.type !== 'Student') {
            window.location.href = '/Account/Login';
            return;
        }

        // Get election ID from URL
        const pathParts = window.location.pathname.split('/');
        const electionId = pathParts[pathParts.length - 1];
        
        if (!electionId || isNaN(electionId)) return;

        // Check if already voted
        if (MockBackend.hasStudentVoted(electionId)) {
            MockBackend.showAlert('You have already voted in this election.', 'warning');
            setTimeout(() => window.location.href = '/Student/Dashboard', 2000);
            return;
        }

        const elections = MockBackend.getElections();
        const candidates = MockBackend.getCandidates().filter(c => c.ElectionID === parseInt(electionId));
        const election = elections.find(e => e.ElectionID === parseInt(electionId));

        if (!election) {
            MockBackend.showAlert('Election not found.', 'danger');
            return;
        }

        if (!MockBackend.isElectionOpen(election)) {
            MockBackend.showAlert('This election is not currently open for voting.', 'danger');
            setTimeout(() => window.location.href = '/Student/Dashboard', 2000);
            return;
        }

        // Update election title
        const titleElement = document.querySelector('.card-header h4');
        if (titleElement) {
            titleElement.innerHTML = `<i class="bi bi-vote-fill"></i> ${election.Title}`;
        }

        // Update description
        const descElement = document.querySelector('.card-body .lead');
        if (descElement && election.Description) {
            descElement.textContent = election.Description;
        }

        // Update candidates list
        const candidatesContainer = document.querySelector('.row.g-3');
        if (candidatesContainer && candidates.length > 0) {
            candidatesContainer.innerHTML = candidates.map(candidate => `
                <div class="col-12">
                    <div class="card candidate-card h-100 border-2" onclick="selectCandidate(${candidate.CandidateID})">
                        <div class="card-body">
                            <div class="row align-items-center">
                                <div class="col-auto">
                                    <input type="radio" 
                                           name="selectedCandidateId" 
                                           id="candidate_${candidate.CandidateID}" 
                                           value="${candidate.CandidateID}" 
                                           class="form-check-input candidate-radio" 
                                           required />
                                </div>
                                <div class="col-auto">
                                    <div class="candidate-photo-placeholder rounded-circle bg-secondary d-flex align-items-center justify-content-center" style="width: 80px; height: 80px;">
                                        <i class="bi bi-person-fill text-white" style="font-size: 2rem;"></i>
                                    </div>
                                </div>
                                <div class="col">
                                    <h5 class="card-title mb-1 fw-bold">${candidate.FullName}</h5>
                                    <p class="card-text text-muted mb-2">
                                        <strong>Position:</strong> ${candidate.Position}
                                    </p>
                                    ${candidate.Description ? `<p class="card-text small">${candidate.Description}</p>` : ''}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            `).join('');
        }
    }

    // ============================================
    // PROFILE PAGE
    // ============================================

    function renderProfilePage() {
        const session = MockBackend.getSession();
        if (!session || session.type !== 'Student') {
            window.location.href = '/Account/Login';
            return;
        }

        const students = MockBackend.getStudents();
        const student = students.find(s => s.StudentID === session.StudentID);
        const votes = MockBackend.getVotes().filter(v => v.StudentID === session.StudentID);

        if (!student) return;

        // Update profile info
        const profileElements = document.querySelectorAll('.profile-info dd, .profile-value');
        if (profileElements.length >= 5) {
            // This is a simplistic update - actual implementation depends on the HTML structure
        }

        // Update student name in header
        const nameElement = document.querySelector('h2, .student-name');
        if (nameElement) {
            nameElement.textContent = student.FullName;
        }
    }

    // ============================================
    // PARTICIPATION HISTORY PAGE
    // ============================================

    function renderParticipationHistoryPage() {
        const session = MockBackend.getSession();
        if (!session || session.type !== 'Student') {
            window.location.href = '/Account/Login';
            return;
        }

        const votes = MockBackend.getVotes().filter(v => v.StudentID === session.StudentID);
        const elections = MockBackend.getElections();
        const candidates = MockBackend.getCandidates();

        const tableBody = document.querySelector('table tbody');
        if (tableBody) {
            if (votes.length > 0) {
                tableBody.innerHTML = votes.map(vote => {
                    const election = elections.find(e => e.ElectionID === vote.ElectionID);
                    const candidate = candidates.find(c => c.CandidateID === vote.CandidateID);
                    return `
                        <tr>
                            <td>${election ? election.Title : 'Unknown Election'}</td>
                            <td>${candidate ? candidate.FullName : 'Unknown Candidate'}</td>
                            <td>${formatDateTime(vote.TimeStamp)}</td>
                            <td><span class="badge bg-info">${vote.DeviceType}</span></td>
                        </tr>
                    `;
                }).join('');
            } else {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="4" class="text-center py-4 text-muted">
                            <i class="bi bi-inbox" style="font-size: 3rem;"></i>
                            <p class="mt-2">You haven't participated in any elections yet.</p>
                        </td>
                    </tr>
                `;
            }
        }
    }

    // ============================================
    // UTILITY FUNCTIONS
    // ============================================

    function getStatusBadge(status) {
        if (status === 'Active') {
            return '<span class="badge" style="background: linear-gradient(135deg, #28a745, #218838); color: white; padding: 0.5rem 1rem; font-size: 0.85rem; border-radius: 2rem;"><i class="bi bi-circle-fill pulse-icon"></i> Active</span>';
        } else if (status === 'Upcoming') {
            return '<span class="badge" style="background: linear-gradient(135deg, #ffc107, #e0a800); color: white; padding: 0.5rem 1rem; font-size: 0.85rem; border-radius: 2rem;"><i class="bi bi-clock"></i> Upcoming</span>';
        } else {
            return '<span class="badge" style="background: linear-gradient(135deg, #6c757d, #5a6268); color: white; padding: 0.5rem 1rem; font-size: 0.85rem; border-radius: 2rem;"><i class="bi bi-check-circle"></i> Ended</span>';
        }
    }

    function formatDate(dateStr) {
        const date = new Date(dateStr);
        return date.toLocaleDateString('en-US', { month: 'short', day: '2-digit', year: 'numeric' });
    }

    function formatTime(dateStr) {
        const date = new Date(dateStr);
        return date.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' });
    }

    function formatDateTime(dateStr) {
        const date = new Date(dateStr);
        return date.toLocaleDateString('en-US', { month: 'short', day: '2-digit', year: 'numeric' }) + ' ' + 
               date.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' });
    }

    function formatTimeRemaining(ms) {
        if (ms <= 0) return 'Ended';
        const days = Math.floor(ms / (24 * 60 * 60 * 1000));
        const hours = Math.floor((ms % (24 * 60 * 60 * 1000)) / (60 * 60 * 1000));
        const minutes = Math.floor((ms % (60 * 60 * 1000)) / (60 * 1000));
        
        if (days > 0) return `${days} day(s) ${hours} hr(s)`;
        if (hours > 0) return `${hours} hr(s) ${minutes} min(s)`;
        return `${minutes} min(s) left!`;
    }

    // Initialize when DOM is ready and MockBackend is available
    waitForMockBackend(() => {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', init);
        } else {
            init();
        }
    });

})();


