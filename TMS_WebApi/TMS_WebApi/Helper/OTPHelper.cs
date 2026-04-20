
namespace TMSWebAPI.Helper
{
    public static class OTPHelper
    {
        // Generates a random OTP with the specified length
        public static string GenerateOtp(int length = 6)
        {
            const string characters = "0123456789";
            Random random = new();
            return new string(Enumerable.Repeat(characters, length)
                                        .Select(s => s[random.Next(s.Length)])
                                        .ToArray());
        }
    }
    public class OtpService
    {
        private readonly Random _random = new Random();

        public string GenerateOtp()
        {
            return _random.Next(100000, 999999).ToString(); // 6-digit OTP
        }
    }

}

