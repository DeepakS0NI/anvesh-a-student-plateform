using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Student.Services.Interface;
using System.Security.Cryptography;

namespace Student.Services
{
    public class EmailOtpService
    {
        private readonly IMemoryCache _cache;
        private readonly IEmailSender _emailSender;

        public EmailOtpService(IMemoryCache cache, IEmailSender emailSender)
        {
            _cache = cache;
            _emailSender = emailSender;
        }

        public async Task SendOtpAsync(string email)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();
            string otp = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6"); // Generate a 6-digit OTP

            string key = $"email-otp:{normalizedEmail}";

            _cache.Set(key, otp, TimeSpan.FromMinutes(5)); // Store OTP in cache for 5 minutes

            try
            {
                await _emailSender.SendAsync(normalizedEmail, "Your Email Verification OTP",
                    $"Your verification OTP is {otp}. " +
                    "It expires in 5 minutes. Do not share it with anyone.");
            }
            catch (Exception ex)
            {
                _cache.Remove(key); // Remove OTP from cache if email sending fails
                // Handle email sending failure
                throw new InvalidOperationException("Failed to send OTP email.", ex);
            }
        }

        public bool VerifyOtp(string email, string enteredOtp)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();

            string key = $"email-otp:{normalizedEmail}";

            if (!_cache.TryGetValue(key, out string? cachedOtp) || cachedOtp is null)
            {
                return false; // OTP not found or expired
            }

            if(cachedOtp != enteredOtp)
            {
                return false; // OTP does not match
            }

            _cache.Remove(key); // Remove OTP from cache after successful verification

            return true; // OTP verified successfully
        }
    }
}
