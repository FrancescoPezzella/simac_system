using System.ComponentModel.DataAnnotations;

namespace BusinessLogicLayer.Models
{
    public class AddLogInRequest
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
    }
}
