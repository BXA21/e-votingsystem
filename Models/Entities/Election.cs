using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EVotingSystem.Models.Entities
{
    /// <summary>
    /// Represents an election event
    /// </summary>
    [Table("Elections")]
    public class Election
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ElectionID { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? CreatedByAdminID { get; set; }

        // Navigation properties
        [ForeignKey("CreatedByAdminID")]
        public virtual Admin? CreatedByAdmin { get; set; }

        public virtual ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();

        public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();

        // Computed properties
        [NotMapped]
        public bool IsOpen
        {
            get
            {
                var now = DateTime.Now;
                return IsActive && now >= StartDateTime && now <= EndDateTime;
            }
        }

        [NotMapped]
        public string Status
        {
            get
            {
                var now = DateTime.Now;
                if (now < StartDateTime) return "Upcoming";
                if (now > EndDateTime) return "Ended";
                return "Active";
            }
        }
    }
}

