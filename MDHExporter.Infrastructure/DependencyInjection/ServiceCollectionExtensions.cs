using MDHExporter.Application.Interfaces;
using MDHExporter.Infrastructure.Api;
using MDHExporter.Infrastructure.Csv;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MDHExporter.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ApiSettings>(
            configuration.GetSection("ApiSettings"));

        services.Configure<ExportSettings>(
            configuration.GetSection("ExportSettings"));

        services.AddHttpClient<IProfileApiService, ProfileApiService>();

        services.AddSingleton<CsvExportService>();

        return services;
    }
}