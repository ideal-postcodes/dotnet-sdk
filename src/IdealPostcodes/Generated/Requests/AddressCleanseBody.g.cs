// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>The JSON body of <c>AddressCleanse</c>.</summary>
public sealed class AddressCleanseBody
{
    /// <summary>Sets the required field.</summary>
    /// <param name="query">Freeform address input to cleanse</param>
    public AddressCleanseBody(string query)
    {
        Query = query;
    }

    /// <summary>Freeform address input to cleanse</summary>
    [JsonPropertyName("query")]
    public string Query { get; set; } = null!;

    /// <summary>Optionally specify the postal code for the address.</summary>
    [JsonPropertyName("postcode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Postcode { get; set; }

    /// <summary>Optionally specify the city or town of the address.</summary>
    [JsonPropertyName("post_town")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PostTown { get; set; }

    /// <summary>Optionally specify the county of the address.</summary>
    [JsonPropertyName("county")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? County { get; set; }
}
