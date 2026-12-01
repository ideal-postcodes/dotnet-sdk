// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using IdealPostcodes.Json;

namespace IdealPostcodes;

/// <summary>One of 2 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>AddressSuggestion</c>, <c>UkAddressSuggestion</c>.
/// </remarks>
[JsonConverter(typeof(AutocompleteResultHitConverter))]
public interface IAutocompleteResultHit
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    string Id { get; }

    /// <summary>Address Suggestion to be displayed to the user</summary>
    string Suggestion { get; }
}

internal sealed class AutocompleteResultHitConverter : JsonConverter<IAutocompleteResultHit>
{
    public override IAutocompleteResultHit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Has(value, "id", "suggestion", "udprn", "urls"))
        {
            return Union.Read(value, JsonContext.Default.UkAddressSuggestion);
        }

        return Union.Read(value, JsonContext.Default.AddressSuggestion);
    }

    public override void Write(Utf8JsonWriter writer, IAutocompleteResultHit value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case AddressSuggestion variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.AddressSuggestion);
                break;
            case UkAddressSuggestion variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.UkAddressSuggestion);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a AutocompleteResultHit variant.");
        }
    }
}
