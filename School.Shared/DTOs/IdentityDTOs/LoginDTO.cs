using System.ComponentModel.DataAnnotations;

namespace School.Shared.DTOs.IdentityDTOs
{
    public record LoginDTO(
        [Required(ErrorMessage = "رقم الهوية مطلوب")]
        [RegularExpression(@"^[12]\d{9}$", ErrorMessage = "رقم الهوية خطأ")]
        string NationalID,
        string Password
        );

}
