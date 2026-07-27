using System;
using System.Collections.Generic;
using System.Linq;

namespace MDHExporter.Application.DTOs;

public class ProfileDto
{
    public string? id { get; set; }

    public string? u_id { get; set; }

    public string? nick { get; set; }

    public string? filteredNick { get; set; }

    public string? gender { get; set; }

    public string? gender2 { get; set; }

    public string? plz { get; set; }

    public string? land { get; set; }

    public string? beruf { get; set; }

    public string? beruf2 { get; set; }

    public string? u_langs { get; set; }

    public string? vorname { get; set; }

    public string? vorname2 { get; set; }

    public string? famst { get; set; }

    public string? famst2 { get; set; }

    public string? sternzeichen { get; set; }

    public string? sternzeichen2 { get; set; }

    public int? u_alter { get; set; }

    public int? u_alter2 { get; set; }

    public int? groesse { get; set; }

    public int? groesse2 { get; set; }

    public int? gewicht { get; set; }

    public int? gewicht2 { get; set; }

    public int? penis_b { get; set; }

    public int? penis_l { get; set; }

    public int? penis_b2 { get; set; }

    public int? penis_l2 { get; set; }

    public string? k_umfang { get; set; }

    public string? k_umfang2 { get; set; }

    public string? k_schale { get; set; }

    public string? k_schale2 { get; set; }

    public string? haare { get; set; }

    public string? haare2 { get; set; }

    public string? augen { get; set; }

    public string? augen2 { get; set; }

    public string? rasintim { get; set; }

    public string? rasintim2 { get; set; }

    public ProfilePhotoCoverDto? profilePhotoCover { get; set; }

    public SideBarDto? sideBar { get; set; }

    public string? piercing { get; set; }

    public string? piercing2 { get; set; }

    public bool? tatoos { get; set; }

    public bool? tatoos2 { get; set; }

    public string? sexor { get; set; }

    public List<string>? sexvor { get; set; }

    public List<string>? aussehen { get; set; }

    public List<string>? aussehen2 { get; set; }

    public List<string>? suche { get; set; }

    public List<string>? interesse { get; set; }

    public int? locked { get; set; }

    public string? beschr { get; set; }

    public string? url { get; set; }

    public string? user_type { get; set; }

    public bool? amateurType { get; set; }

    public Dictionary<string, string>? images { get; set; }

    public ThumbnailDto? thumbnail { get; set; }

    public ClickActionDto? clickAction { get; set; }

    public TitleDto? title { get; set; }

    public ButtonDto? button { get; set; }

    public OverlayDto? overlay { get; set; }

    public SubTitleDto? subTitle { get; set; }

    public string? Videos_Count { get; set; }

    public string? Likes { get; set; }

    public string? Last_Online { get; set; }

    //========================
    // COMPUTED PROPERTIES
    //========================

    private string? GetDetail(string title)
    {
        return sideBar?
            .aboutMe?
            .details?
            .SelectMany(d => d.items ?? Enumerable.Empty<ProfileDetailItemDto>())
            .FirstOrDefault(i =>
                string.Equals(i.title?.Trim(), title, StringComparison.OrdinalIgnoreCase))
            ?.text;
    }

    public string? CoverImage =>
        profilePhotoCover?.thumbnail?.FirstOrDefault()?.src;

    public string? FirstName => GetDetail("First name / Nickname");

    public string? ZipCountry => GetDetail("ZIP code/Country");

    public string? Profession => GetDetail("Profession");

    public string? WeightText => GetDetail("Weight");

    public string? HeightText => GetDetail("Height");

    public string? HairColor => GetDetail("Hair Color");

    public string? EyeColor => GetDetail("Eye Color");

    public string? MaritalStatus => GetDetail("Marital Status");

    public string? SexualOrientation => GetDetail("Sexual orientation");

    public string? Appearance => GetDetail("Appearance");

    public string? InterestedIn => GetDetail("Interested in");

    public string? SexualPreferences => GetDetail("Sexual preferences");

    public string? LookingFor => GetDetail("I am looking for");

    public string? TattoosText => GetDetail("Tattoos");

    public string? StarSign => GetDetail("Star Sign");

    public string? CupSize => GetDetail("Cup size");

    public string? ShoeSize => GetDetail("Shoe Size");

    public string? IntimateShaving => GetDetail("Intimate shaving");

    public string? Fans { get; set; }
}

public class ThumbnailDto
{
    public string? src { get; set; }
    public string? alt { get; set; }
    public string? title { get; set; }
}

public class ClickActionDto
{
    public string? href { get; set; }
    public string? target { get; set; }
}

public class TitleDto
{
    public string? text { get; set; }
}

public class ButtonDto
{
    public string? text { get; set; }
    public string? status { get; set; }
}

public class OverlayDto
{
    public OverlaySideDto? bottomLeft { get; set; }
    public OverlaySideDto? bottomRight { get; set; }
}

public class OverlaySideDto
{
    public string? component { get; set; }
}

public class SubTitleDto
{
    public string? text { get; set; }
    public string? status { get; set; }
}