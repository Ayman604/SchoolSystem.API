namespace School.Shared.DTOs.IdentityDTOs
{
    public record UserDTO(
        string NationalID,
        string DisplayName,
        string Email,
        string Token
        );

}
