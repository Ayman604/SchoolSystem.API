namespace School.Shared.DTOs.IdentityDTOs;

using System.Text.Json.Serialization;

public record AuthenticationResponseDTO(
    UserDTO User,
    string AccessToken,
    [property: JsonIgnore] string RefreshToken,
    DateTime AccessTokenExpiresAt);
