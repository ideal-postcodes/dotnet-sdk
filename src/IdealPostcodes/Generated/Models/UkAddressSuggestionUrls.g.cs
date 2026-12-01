// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>URLs</summary>
public sealed class UkAddressSuggestionUrls
{
    /// <summary>URL to retrieve the entire details for a given address suggestion by the UDPRN</summary>
    [JsonPropertyName("udprn")]
    public string Udprn { get; set; } = null!;

    /// <summary>Optionally returned field, to retrieve the entire details for a suggested Multiple Residence household</summary>
    [JsonPropertyName("umprn")]
    public string? Umprn { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
