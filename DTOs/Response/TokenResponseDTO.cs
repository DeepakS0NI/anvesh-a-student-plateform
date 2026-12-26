namespace Student.DTOs.Response
{
    public class TokenResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;

        public string RefreshToken { get; set; } = string.Empty;
    }
}
