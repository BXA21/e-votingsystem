using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EVotingSystem.Models.Entities
{
    /// <summary>
    /// Represents a vote cast by a student for a candidate
    /// CRITICAL: Unique constraint on (StudentID, ElectionID) ensures one vote per student per election
    /// </summary>
    [Table("Votes")]
    public class Vote
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VoteID { get; set; }

        [Required]
        public int ElectionID { get; set; }

        [Required]
        public int StudentID { get; set; }

        [Required]
        public int CandidateID { get; set; }

        [Required]
        public DateTime TimeStamp { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string? DeviceType { get; set; }

        // Navigation properties
        [ForeignKey("ElectionID")]
        public virtual Election Election { get; set; } = null!;

        [ForeignKey("StudentID")]
        public virtual Student Student { get; set; } = null!;

        [ForeignKey("CandidateID")]
        public virtual Candidate Candidate { get; set; } = null!;
    }
}

