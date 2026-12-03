// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>AutocompleteResponseResult</summary>
public sealed class AutocompleteResult
{
    /// <summary>UK hits (the default <c>GBR</c> context) take the UK Address Suggestion shape, with <c>udprn</c>, optional <c>umprn</c> and populated <c>urls</c>. Hits in other contexts take the Address Suggestion shape, whose <c>urls</c> is empty.</summary>
    [JsonPropertyName("hits")]
    [JsonConverter(typeof(Json.LenientListConverter<IAutocompleteResultHit>))]
    public IReadOnlyList<IAutocompleteResultHit> Hits { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
