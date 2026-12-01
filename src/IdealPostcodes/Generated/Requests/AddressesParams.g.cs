// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using IdealPostcodes.Http;

namespace IdealPostcodes;

/// <summary>Query parameters for <c>AddressesAsync</c>.</summary>
public sealed class AddressesParams
{
    /// <summary>Specifies the address to query.</summary>
    public string? Query { get; set; }

    /// <summary>Limit</summary>
    public int? Limit { get; set; }

    /// <summary>Page</summary>
    public int? Page { get; set; }

    /// <summary>Restrict Result Fields</summary>
    public string? Filter { get; set; }

    /// <summary>Longitude</summary>
    public double? Lon { get; set; }

    /// <summary>Latitude</summary>
    public double? Lat { get; set; }

    /// <summary>Filter by Outward Code</summary>
    public string? PostcodeOutward { get; set; }

    /// <summary>Filter by postcode Restrict result set to matching postcodes only. Can be combined with query to perform a postcode and building number or name search.</summary>
    public string? Postcode { get; set; }

    /// <summary>Filter by Postcode Area</summary>
    public string? PostcodeArea { get; set; }

    /// <summary>Filter by Postcode Sector</summary>
    public string? PostcodeSector { get; set; }

    /// <summary>Filter by Town or City</summary>
    public string? PostTown { get; set; }

    /// <summary>Filter by UPRN</summary>
    public long? Uprn { get; set; }

    /// <summary>Filter by country</summary>
    public string? Country { get; set; }

    /// <summary>Filter by Postcode Type</summary>
    public string? PostcodeType { get; set; }

    /// <summary>Filter by Organisation Indicator</summary>
    public string? SuOrganisationIndicator { get; set; }

    /// <summary>Filter by Bounding Box</summary>
    public string? Box { get; set; }

    /// <summary>Bias by Outward Code Boosts addresses with a matching outward code. The outward code is the first half of a postcode. For instance, the outward code of <c>SW1A 2AA</c> is <c>SW1A</c>.</summary>
    public string? BiasPostcodeOutward { get; set; }

    /// <summary>Bias by postcode Boost addresses which match postcode. Can be combined with query to perform a postcode and building number or name search.</summary>
    public string? BiasPostcode { get; set; }

    /// <summary>Bias by Postcode Area</summary>
    public string? BiasPostcodeArea { get; set; }

    /// <summary>Bias by Postcode Sector</summary>
    public string? BiasPostcodeSector { get; set; }

    /// <summary>Bias by Town or City</summary>
    public string? BiasPostTown { get; set; }

    /// <summary>Bias by Street</summary>
    public string? BiasThoroughfare { get; set; }

    /// <summary>Bias by Country</summary>
    public string? BiasCountry { get; set; }

    /// <summary>Bias by Geolocation</summary>
    public string? BiasLonlat { get; set; }

    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    /// <summary>Remove Organisation Known values: <c>true</c>.</summary>
    public string? RemoveOrganisation { get; set; }

    /// <summary>Filter by Dataset</summary>
    public IReadOnlyList<string>? Dataset { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("query", Query);
        query.Add("limit", Limit);
        query.Add("page", Page);
        query.Add("filter", Filter);
        query.Add("lon", Lon);
        query.Add("lat", Lat);
        query.Add("postcode_outward", PostcodeOutward);
        query.Add("postcode", Postcode);
        query.Add("postcode_area", PostcodeArea);
        query.Add("postcode_sector", PostcodeSector);
        query.Add("post_town", PostTown);
        query.Add("uprn", Uprn);
        query.Add("country", Country);
        query.Add("postcode_type", PostcodeType);
        query.Add("su_organisation_indicator", SuOrganisationIndicator);
        query.Add("box", Box);
        query.Add("bias_postcode_outward", BiasPostcodeOutward);
        query.Add("bias_postcode", BiasPostcode);
        query.Add("bias_postcode_area", BiasPostcodeArea);
        query.Add("bias_postcode_sector", BiasPostcodeSector);
        query.Add("bias_post_town", BiasPostTown);
        query.Add("bias_thoroughfare", BiasThoroughfare);
        query.Add("bias_country", BiasCountry);
        query.Add("bias_lonlat", BiasLonlat);
        query.Add("tags", Tags);
        query.Add("remove_organisation", RemoveOrganisation);
        query.Add("dataset", Dataset);
    }
}
