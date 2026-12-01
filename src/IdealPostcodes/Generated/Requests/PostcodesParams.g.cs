// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using IdealPostcodes.Http;

namespace IdealPostcodes;

/// <summary>Query parameters for <c>PostcodesAsync</c>.</summary>
public sealed class PostcodesParams
{
    /// <summary>Restrict Result Fields</summary>
    public string? Filter { get; set; }

    /// <summary>Page</summary>
    public int? Page { get; set; }

    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    /// <summary>Remove Organisation Known values: <c>true</c>.</summary>
    public string? RemoveOrganisation { get; set; }

    /// <summary>Filter by Dataset</summary>
    public IReadOnlyList<string>? Dataset { get; set; }

    /// <summary>Context</summary>
    public string? Context { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("filter", Filter);
        query.Add("page", Page);
        query.Add("tags", Tags);
        query.Add("remove_organisation", RemoveOrganisation);
        query.Add("dataset", Dataset);
        query.Add("context", Context);
    }
}
