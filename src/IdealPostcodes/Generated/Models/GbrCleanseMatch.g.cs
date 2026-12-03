// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>Address Match</summary>
public sealed class GbrCleanseMatch : ICleanseResponseResult
{
    /// <summary>Originally submitted query</summary>
    [JsonPropertyName("query")]
    public string Query { get; set; } = null!;

    /// <summary>Nearest matching address</summary>
    [JsonPropertyName("match")]
    [JsonConverter(typeof(Json.LenientObjectConverter<Address>))]
    public Address Match { get; set; } = null!;

    /// <summary>The number of addresses we matched to the input. We return the closest match by default.</summary>
    [JsonPropertyName("count")]
    public long Count { get; set; }

    /// <summary>A score represented as a number between 1 and 0. Fit compares the address elements present in your query against the matching address elements. It does not incorporate elements you have not presented in the score. A partial address (e.g. 12 Pye Green Road) will have a fit of 1 even though it is missing post town and postcode. Its confidence score will be less than 1, however, because it is missing some crucial elements.</summary>
    [JsonPropertyName("fit")]
    public double Fit { get; set; }

    /// <summary>A confidence score represented as a number between 1 and 0. 1 indicates a full match. 0 indicates no complete matching elements.</summary>
    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    /// <summary>Match indicator for the organisation Known values: <c>FULL</c>, <c>PARTIAL</c>, <c>INCORRECT</c>, <c>MISSING</c>, <c>NA</c>. Others may appear.</summary>
    [JsonPropertyName("organisation_match")]
    public string OrganisationMatch { get; set; } = null!;

    /// <summary>Match indicator for the premise Known values: <c>FULL</c>, <c>PARTIAL</c>, <c>INCORRECT</c>, <c>MISSING</c>, <c>NA</c>. Others may appear.</summary>
    [JsonPropertyName("premise_match")]
    public string PremiseMatch { get; set; } = null!;

    /// <summary>Match indicator for the postcode Known values: <c>FULL</c>, <c>PARTIAL</c>, <c>INCORRECT</c>, <c>MISSING</c>, <c>NA</c>. Others may appear.</summary>
    [JsonPropertyName("postcode_match")]
    public string PostcodeMatch { get; set; } = null!;

    /// <summary>Match indicator for the street Known values: <c>FULL</c>, <c>PARTIAL</c>, <c>INCORRECT</c>, <c>MISSING</c>, <c>NA</c>. Others may appear.</summary>
    [JsonPropertyName("thoroughfare_match")]
    public string ThoroughfareMatch { get; set; } = null!;

    /// <summary>Match indicator for the locality Known values: <c>FULL</c>, <c>PARTIAL</c>, <c>INCORRECT</c>, <c>MISSING</c>, <c>NA</c>. Others may appear.</summary>
    [JsonPropertyName("locality_match")]
    public string LocalityMatch { get; set; } = null!;

    /// <summary>Match indicator for the post_town Known values: <c>FULL</c>, <c>PARTIAL</c>, <c>INCORRECT</c>, <c>MISSING</c>, <c>NA</c>. Others may appear.</summary>
    [JsonPropertyName("post_town_match")]
    public string PostTownMatch { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
