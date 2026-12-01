// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>No Address Match</summary>
public sealed class GbrCleanseNoMatch : ICleanseResponseResult
{
    /// <summary>Originally submitted query</summary>
    [JsonPropertyName("query")]
    public string Query { get; set; } = null!;

    /// <summary>Nearest matching address Always null.</summary>
    [JsonPropertyName("match")]
    public Scalar? Match { get; set; }

    /// <summary>Known values: <c>0</c>. Others may appear.</summary>
    [JsonPropertyName("count")]
    public long Count { get; set; }

    /// <summary>Known values: <c>0</c>. Others may appear.</summary>
    [JsonPropertyName("fit")]
    public double Fit { get; set; }

    /// <summary>Known values: <c>0</c>. Others may appear.</summary>
    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    /// <summary>Known values: <c>NO_MATCH</c>. Others may appear.</summary>
    [JsonPropertyName("organisation_match")]
    public string OrganisationMatch { get; set; } = null!;

    /// <summary>Known values: <c>NO_MATCH</c>. Others may appear.</summary>
    [JsonPropertyName("premise_match")]
    public string PremiseMatch { get; set; } = null!;

    /// <summary>Known values: <c>NO_MATCH</c>. Others may appear.</summary>
    [JsonPropertyName("postcode_match")]
    public string PostcodeMatch { get; set; } = null!;

    /// <summary>Known values: <c>NO_MATCH</c>. Others may appear.</summary>
    [JsonPropertyName("thoroughfare_match")]
    public string ThoroughfareMatch { get; set; } = null!;

    /// <summary>Known values: <c>NO_MATCH</c>. Others may appear.</summary>
    [JsonPropertyName("locality_match")]
    public string LocalityMatch { get; set; } = null!;

    /// <summary>Known values: <c>NO_MATCH</c>. Others may appear.</summary>
    [JsonPropertyName("post_town_match")]
    public string PostTownMatch { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
