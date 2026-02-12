using System.ComponentModel.DataAnnotations;

namespace BlazorWebAssemblyPost.Models
{
    public class RegisterForm
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est requis")]
        public string Username { get; set; }

        [Required(ErrorMessage = "L'email est requis")]
        //[EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le mot de passe est requis")]
        //[StringLength(50, MinimumLength = 6, ErrorMessage = "Le mot de passe doit faire au moins 6 caractères")]
        public string Password { get; set; }

        [Required(ErrorMessage = "L'adresse est requise")]
        public string Adress { get; set; } // Garde l'orthographe exacte de ton API
    }
}
