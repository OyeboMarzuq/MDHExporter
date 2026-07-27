namespace MDHExporter.Application.DTOs;

public class ProfileDetailDto
{
    public string? icon { get; set; }

    public string? title { get; set; }

    public List<ProfileDetailItemDto>? items { get; set; }
}