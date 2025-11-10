using System.ComponentModel.DataAnnotations;

namespace FirstApi.Models
{
    public class AuditLog : BaseEntity
    {
        [Required]
        [MaxLength(25)]
        public string TableName { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Responsable { get; set; } = string.Empty; 

        [Required]
        [MaxLength(25)]
        public string Action { get; set; } = string.Empty; // "CREATE", "UPDATE", "DELETE"

        public string Values { get; set; } = string.Empty; // Objet complet en JSON

    }
}