using System.ComponentModel.DataAnnotations;

namespace School.Shared.DTOs.IdentityDTOs
{
    public record RegisterDTO(
        [Required(ErrorMessage = "رقم الهوية أو الإقامة مطلوب")]
        [RegularExpression(@"^[12]\d{9}$", ErrorMessage = "رقم الهوية أو الإقامة غير صحيح")]
        string NationalID,
        [Required] string DisplayName,
        [Required, EmailAddress]
        string Email,
        [Required] string UserName,
        [Phone]
        string PhoneNumber,
        [Required, MinLength(8)] string Password,
        [Required] string ConfirmPassword
        );

}
