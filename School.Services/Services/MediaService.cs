using School.Domain.Contracts;
using School.Domain.Entities.ContentAndMedia;
using School.Domain.Enums;
using School.Services.Abstraction;
using School.Services.Specifications.GallerySpecifications;
using School.Shared.CommonResponses;
using School.Shared.DTOs.MediaDTOs;

namespace School.Services.Services
{
    public sealed class MediaService : IMediaService
    {
        private readonly IImageKitService _imageKitService;
        private readonly IUnitOfWork _unitOfWork;

        public MediaService(
            IImageKitService imageKitService,
            IUnitOfWork unitOfWork)
        {
            _imageKitService = imageKitService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<MediaUploadResultDTO>> UploadAsync(
            UploadMediaDTO dto,
            CancellationToken cancellationToken = default)
        {
            if (dto.File is null || dto.File.Length == 0)
            {
                return Result<MediaUploadResultDTO>.Fail(
                    Error.Validation(
                        "Media.FileRequired",
                        "File is required."));
            }

            if (!IsAllowedCategory(dto.Category))
            {
                return Result<MediaUploadResultDTO>.Fail(
                    Error.Validation(
                        "Media.InvalidCategory",
                        "Invalid media category."));
            }

            MediaUploadResultDTO uploadedFile;

            try
            {
                uploadedFile = await _imageKitService.UploadAsync(
                    dto.File,
                    cancellationToken);
            }
            catch (InvalidOperationException exception)
            {
                return Result<MediaUploadResultDTO>.Fail(
                    Error.Validation(
                        "Media.UploadFailed",
                        exception.Message));
            }

            var mediaRepository =
                _unitOfWork.GetRepository<Media, int>();

            var media = new Media
            {
                FileName = uploadedFile.FileName,
                FilePath = uploadedFile.Url,
                ImageKitFileId = uploadedFile.FileId,
                AltText = dto.AltText ?? string.Empty,
                Type = (MediaType)uploadedFile.Type,
                Category = dto.Category,
                IsDeleted = false,
                DeletedAtUtc = null
            };

            try
            {
                await mediaRepository.AddAsync(media);
                await _unitOfWork.SAveChangesAsync();
            }
            catch
            {
                // منع بقاء ملف orphan على ImageKit
                await _imageKitService.DeleteAsync(
                    uploadedFile.FileId,
                    cancellationToken);

                throw;
            }

            return Result<MediaUploadResultDTO>.Ok(
                new MediaUploadResultDTO(
                    media.Id,
                    media.ImageKitFileId,
                    media.FileName,
                    media.FilePath,
                    (int)media.Type,
                    dto.File.Length));
        }

        public async Task<Result<bool>> PermanentDeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var repository =
                _unitOfWork.GetRepository<Media, int>();
            var spec = new GalleryByIdSpecifications(id, includeDeleted: true);

            var media = await repository.GetByIdAsync(spec);

            if (media is null)
            {
                return Result<bool>.Fail(
                    Error.NotFound(
                        "Media.NotFound",
                        "Media not found."));
            }

            try
            {
                await _imageKitService.DeleteAsync(
                    media.ImageKitFileId,
                    cancellationToken);
            }
            catch (InvalidOperationException exception)
            {
                return Result<bool>.Fail(
                    Error.Validation(
                        "Media.DeleteFailed",
                        exception.Message));
            }

            repository.Delete(media);

            await _unitOfWork.SAveChangesAsync();

            return Result<bool>.Ok(true);
        }

        private static bool IsAllowedCategory(
            MediaCategory category)
        {
            return category is
                MediaCategory.News or
                MediaCategory.OurPride or
                MediaCategory.Gallery or
                MediaCategory.OurTeam;
        }
    }
}
