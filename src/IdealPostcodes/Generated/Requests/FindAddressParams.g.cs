// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using IdealPostcodes.Http;

namespace IdealPostcodes;

/// <summary>Query parameters for <c>FindAddressAsync</c>.</summary>
public sealed class FindAddressParams
{
    /// <summary>Address Query</summary>
    public string? Query { get; set; }

    /// <summary>Filter by Dataset</summary>
    public IReadOnlyList<string>? Dataset { get; set; }

    /// <summary>Context</summary>
    public string? Context { get; set; }

    /// <summary>Limit</summary>
    public int? Limit { get; set; }

    /// <summary>Bias by Geolocation</summary>
    public string? BiasLonlat { get; set; }

    /// <summary>Bias by Geolocation of IP Known values: <c>true</c>.</summary>
    public string? BiasIp { get; set; }

    /// <summary>Filter by Bounding Box</summary>
    public string? Box { get; set; }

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

    /// <summary>Filter by postal code</summary>
    public string? PostalCode { get; set; }

    /// <summary>Filter by postal code prefix</summary>
    public string? PostalCode2 { get; set; }

    /// <summary>Filter by short postal code</summary>
    public string? PostalCode3 { get; set; }

    /// <summary>Filter by city</summary>
    public string? City { get; set; }

    /// <summary>Filter by state</summary>
    public string? State { get; set; }

    /// <summary>Filter by state code</summary>
    public string? StateCode { get; set; }

    /// <summary>Bias by postal code</summary>
    public string? BiasPostalCode { get; set; }

    /// <summary>Bias by postal code prefix</summary>
    public string? BiasPostalCode2 { get; set; }

    /// <summary>Bias by short postal code</summary>
    public string? BiasPostalCode3 { get; set; }

    /// <summary>Bias by city</summary>
    public string? BiasCity { get; set; }

    /// <summary>Bias by state</summary>
    public string? BiasState { get; set; }

    /// <summary>Bias by state code</summary>
    public string? BiasStateCode { get; set; }

    /// <summary>Filter by PO Box Known values: <c>true</c>, <c>false</c>.</summary>
    public string? IsPobox { get; set; }

    /// <summary>Filter by business address Known values: <c>true</c>, <c>false</c>.</summary>
    public string? IsBusiness { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("query", Query);
        query.Add("dataset", Dataset);
        query.Add("context", Context);
        query.Add("limit", Limit);
        query.Add("bias_lonlat", BiasLonlat);
        query.Add("bias_ip", BiasIp);
        query.Add("box", Box);
        query.Add("postcode_outward", PostcodeOutward);
        query.Add("postcode", Postcode);
        query.Add("postcode_area", PostcodeArea);
        query.Add("postcode_sector", PostcodeSector);
        query.Add("post_town", PostTown);
        query.Add("uprn", Uprn);
        query.Add("country", Country);
        query.Add("postcode_type", PostcodeType);
        query.Add("su_organisation_indicator", SuOrganisationIndicator);
        query.Add("bias_postcode_outward", BiasPostcodeOutward);
        query.Add("bias_postcode", BiasPostcode);
        query.Add("bias_postcode_area", BiasPostcodeArea);
        query.Add("bias_postcode_sector", BiasPostcodeSector);
        query.Add("bias_post_town", BiasPostTown);
        query.Add("bias_thoroughfare", BiasThoroughfare);
        query.Add("bias_country", BiasCountry);
        query.Add("postal_code", PostalCode);
        query.Add("postal_code_2", PostalCode2);
        query.Add("postal_code_3", PostalCode3);
        query.Add("city", City);
        query.Add("state", State);
        query.Add("state_code", StateCode);
        query.Add("bias_postal_code", BiasPostalCode);
        query.Add("bias_postal_code_2", BiasPostalCode2);
        query.Add("bias_postal_code_3", BiasPostalCode3);
        query.Add("bias_city", BiasCity);
        query.Add("bias_state", BiasState);
        query.Add("bias_state_code", BiasStateCode);
        query.Add("is_pobox", IsPobox);
        query.Add("is_business", IsBusiness);
    }
}
