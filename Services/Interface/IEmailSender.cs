namespace Student.Services.Interface
{
    public interface IEmailSender
    {
        Task SendAsync(string toEmail, string subject, string body);
    }
}