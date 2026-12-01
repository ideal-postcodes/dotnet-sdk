using System.Text.Json;

namespace IdealPostcodes;

/// <summary>
/// The result of <see cref="IdealPostcodesClient.LookupAsync"/>: the addresses at a postcode, or the
/// API's suggestions when the postcode is not found.
/// </summary>
public sealed class PostcodeLookup
{
    private PostcodeLookup(bool found, IReadOnlyList<AddressListItem> addresses, IReadOnlyList<string> suggestions, long total)
    {
        Found = found;
        Addresses = addresses;
        Suggestions = suggestions;
        Total = total;
    }

    /// <summary>Whether the postcode exists.</summary>
    public bool Found { get; }

    /// <summary>The addresses on this page; empty when the postcode is not found.</summary>
    public IReadOnlyList<AddressListItem> Addresses { get; }

    /// <summary>The closest matching postcodes when the postcode is not found; otherwise empty.</summary>
    public IReadOnlyList<string> Suggestions { get; }

    /// <summary>Addresses at the postcode across all pages; 0 when the postcode is not found.</summary>
    public long Total { get; }

    internal static PostcodeLookup FromResponse(PostcodeResponse response) =>
        new(true, response.Result ?? [], [], response.Total);

    internal static PostcodeLookup NotFound(ApiException exception) =>
        new(false, [], ReadSuggestions(exception.Body), 0);

    private static string[] ReadSuggestions(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("suggestions", out var list)
                || list.ValueKind != JsonValueKind.Array)
            {
                return [];
            }

            return list.EnumerateArray()
                .Where(item => item.ValueKind == JsonValueKind.String)
                .Select(item => item.GetString()!)
                .ToArray();
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
