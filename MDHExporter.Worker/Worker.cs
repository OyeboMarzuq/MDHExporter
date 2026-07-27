
using MDHExporter.Application.DTOs;
using MDHExporter.Application.Interfaces;
using MDHExporter.Infrastructure.Csv;

namespace MDHExporter.Worker;

public class Worker : BackgroundService
{
    private readonly IProfileApiService _api;
    private readonly CsvExportService _csv;

    public Worker(
        IProfileApiService api,
        CsvExportService csv)
    {
        _api = api;
        _csv = csv;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        List<ProfileDto> profiles = new();

        int offset = 0;

        int total = int.MaxValue;

        while (offset < total)
        {
            Console.WriteLine($"Downloading Offset {offset}");

            var response =
                await _api.GetProfilesAsync(
                    offset,
                    stoppingToken);

            if (response == null)
                break;

            total = response.Total;

            profiles.AddRange(response.Items);

            offset += response.Limit;
        }

        Console.WriteLine($"Downloaded {profiles.Count}");

        await _csv.ExportAsync(profiles);

        Console.WriteLine("CSV Generated.");
    }
}