using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EVotingSystem.Models.Entities
{
    /// <summary>
    /// Represents a system configuration setting
    /// </summary>
    [Table("ConfigurationSettings")]
    public class ConfigurationSetting
    {
        [Key]
        [StringLength(100)]
        public string ConfigKey { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string ConfigValue { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime LastModified { get; set; } = DateTime.Now;
    }
}






