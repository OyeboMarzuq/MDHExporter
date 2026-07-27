using MDHExporter.Application.DTOs;

namespace MDHExporter.Application.Interfaces;

public interface IProfileApiService
{
    Task<ApiResponseDto?> GetProfilesAsync(
        int offset,
        CancellationToken cancellationToken);
}