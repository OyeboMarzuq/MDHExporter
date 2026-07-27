using CsvHelper;
using MDHExporter.Application.DTOs;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace MDHExporter.Infrastructure.Csv;

public class CsvExportService
{
    private readonly ExportSettings _settings;

    public CsvExportService(IOptions<ExportSettings> options)
    {
        _settings = options.Value;
    }

    public async Task ExportAsync(List<ProfileDto> profiles)
    {
        Directory.CreateDirectory(_settings.Folder);

        var filePath = Path.Combine(
            _settings.Folder,
            _settings.FileName);

        using var writer = new StreamWriter(filePath);

        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        // Convert API model to CSV model
        var csvProfiles = profiles.Select(profile => new ProfileCsvDto
        {
            Gender = profile.gender,
            Age = profile.u_alter,
            Height_cm = profile.groesse,
            Weight_kg = profile.gewicht,
            Cup_Size = profile.k_schale,
            Profile_Url = profile.url,
            Thumbnail_Url = profile.thumbnail?.src,
            Click_Url = profile.clickAction?.href,
            Tagline = "",
            About_Me = profile.beschr,
            Age_Rating = "",
            All_Avatar_Images = profile.images == null
    ? ""
    : string.Join(" | ", profile.images.Values),
            Welcome_Clip_Preview_URL = "",
            Languages = GetLanguages(profile.u_langs),
            Hair_Color = profile.haare,
            City = "",
            Country = GetCountry(profile.land),
            Penis_Size = profile.penis_l,
            Sexuality = profile.sexor,
            Three_Words = "",
            Characteristics = profile.aussehen == null
                ? ""
                : string.Join(", ", profile.aussehen),
            Photos_Count = "",
            Videos_Count = "",
            Last_Online = profile.subTitle?.status,
            Likes = ""
        }).ToList();

        csv.WriteField("Id");
        csv.WriteField("Username");
        csv.WriteField("Gender");
        csv.WriteField("Age");
        csv.WriteField("Height_cm");
        csv.WriteField("Weight_kg");
        csv.WriteField("Cup_Size");
        csv.WriteField("Tagline");
        csv.WriteField("About_Me");
        csv.WriteField("Age_Rating");
        csv.WriteField("All_Avatar_Images");
        csv.WriteField("Welcome_Clip_Preview_URL");
        csv.WriteField("Languages");
        csv.WriteField("Hair_Color");
        csv.WriteField("City");
        csv.WriteField("Country");
        csv.WriteField("Penis_Size");
        csv.WriteField("Sexuality");
        csv.WriteField("Three_Words");
        csv.WriteField("Characteristics");
        csv.WriteField("Photos_Count");
        csv.WriteField("Videos_Count");
        csv.WriteField("Last_Online");
        csv.WriteField("Likes");

        await csv.NextRecordAsync();

        foreach (var profile in profiles)
        {
            csv.WriteField(profile.u_id);
            csv.WriteField(profile.nick);
            csv.WriteField(profile.gender);

            csv.WriteField(profile.u_alter ?? 0);

            csv.WriteField(profile.HeightText);
            csv.WriteField(profile.WeightText);

            csv.WriteField(profile.CupSize);

            csv.WriteField(profile.title?.text);

            csv.WriteField(profile.beschr);

            // Age Rating
            csv.WriteField("");

            // All Avatar Images
            csv.WriteField(profile.CoverImage);

            // Welcome Clip Preview
            csv.WriteField("");

            // Languages
            csv.WriteField(profile.u_langs);

            // Hair Color
            csv.WriteField(profile.HairColor);

            // City
            csv.WriteField(profile.plz);

            // Country
            csv.WriteField(profile.land);

            // Penis Size
            csv.WriteField(profile.penis_l);

            // Sexuality
            csv.WriteField(profile.SexualOrientation);

            // Three Words
            csv.WriteField(profile.Appearance);

            // Characteristics
            csv.WriteField(profile.InterestedIn);

            // Photos Count
            csv.WriteField("");

            // Videos Count
            csv.WriteField("");

            // Last Online
            csv.WriteField(profile.subTitle?.status);

            // Likes
            csv.WriteField(profile.Fans);

            await csv.NextRecordAsync();
        }
    }

    private static string GetCountry(string? code)
    {
        return code?.ToLower() switch
        {
            "de" => "Germany",
            "at" => "Austria",
            "ch" => "Switzerland",
            "us" => "United States",
            "uk" => "United Kingdom",
            _ => code ?? ""
        };
    }

    private static string GetLanguages(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return "";

        // We don't yet know MDH's language code mapping.
        // Until the developer provides it, return the raw value.
        return code;
    }
}