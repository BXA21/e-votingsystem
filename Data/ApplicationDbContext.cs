using EVotingSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Data
{
    /// <summary>
    /// Entity Framework DbContext for E-Voting System
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<Student> Students { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<ConfigurationSetting> ConfigurationSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Student entity
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentID);
                entity.HasIndex(e => e.StudentNumber).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("NOW()");
            });

            // Configure Admin entity
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(e => e.AdminID);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.Role).HasDefaultValue("ElectionAdmin");
            });

            // Configure Election entity
            modelBuilder.Entity<Election>(entity =>
            {
                entity.HasKey(e => e.ElectionID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("NOW()");
                
                // Relationship: Election created by Admin
                entity.HasOne(e => e.CreatedByAdmin)
                    .WithMany(a => a.CreatedElections)
                    .HasForeignKey(e => e.CreatedByAdminID)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Candidate entity
            modelBuilder.Entity<Candidate>(entity =>
            {
                entity.HasKey(e => e.CandidateID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("NOW()");
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);

                // Relationship: Candidate belongs to Election
                entity.HasOne(c => c.Election)
                    .WithMany(e => e.Candidates)
                    .HasForeignKey(c => c.ElectionID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Vote entity
            modelBuilder.Entity<Vote>(entity =>
            {
                entity.HasKey(e => e.VoteID);
                entity.Property(e => e.TimeStamp).HasDefaultValueSql("NOW()");

                // CRITICAL: Unique constraint to enforce ONE vote per student per election
                entity.HasIndex(e => new { e.StudentID, e.ElectionID })
                    .IsUnique()
                    .HasDatabaseName("UQ_Votes_StudentElection");

                // Relationship: Vote belongs to Election
                entity.HasOne(v => v.Election)
                    .WithMany(e => e.Votes)
                    .HasForeignKey(v => v.ElectionID)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relationship: Vote belongs to Student
                entity.HasOne(v => v.Student)
                    .WithMany(s => s.Votes)
                    .HasForeignKey(v => v.StudentID)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relationship: Vote is for a Candidate
                entity.HasOne(v => v.Candidate)
                    .WithMany(c => c.Votes)
                    .HasForeignKey(v => v.CandidateID)
                    .OnDelete(DeleteBehavior.NoAction); // Prevent cascade loops
            });

            // Configure ConfigurationSetting entity
            modelBuilder.Entity<ConfigurationSetting>(entity =>
            {
                entity.HasKey(e => e.ConfigKey);
                entity.Property(e => e.LastModified).HasDefaultValueSql("NOW()");
            });

            // Seed default admin account
            SeedDefaultAdmin(modelBuilder);
        }

        /// <summary>
        /// Seeds a default admin account
        /// Username: marwa
        /// Password: admin123
        /// </summary>
        private void SeedDefaultAdmin(ModelBuilder modelBuilder)
        {
            // Generate BCrypt hash for "admin123"
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123");

            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    AdminID = 1,
                    Username = "marwa",
                    PasswordHash = passwordHash,
                    FullName = "Marwa - System Administrator",
                    Role = "SuperAdmin",
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 1),
                    LastLoginDate = null
                }
            );
        }
    }
}

