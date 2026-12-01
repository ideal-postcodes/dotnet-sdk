// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using IdealPostcodes.Http;

namespace IdealPostcodes;

/// <summary>Query parameters for <c>AddressCleanseAsync</c>.</summary>
public sealed class AddressCleanseParams
{
    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    /// <summary>Remove Organisation Known values: <c>true</c>.</summary>
    public string? RemoveOrganisation { get; set; }

    /// <summary>Identify the country of the address to cleanse. Defaults to UK (GBR)</summary>
    public string? Context { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("tags", Tags);
        query.Add("remove_organisation", RemoveOrganisation);
        query.Add("context", Context);
    }
}
