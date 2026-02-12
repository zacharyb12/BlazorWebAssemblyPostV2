using System.ComponentModel.DataAnnotations;

namespace BlazorWebAssemblyPost.Models
{
    public class LoginForm
    {
        [Required(ErrorMessage = "L'email est obligatoire")]
        //[EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        public string Password { get; set; }
    }
}
