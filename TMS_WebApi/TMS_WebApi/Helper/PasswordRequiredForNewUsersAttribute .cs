using System.ComponentModel.DataAnnotations;
using static TMSWebAPI.Models.MasterUser;

public class PasswordRequiredForNewUsersAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var user = (UserMaster)validationContext.ObjectInstance;

        // If it's a new user (Insert) and Password is null or empty → Show validation error
        if (string.IsNullOrWhiteSpace(user.Password) && string.IsNullOrWhiteSpace(user.UserId))
        {
            return new ValidationResult("Password is required.");
        }

        return ValidationResult.Success;
    }
}
