namespace PRN232.Lab1.IdentityService.BusinessModels
{
    public class AuthResult
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public int ExpiresIn { get; set; }
    }
}
