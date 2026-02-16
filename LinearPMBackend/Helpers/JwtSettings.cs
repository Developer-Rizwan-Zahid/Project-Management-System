namespace LinearPMBackend.Helpers
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public int TokenValidityInMinutes { get; set; } = 60;
        public int RefreshTokenValidityInDays { get; set; } = 7;
    }
}
