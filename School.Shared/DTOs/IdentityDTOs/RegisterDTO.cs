using System.ComponentModel.DataAnnotations;

namespace School.Shared.DTOs.IdentityDTOs
{
    public record RegisterDTO(
        [Required(ErrorMessage = "رقم الهوية مطلوب")]
        [RegularExpression(@"^[12]\d{9}$", ErrorMessage = "رقم الهوية خطأ")]
        string NationalID,
        string DisplayName,
        [EmailAddress]
        string Email,
        string UserName,
        [Phone]
        string PhoneNumber
        );

}
