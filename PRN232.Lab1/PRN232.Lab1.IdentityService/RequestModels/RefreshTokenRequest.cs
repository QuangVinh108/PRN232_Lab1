using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab1.IdentityService.RequestModels
{
    public class RefreshTokenRequest
    {
        [Required(ErrorMessage = "Refresh Token is required")]
        public string RefreshToken { get; set; } = null!;
    }
}
