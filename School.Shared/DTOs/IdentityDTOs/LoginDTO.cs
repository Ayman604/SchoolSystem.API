using System.ComponentModel.DataAnnotations;

namespace School.Shared.DTOs.IdentityDTOs
{
    public record LoginDTO(
        [Required(ErrorMessage = "رقم الهوية أو الإقامة مطلوب")]
        [RegularExpression(@"^[12]\d{9}$", ErrorMessage = "رقم الهوية أو الإقامة غير صحيح")]
        string NationalID,
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        string Password
        );

}
