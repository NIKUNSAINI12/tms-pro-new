using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Please enter your User Name")]
        [Display(Name = "User Name")]
        [StringLength(50, ErrorMessage = "User Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Please enter your Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please enter your Comapany Name")]
        [Display(Name = "Company Code")]
        public string CompanyCode { get; set; } // Add this
    }

    public class VerifyOtpRequest
    {
        public string Otp { get; set; }
        public int UserId { get; set; }
        public string CompanyCode { get; set; } // Added for multi-tenancy
    }

    public class TokenRequest
    {
        public int UserId { get; set; }
        public string RefreshToken { get; set; }
        public string CompanyCode { get; set; } // Added for multi-tenancy
    }

    public class LogoutRequestDTO
    {
        public string RefreshToken { get; set; }
        //public int UserId { get; set; }
        //public bool IsLogoutFromAllDevices { get; set; }
    }


    public class RefreshTokenModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedAt { get; set; }
    }


}
