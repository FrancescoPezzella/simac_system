using System.ComponentModel.DataAnnotations;

namespace SIMACPROJECT.ModelsHere.ViewModels
{
    public class AddLoginRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
    }
}
