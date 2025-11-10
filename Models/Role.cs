using System.ComponentModel.DataAnnotations;

namespace FirstApi.Models
{
    public class Role : BaseEntity
    {
        //public int IdAuth { get; set; }

        [Required(ErrorMessage = "RoleName Obligatoire.")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s\-]+$", ErrorMessage = "RoleName ne doit contenir que des lettres, espaces ou tirets.")]
        [MaxLength(25, ErrorMessage = "RoleName ne peut pas dépasser 25 caractères.")]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(250, ErrorMessage = "RoleDetail ne peut pas dépasser 250 caractères.")]
        [RegularExpression(@"^[a-zA-Z0-9À-ÿ\s\.,;:\-()']*$", ErrorMessage = "RoleDetail contient des caractères non autorisés.")]
        public string? RoleDetail { get; set; }

        public ICollection<Auth> Users { get; set; } = new List<Auth>();
    }
}