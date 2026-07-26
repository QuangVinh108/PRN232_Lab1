using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab1.IdentityService.RequestModels
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;
    }
}
