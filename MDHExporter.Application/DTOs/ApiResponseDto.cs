namespace MDHExporter.Application.DTOs;

public class ApiResponseDto
{
    public int Limit { get; set; }

    public int Offset { get; set; }

    public int Total { get; set; }

    public List<ProfileDto> Items { get; set; } = new();
}