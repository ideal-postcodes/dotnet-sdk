// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using IdealPostcodes.Json;

namespace IdealPostcodes;

/// <summary>One of 2 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>GbrCleanseMatch</c>, <c>GbrCleanseNoMatch</c>.
/// </remarks>
[JsonConverter(typeof(CleanseResponseResultConverter))]
public interface ICleanseResponseResult
{
    /// <summary>Originally submitted query</summary>
    string Query { get; }

    /// <summary>The number of addresses we matched to the input. We return the closest match by default.</summary>
    long Count { get; }

    /// <summary>A score represented as a number between 1 and 0. Fit compares the address elements present in your query against the matching address elements. It does not incorporate elements you have not presented in the score. A partial address (e.g. 12 Pye Green Road) will have a fit of 1 even though it is missing post town and postcode. Its confidence score will be less than 1, however, because it is missing some crucial elements.</summary>
    double Fit { get; }

    /// <summary>A confidence score represented as a number between 1 and 0. 1 indicates a full match. 0 indicates no complete matching elements.</summary>
    double Confidence { get; }

    /// <summary>Match indicator for the organisation</summary>
    string OrganisationMatch { get; }

    /// <summary>Match indicator for the premise</summary>
    string PremiseMatch { get; }

    /// <summary>Match indicator for the postcode</summary>
    string PostcodeMatch { get; }

    /// <summary>Match indicator for the street</summary>
    string ThoroughfareMatch { get; }

    /// <summary>Match indicator for the locality</summary>
    string LocalityMatch { get; }

    /// <summary>Match indicator for the post_town</summary>
    string PostTownMatch { get; }
}

internal sealed class CleanseResponseResultConverter : JsonConverter<ICleanseResponseResult>
{
    public override ICleanseResponseResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Matches(value, "match", (object?)null))
        {
            return Union.Read(value, JsonContext.Default.GbrCleanseNoMatch);
        }

        return Union.Read(value, JsonContext.Default.GbrCleanseMatch);
    }

    public override void Write(Utf8JsonWriter writer, ICleanseResponseResult value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case GbrCleanseMatch variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.GbrCleanseMatch);
                break;
            case GbrCleanseNoMatch variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.GbrCleanseNoMatch);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a CleanseResponseResult variant.");
        }
    }
}
