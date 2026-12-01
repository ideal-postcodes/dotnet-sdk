// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>AddressResponseResult</summary>
public sealed class AddressResult
{
    /// <summary>List of matching addresses</summary>
    [JsonPropertyName("hits")]
    [JsonConverter(typeof(Json.LenientListConverter<AddressListItem>))]
    public IReadOnlyList<AddressListItem> Hits { get; set; } = [];

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    [JsonPropertyName("page")]
    public int Page { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
