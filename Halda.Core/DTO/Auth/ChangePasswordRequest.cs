using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Auth
{
    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "Old Password is required")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "New Password is required")]
        [PasswordPropertyText]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        // Updated RegularExpression: Removed special character requirement
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).*$",
            ErrorMessage = "The password must include:\n" +
                           "- At least 8 characters\n" +
                           "- At least one uppercase letter\n" +
                           "- At least one lowercase letter\n" +
                           "- At least one numeric digit\n")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmNewPassword { get; set; }
    }
}
