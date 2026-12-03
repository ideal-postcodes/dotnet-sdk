// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>UK Address Suggestion</summary>
/// <remarks>
/// Represents a possible address given an autocomplete query.
///
/// UK Address Suggestions will return a UDPRN attribute if it references a deliverable endpoint found on Royal Mail's Postcode Address File dataset.
///
/// UK Address Suggestions will return a UMPRN if it references a multiple occupancy premise found on Royal Mail's Multiple Residence dataset.
/// </remarks>
public sealed class UkAddressSuggestion : IAutocompleteResultHit
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Address suggestion for a given query.</summary>
    [JsonPropertyName("suggestion")]
    public string Suggestion { get; set; } = null!;

    /// <summary>UDPRN stands for 'Unique Delivery Point Reference Number'. Royal Mail assigns a unique UDPRN code for each premise on PAF. Simple, unique reference number for each Delivery Point. Unlikely to be reused when an address expires.</summary>
    [JsonPropertyName("udprn")]
    public int Udprn { get; set; }

    /// <summary>Optionally returned field, representing the UMPRN of a Multiple Residence household</summary>
    [JsonPropertyName("umprn")]
    public int? Umprn { get; set; }

    /// <summary>URLs</summary>
    [JsonPropertyName("urls")]
    [JsonConverter(typeof(Json.LenientObjectConverter<UkAddressSuggestionUrls>))]
    public UkAddressSuggestionUrls Urls { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
