using System.Text.Json;
using System.Text.Json.Serialization;
using MDHExporter.Application.DTOs;
using MDHExporter.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace MDHExporter.Infrastructure.Api;

public class ProfileApiService : IProfileApiService
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _settings;

    public ProfileApiService(
        HttpClient httpClient,
        IOptions<ApiSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public async Task<ApiResponseDto?> GetProfilesAsync(
        int offset,
        CancellationToken cancellationToken)
    {
        var url =
            $"{_settings.BaseUrl}" +
            $"?ats={_settings.Ats}" +
            $"&language={_settings.Language}" +
            $"&limit={_settings.Limit}" +
            $"&offset={offset}";

        var response = await _httpClient.GetAsync(url, cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        return JsonSerializer.Deserialize<ApiResponseDto>(
    json,
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    });
    }
}