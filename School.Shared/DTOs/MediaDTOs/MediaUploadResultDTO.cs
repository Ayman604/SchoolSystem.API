namespace School.Shared.DTOs.MediaDTOs
{
    public record MediaUploadResultDTO(
    int Id,
    string FileId,
    string FileName,
    string Url,
    int Type,
    long Size);
}
