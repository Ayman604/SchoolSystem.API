namespace School.Shared.DTOs.IdentityDTOs;

public record AuthenticationResponseDTO(
    UserDTO User,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt);
