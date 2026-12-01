// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>Postcode Response</summary>
public sealed class PostcodeResponse
{
    /// <summary>All addresses listed at the postcode.</summary>
    [JsonPropertyName("result")]
    [JsonConverter(typeof(Json.LenientListConverter<AddressListItem>))]
    public IReadOnlyList<AddressListItem> Result { get; set; } = [];

    /// <summary>Known values: <c>2000</c>. Others may appear.</summary>
    [JsonPropertyName("code")]
    public long Code { get; set; }

    /// <summary>Known values: <c>Success</c>. Others may appear.</summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;

    [JsonPropertyName("page")]
    public long Page { get; set; }

    [JsonPropertyName("limit")]
    public long Limit { get; set; }

    [JsonPropertyName("total")]
    public long Total { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
