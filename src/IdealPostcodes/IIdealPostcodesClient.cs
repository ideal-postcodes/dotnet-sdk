namespace IdealPostcodes;

public partial interface IIdealPostcodesClient
{
    /// <summary>
    /// The addresses at a postcode. An unknown postcode returns no addresses and the API's closest
    /// matching postcodes instead of throwing. Other errors still throw.
    /// </summary>
    /// <param name="postcode">The postcode, such as <c>BR8 7RE</c>.</param>
    /// <param name="query">Query parameters, as for <see cref="PostcodesAsync"/>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.ideal-postcodes.co.uk/docs/sdks/dotnet/postcode-lookup">Postcode lookup</seealso>
    Task<PostcodeLookup> LookupAsync(string postcode, PostcodesParams? query = null, CancellationToken cancellationToken = default);
}
