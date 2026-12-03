namespace School.Shared.DTOs.IdentityDTOs
{
    public record AuthenticationLoginResultDTO(
    AuthenticationUserDTO User,
    string Token);
}
