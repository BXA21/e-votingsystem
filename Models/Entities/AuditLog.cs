using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EVotingSystem.Models.Entities
{
    /// <summary>
    /// Audit log for tracking admin activities
    /// </summary>
    public class AuditLog
    {
        [Key]
        public int AuditLogID { get; set; }

        [Required]
        public int AdminID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string EntityType { get; set; } = string.Empty;

        public int? EntityID { get; set; }

        public string? Details { get; set; }

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("AdminID")]
        public Admin? Admin { get; set; }
    }
}






