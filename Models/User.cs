using System.ComponentModel.DataAnnotations;

namespace FirstApi.Models
{
    public class User : BaseEntity
    { 
        [Required]
        [MaxLength(15)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(25)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? Phone { get; set; }
    }
}