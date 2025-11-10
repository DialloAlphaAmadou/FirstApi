using System.ComponentModel.DataAnnotations;

namespace FirstApi.Models
{
    public class Auth : BaseEntity
    {
        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(255), MinLength(6)]
        public string PasswordHash  { get; set; } = string.Empty;

        //si le mail est confirmer ou pas
        public bool EmailConfirmed { get; set; } = false;
        
        //Code pour confirmer a email
        [MaxLength(6)]
        public string? ConfirmationCode { get; set; }

        //Temps pour expiration de la confirmation du code
        public DateTime? ConfirmationCodeExpiry { get; set; }

        //Nombre echecs de connexion
        public int? FailedLoginAttempts { get; set; }

        //Derniere connexion reussie
        public DateTime? LastLoginAt { get; set; }

        //Date de fin de blocage apres trop d`echecs
        public DateTime? LockoutEnd { get; set; }

        // Token utilisé pour prolonger la session sans se reconnecter
        public string? RefreshToken { get; set; }

        // Date d’expiration du refresh token
        public DateTime? RefreshTokenExpiryTime { get; set; }

        // Liste des rôles attribués à l'utilisateur
        public ICollection<Role> Roles { get; set; } = new List<Role>();

    }

    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est requis.")]
        [MaxLength(255, ErrorMessage = "Le nom d'utilisateur ne doit pas dépasser 25 caractères.")]
        [RegularExpression(@"^[a-zA-Z0-9_.@\-]+$", ErrorMessage = "Le nom d'utilisateur ne doit contenir que des lettres, chiffres, tirets ou underscores.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        [MaxLength(255, ErrorMessage = "Mot de passe trop long.")]
        [MinLength(6, ErrorMessage = "Mot de passe trop petit.")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = false;
    }

    public class TokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class TokenResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class RegisterUserDto
    {
        [Required(ErrorMessage = "Name est obligatoire.")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-]+$", ErrorMessage = "Name ne doit contenir que des lettres, chiffres, espace et tirets .")]
        [MaxLength(15, ErrorMessage = "Name est trop long.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "FirstName est obligatoire.")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-]+$", ErrorMessage = "FirstName ne doit contenir que des lettres, chiffres et tirets.")]
        [MaxLength(25, ErrorMessage = "FirstName est trop long.")]
        public string FirstName { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9\+\s]+$", ErrorMessage = "Phone ne doit contenir que des chiffres, espace et signe +.")]
        [MaxLength(25, ErrorMessage = "Phone est trop long.")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "L'adresse email est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
        [RegularExpression(@"^[a-zA-Z0-9_.@\-]+$", ErrorMessage = "Le nom d'utilisateur ne doit contenir que des lettres, chiffres, tirets ou underscores.")]
        [MaxLength(25, ErrorMessage = "Le nom d'utilisateur est trop long.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmation du mot de passe est obligatoire.")]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }



}