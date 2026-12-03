namespace School.Shared.DTOs.IdentityDTOs
{
    public record AuthenticationUserDTO(
    string NationalID,
    string DisplayName,
    IEnumerable<string> Roles);
}
