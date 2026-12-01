// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace IdealPostcodes;

/// <summary>Address (list endpoints)</summary>
/// <remarks>
/// A single address, as returned by the postcode and address list endpoints. Every other endpoint returns <c>Address</c>, the same set of fields with <c>native</c> on every record.
///
/// The standard Ideal Postcodes address. Its fields follow the layout UK address databases typically use, and much of it reflects Royal Mail's Postcode Address File, the UK's primary address database.
///
/// The API converts non-UK addresses into the same UK layout so they insert into a standard address database.
///
/// Pay attention to the address lines (<c>line_1</c>, <c>line_2</c> and <c>line_3</c>), post town, postcode, county and country. Together they are all you need to identify an address uniquely, in the UK or as an international address.
///
/// For international addresses, cities map to <c>post_town</c> and states map to <c>county</c>.
///
/// Addresses from AddressBase (<c>ab</c>, <c>abp</c>) and non-UK datasets also carry a <c>native</c> object: the raw record from its source dataset, with local detail the standard fields cannot hold. It is never returned for the Royal Mail PAF family (<c>paf</c>, <c>mr</c>, <c>nyb</c>, <c>pafa</c>, <c>pafw</c>) on these two endpoints. E.g.
///
/// - ECAD records say whether an address sits in a Gaeltacht (Irish-speaking) district and whether the building is residential or commercial
/// - USPS records carry the carrier route and congressional district
/// - Kadaster records carry the floor area, year of completion and use (residential, office, retail)
/// </remarks>
public sealed class AddressListItem
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Indicates the provenance of an address. Known values: <c>paf</c>, <c>pafw</c>, <c>pafa</c>, <c>mr</c>, <c>nyb</c>, <c>usps</c>, <c>ecaf</c>, <c>ecad</c>, <c>ab</c>, <c>abp</c>, <c>herewe</c>, <c>heret</c>, <c>heresa</c>, <c>hereo</c>, <c>herena</c>, <c>heremeas</c>, <c>heremea</c>, <c>herem</c>, <c>herei</c>, <c>herehk</c>, <c>hereee</c>, <c>hereap</c>, <c>gnaf</c>, <c>kadaster</c>, <c>kartverket</c>, <c>sdfi</c>, <c>cannar</c>, <c>fodbosa</c>, <c>mois</c>, <c>upujp</c>, <c>bev</c>, <c>ban</c>, <c>swt</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>GBR</c>, <c>IMN</c>, <c>JEY</c>, <c>GGY</c>, <c>USA</c>, <c>PRI</c>, <c>GUM</c>, <c>IRL</c>, <c>VAT</c>, <c>FRA</c>, <c>GRL</c>, <c>NLD</c>, <c>LUX</c>, <c>AUT</c>, <c>GIB</c>, <c>LIE</c>, <c>FIN</c>, <c>ISL</c>, <c>CHE</c>, <c>PRT</c>, <c>BEL</c>, <c>MCO</c>, <c>ITA</c>, <c>FRO</c>, <c>NOR</c>, <c>DNK</c>, <c>SMR</c>, <c>MLT</c>, <c>AND</c>, <c>SWE</c>, <c>DEU</c>, <c>ESP</c>, <c>SJM</c>, <c>BRN</c>, <c>IDN</c>, <c>KHM</c>, <c>MMR</c>, <c>MYS</c>, <c>PHL</c>, <c>SGP</c>, <c>THA</c>, <c>TLS</c>, <c>VNM</c>, <c>ALB</c>, <c>ARM</c>, <c>AZE</c>, <c>BGR</c>, <c>BIH</c>, <c>BLR</c>, <c>CYP</c>, <c>CZE</c>, <c>EST</c>, <c>GEO</c>, <c>GRC</c>, <c>HRV</c>, <c>HUN</c>, <c>KAZ</c>, <c>KGZ</c>, <c>LTU</c>, <c>LVA</c>, <c>MDA</c>, <c>MKD</c>, <c>MNE</c>, <c>POL</c>, <c>ROU</c>, <c>RUS</c>, <c>SRB</c>, <c>SVK</c>, <c>SVN</c>, <c>TUR</c>, <c>UKR</c>, <c>UZB</c>, <c>XKX</c>, <c>HKG</c>, <c>BGD</c>, <c>IND</c>, <c>LKA</c>, <c>MAC</c>, <c>AGO</c>, <c>ARE</c>, <c>BFA</c>, <c>BHR</c>, <c>BWA</c>, <c>CMR</c>, <c>EGY</c>, <c>GHA</c>, <c>ISR</c>, <c>JOR</c>, <c>KEN</c>, <c>KWT</c>, <c>LBN</c>, <c>LSO</c>, <c>MAR</c>, <c>MOZ</c>, <c>MUS</c>, <c>MYT</c>, <c>NAM</c>, <c>NGA</c>, <c>OMN</c>, <c>QAT</c>, <c>REU</c>, <c>SAU</c>, <c>SEN</c>, <c>SWZ</c>, <c>TUN</c>, <c>ZAF</c>, <c>ZMB</c>, <c>ZWE</c>, <c>BHS</c>, <c>BLZ</c>, <c>BMU</c>, <c>CAN</c>, <c>CRI</c>, <c>CYM</c>, <c>DOM</c>, <c>GTM</c>, <c>HND</c>, <c>HTI</c>, <c>JAM</c>, <c>MEX</c>, <c>NIC</c>, <c>PAN</c>, <c>SLV</c>, <c>VGB</c>, <c>AUS</c>, <c>CCK</c>, <c>CXR</c>, <c>FJI</c>, <c>NCL</c>, <c>NFK</c>, <c>NZL</c>, <c>PYF</c>, <c>TON</c>, <c>VUT</c>, <c>ABW</c>, <c>ARG</c>, <c>BLM</c>, <c>BOL</c>, <c>BRA</c>, <c>BRB</c>, <c>CHL</c>, <c>COL</c>, <c>CUW</c>, <c>DMA</c>, <c>ECU</c>, <c>GLP</c>, <c>GUF</c>, <c>GUY</c>, <c>MAF</c>, <c>MTQ</c>, <c>PER</c>, <c>PRY</c>, <c>SUR</c>, <c>TTO</c>, <c>URY</c>, <c>VEN</c>, <c>TWN</c>, <c>CHN</c>, <c>JPN</c>, <c>KOR</c>, <c>LAO</c>, <c>MNG</c>, <c>PNG</c>, <c>PRK</c>, <c>SLB</c>, <c>TJK</c>, <c>TKM</c>, <c>BTN</c>, <c>IOT</c>, <c>MDV</c>, <c>NPL</c>, <c>PAK</c>, <c>AFG</c>, <c>BDI</c>, <c>BEN</c>, <c>CAF</c>, <c>CIV</c>, <c>COD</c>, <c>COG</c>, <c>COM</c>, <c>CPV</c>, <c>DJI</c>, <c>DZA</c>, <c>ERI</c>, <c>ESH</c>, <c>ETH</c>, <c>GAB</c>, <c>GIN</c>, <c>GMB</c>, <c>GNB</c>, <c>GNQ</c>, <c>IRN</c>, <c>IRQ</c>, <c>LBR</c>, <c>LBY</c>, <c>MDG</c>, <c>MLI</c>, <c>MRT</c>, <c>MWI</c>, <c>NER</c>, <c>RWA</c>, <c>SHN</c>, <c>SLE</c>, <c>SOM</c>, <c>SSD</c>, <c>STP</c>, <c>SYC</c>, <c>TCD</c>, <c>TGO</c>, <c>TZA</c>, <c>UGA</c>, <c>SDN</c>, <c>SYR</c>, <c>YEM</c>, <c>CUB</c>, <c>SPM</c>, <c>TCA</c>, <c>COK</c>, <c>KIR</c>, <c>NIU</c>, <c>NRU</c>, <c>PCN</c>, <c>TKL</c>, <c>TUV</c>, <c>WLF</c>, <c>WSM</c>, <c>AIA</c>, <c>ATG</c>, <c>BES</c>, <c>FLK</c>, <c>GRD</c>, <c>KNA</c>, <c>LCA</c>, <c>MSR</c>, <c>SGS</c>, <c>SXM</c>, <c>VCT</c>, <c>ASM</c>, <c>FSM</c>, <c>MHL</c>, <c>MNP</c>, <c>PLW</c>, <c>VIR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>GB</c>, <c>IM</c>, <c>JE</c>, <c>GG</c>, <c>US</c>, <c>PR</c>, <c>GU</c>, <c>IE</c>, <c>VA</c>, <c>FR</c>, <c>GL</c>, <c>NL</c>, <c>LU</c>, <c>AT</c>, <c>GI</c>, <c>LI</c>, <c>FI</c>, <c>IS</c>, <c>CH</c>, <c>PT</c>, <c>BE</c>, <c>MC</c>, <c>IT</c>, <c>FO</c>, <c>NO</c>, <c>DK</c>, <c>SM</c>, <c>MT</c>, <c>AD</c>, <c>SE</c>, <c>DE</c>, <c>ES</c>, <c>SJ</c>, <c>BS</c>, <c>BZ</c>, <c>BM</c>, <c>CA</c>, <c>CR</c>, <c>KY</c>, <c>DO</c>, <c>GT</c>, <c>HN</c>, <c>HT</c>, <c>JM</c>, <c>MX</c>, <c>NI</c>, <c>PA</c>, <c>SV</c>, <c>VG</c>, <c>AU</c>, <c>CC</c>, <c>CX</c>, <c>FJ</c>, <c>NC</c>, <c>NF</c>, <c>NZ</c>, <c>PF</c>, <c>TO</c>, <c>VU</c>, <c>AW</c>, <c>AR</c>, <c>BL</c>, <c>BO</c>, <c>BR</c>, <c>BB</c>, <c>CL</c>, <c>CO</c>, <c>CW</c>, <c>DM</c>, <c>EC</c>, <c>GP</c>, <c>GD</c>, <c>GF</c>, <c>GY</c>, <c>MF</c>, <c>MQ</c>, <c>PE</c>, <c>PY</c>, <c>SR</c>, <c>TT</c>, <c>UY</c>, <c>VE</c>, <c>TW</c>, <c>BN</c>, <c>ID</c>, <c>KH</c>, <c>MM</c>, <c>MY</c>, <c>PH</c>, <c>SG</c>, <c>TH</c>, <c>TL</c>, <c>VN</c>, <c>AL</c>, <c>AM</c>, <c>AZ</c>, <c>BG</c>, <c>BA</c>, <c>BY</c>, <c>CY</c>, <c>CZ</c>, <c>EE</c>, <c>GE</c>, <c>GR</c>, <c>HR</c>, <c>HU</c>, <c>KZ</c>, <c>KG</c>, <c>XK</c>, <c>LT</c>, <c>LV</c>, <c>MD</c>, <c>MK</c>, <c>ME</c>, <c>PL</c>, <c>RO</c>, <c>RU</c>, <c>RS</c>, <c>SK</c>, <c>SI</c>, <c>TR</c>, <c>UA</c>, <c>UZ</c>, <c>HK</c>, <c>BD</c>, <c>IN</c>, <c>LK</c>, <c>MO</c>, <c>AO</c>, <c>AE</c>, <c>BF</c>, <c>BH</c>, <c>BW</c>, <c>CM</c>, <c>EG</c>, <c>GH</c>, <c>IL</c>, <c>JO</c>, <c>KE</c>, <c>KW</c>, <c>LB</c>, <c>LS</c>, <c>MA</c>, <c>MZ</c>, <c>MU</c>, <c>YT</c>, <c>NA</c>, <c>NG</c>, <c>OM</c>, <c>QA</c>, <c>RE</c>, <c>SA</c>, <c>SN</c>, <c>SZ</c>, <c>TN</c>, <c>ZA</c>, <c>ZM</c>, <c>ZW</c>, <c>CN</c>, <c>JP</c>, <c>KR</c>, <c>LA</c>, <c>MN</c>, <c>PG</c>, <c>KP</c>, <c>SB</c>, <c>TJ</c>, <c>TM</c>, <c>BT</c>, <c>IO</c>, <c>MV</c>, <c>NP</c>, <c>PK</c>, <c>AF</c>, <c>BI</c>, <c>BJ</c>, <c>CF</c>, <c>CI</c>, <c>CD</c>, <c>CG</c>, <c>KM</c>, <c>CV</c>, <c>DJ</c>, <c>DZ</c>, <c>ER</c>, <c>EH</c>, <c>ET</c>, <c>GA</c>, <c>GN</c>, <c>GM</c>, <c>GW</c>, <c>GQ</c>, <c>IR</c>, <c>IQ</c>, <c>LR</c>, <c>LY</c>, <c>MG</c>, <c>ML</c>, <c>MR</c>, <c>MW</c>, <c>NE</c>, <c>RW</c>, <c>SH</c>, <c>SL</c>, <c>SO</c>, <c>SS</c>, <c>ST</c>, <c>SC</c>, <c>TD</c>, <c>TG</c>, <c>TZ</c>, <c>UG</c>, <c>SD</c>, <c>SY</c>, <c>YE</c>, <c>CU</c>, <c>PM</c>, <c>TC</c>, <c>CK</c>, <c>KI</c>, <c>NU</c>, <c>NR</c>, <c>PN</c>, <c>TK</c>, <c>TV</c>, <c>WF</c>, <c>WS</c>, <c>AI</c>, <c>AG</c>, <c>BQ</c>, <c>FK</c>, <c>KN</c>, <c>LC</c>, <c>MS</c>, <c>GS</c>, <c>SX</c>, <c>VC</c>, <c>AS</c>, <c>FM</c>, <c>MH</c>, <c>MP</c>, <c>PW</c>, <c>VI</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>United Kingdom</c>, <c>England</c>, <c>Scotland</c>, <c>Wales</c>, <c>Northern Ireland</c>, <c>Isle of Man</c>, <c>Jersey</c>, <c>Guernsey</c>, <c>Channel Islands</c>, <c>Guam</c>, <c>United States</c>, <c>Puerto Rico</c>, <c>Ireland</c>, <c>Vatican City</c>, <c>France</c>, <c>Greenland</c>, <c>Netherlands</c>, <c>Luxembourg</c>, <c>Austria</c>, <c>Gibraltar</c>, <c>Liechtenstein</c>, <c>Finland</c>, <c>Iceland</c>, <c>Switzerland</c>, <c>Portugal</c>, <c>Belgium</c>, <c>Monaco</c>, <c>Italy</c>, <c>Faroe Islands</c>, <c>Norway</c>, <c>Denmark</c>, <c>San Marino</c>, <c>Malta</c>, <c>Andorra</c>, <c>Sweden</c>, <c>Germany</c>, <c>Spain</c>, <c>Svalbard and Jan Mayen</c>, <c>Bahamas</c>, <c>Belize</c>, <c>Bermuda</c>, <c>Canada</c>, <c>Costa Rica</c>, <c>Cayman Islands</c>, <c>Dominican Republic</c>, <c>Guatemala</c>, <c>Honduras</c>, <c>Haiti</c>, <c>Jamaica</c>, <c>Mexico</c>, <c>Nicaragua</c>, <c>Panama</c>, <c>El Salvador</c>, <c>British Virgin Islands</c>, <c>Australia</c>, <c>Cocos (Keeling) Islands</c>, <c>Christmas Island</c>, <c>Fiji</c>, <c>New Caledonia</c>, <c>Norfolk Island</c>, <c>New Zealand</c>, <c>French Polynesia</c>, <c>Tonga</c>, <c>Vanuatu</c>, <c>Aruba</c>, <c>Argentina</c>, <c>Saint Barthélemy</c>, <c>Bolivia</c>, <c>Brazil</c>, <c>Barbados</c>, <c>Chile</c>, <c>Colombia</c>, <c>Curaçao</c>, <c>Dominica</c>, <c>Ecuador</c>, <c>Guadeloupe</c>, <c>Grenada</c>, <c>French Guiana</c>, <c>Guyana</c>, <c>Saint Martin (French part)</c>, <c>Martinique</c>, <c>Peru</c>, <c>Paraguay</c>, <c>Suriname</c>, <c>Trinidad and Tobago</c>, <c>Uruguay</c>, <c>Venezuela</c>, <c>Taiwan</c>, <c>Brunei Darussalam</c>, <c>Indonesia</c>, <c>Cambodia</c>, <c>Myanmar</c>, <c>Malaysia</c>, <c>Philippines</c>, <c>Singapore</c>, <c>Thailand</c>, <c>Timor-Leste</c>, <c>Vietnam</c>, <c>Albania</c>, <c>Armenia</c>, <c>Azerbaijan</c>, <c>Bulgaria</c>, <c>Bosnia and Herzegovina</c>, <c>Belarus</c>, <c>Cyprus</c>, <c>Czech Republic</c>, <c>Estonia</c>, <c>Georgia</c>, <c>Greece</c>, <c>Croatia</c>, <c>Hungary</c>, <c>Kazakhstan</c>, <c>Kyrgyzstan</c>, <c>Kosovo</c>, <c>Lithuania</c>, <c>Latvia</c>, <c>Moldova</c>, <c>North Macedonia</c>, <c>Montenegro</c>, <c>Poland</c>, <c>Romania</c>, <c>Russia</c>, <c>Serbia</c>, <c>Slovakia</c>, <c>Slovenia</c>, <c>Turkey</c>, <c>Ukraine</c>, <c>Uzbekistan</c>, <c>Hong Kong</c>, <c>Bangladesh</c>, <c>India</c>, <c>Sri Lanka</c>, <c>Macau</c>, <c>Angola</c>, <c>United Arab Emirates</c>, <c>Burkina Faso</c>, <c>Bahrain</c>, <c>Botswana</c>, <c>Cameroon</c>, <c>Egypt</c>, <c>Ghana</c>, <c>Israel</c>, <c>Jordan</c>, <c>Kenya</c>, <c>Kuwait</c>, <c>Lebanon</c>, <c>Lesotho</c>, <c>Morocco</c>, <c>Mozambique</c>, <c>Mauritius</c>, <c>Mayotte</c>, <c>Namibia</c>, <c>Nigeria</c>, <c>Oman</c>, <c>Qatar</c>, <c>Réunion</c>, <c>Saudi Arabia</c>, <c>Senegal</c>, <c>Eswatini</c>, <c>Tunisia</c>, <c>South Africa</c>, <c>Zambia</c>, <c>Zimbabwe</c>, <c>China</c>, <c>Japan</c>, <c>South Korea</c>, <c>Laos</c>, <c>Mongolia</c>, <c>Papua New Guinea</c>, <c>North Korea</c>, <c>Solomon Islands</c>, <c>Tajikistan</c>, <c>Turkmenistan</c>, <c>Bhutan</c>, <c>British Indian Ocean Territory</c>, <c>Maldives</c>, <c>Nepal</c>, <c>Pakistan</c>, <c>Afghanistan</c>, <c>Burundi</c>, <c>Benin</c>, <c>Central African Republic</c>, <c>Côte d'Ivoire</c>, <c>Democratic Republic of the Congo</c>, <c>Republic of the Congo</c>, <c>Comoros</c>, <c>Cape Verde</c>, <c>Djibouti</c>, <c>Algeria</c>, <c>Eritrea</c>, <c>Western Sahara</c>, <c>Ethiopia</c>, <c>Gabon</c>, <c>Guinea</c>, <c>Gambia</c>, <c>Guinea-Bissau</c>, <c>Equatorial Guinea</c>, <c>Iran</c>, <c>Iraq</c>, <c>Liberia</c>, <c>Libya</c>, <c>Madagascar</c>, <c>Mali</c>, <c>Mauritania</c>, <c>Malawi</c>, <c>Niger</c>, <c>Rwanda</c>, <c>Saint Helena</c>, <c>Sierra Leone</c>, <c>Somalia</c>, <c>South Sudan</c>, <c>São Tomé and Príncipe</c>, <c>Seychelles</c>, <c>Chad</c>, <c>Togo</c>, <c>Tanzania</c>, <c>Uganda</c>, <c>Sudan</c>, <c>Syria</c>, <c>Yemen</c>, <c>Cuba</c>, <c>Saint Pierre and Miquelon</c>, <c>Turks and Caicos Islands</c>, <c>Cook Islands</c>, <c>Kiribati</c>, <c>Niue</c>, <c>Nauru</c>, <c>Pitcairn Islands</c>, <c>Tokelau</c>, <c>Tuvalu</c>, <c>Wallis and Futuna</c>, <c>Samoa</c>, <c>Anguilla</c>, <c>Antigua and Barbuda</c>, <c>Bonaire, Sint Eustatius and Saba</c>, <c>Falkland Islands (Malvinas)</c>, <c>Saint Kitts and Nevis</c>, <c>Saint Lucia</c>, <c>Montserrat</c>, <c>South Georgia and the South Sandwich Islands</c>, <c>Sint Maarten (Dutch part)</c>, <c>Saint Vincent and the Grenadines</c>, <c>American Samoa</c>, <c>Federated States of Micronesia</c>, <c>Marshall Islands</c>, <c>Northern Mariana Islands</c>, <c>Palau</c>, <c>United States Virgin Islands</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>en</c>, <c>ar</c>, <c>as</c>, <c>az</c>, <c>be</c>, <c>bg</c>, <c>bn</c>, <c>bs</c>, <c>ca</c>, <c>cs</c>, <c>cy</c>, <c>da</c>, <c>de</c>, <c>el</c>, <c>es</c>, <c>et</c>, <c>eu</c>, <c>fi</c>, <c>fo</c>, <c>fr</c>, <c>ga</c>, <c>gl</c>, <c>gn</c>, <c>he</c>, <c>hi</c>, <c>hr</c>, <c>hu</c>, <c>hy</c>, <c>id</c>, <c>is</c>, <c>it</c>, <c>ja</c>, <c>ka</c>, <c>kk</c>, <c>km</c>, <c>kn</c>, <c>ko</c>, <c>lt</c>, <c>lv</c>, <c>mk</c>, <c>mn</c>, <c>ms</c>, <c>mt</c>, <c>my</c>, <c>nl</c>, <c>no</c>, <c>pl</c>, <c>pt</c>, <c>rm</c>, <c>ro</c>, <c>ru</c>, <c>sk</c>, <c>sl</c>, <c>sq</c>, <c>sr</c>, <c>sv</c>, <c>ta</c>, <c>th</c>, <c>tr</c>, <c>uk</c>, <c>uz</c>, <c>vi</c>, <c>wa</c>, <c>zh</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>First address line. Often contains premise and thoroughfare information. For a commercial premise the first line is the full name of the registered organisation. Never empty.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line. Often contains thoroughfare and locality information. May be empty.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Third address line. Takes the address elements left after <c>line_1</c> and <c>line_2</c> are filled; where the address needs more than three lines the remaining elements are joined into <c>line_3</c>, comma separated. May be empty.</summary>
    [JsonPropertyName("line_3")]
    public string Line3 { get; set; } = null!;

    /// <summary>The town or city used to route mail to the address. For UK addresses this is the Royal Mail post town, which is a routing instruction rather than the nearest town geographically. Present on every address.</summary>
    [JsonPropertyName("post_town")]
    public string PostTown { get; set; } = null!;

    /// <summary>Correctly formatted postcode. Capitalised and spaced. Empty (<c>""</c>) where the address has no postcode.</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>Whatever county data is available for the address. Normally the postal county. If that is not present it falls back to the administrative county, then to the traditional county. May be empty where none of the three is present.</summary>
    [JsonPropertyName("county")]
    public string County { get; set; } = null!;

    /// <summary>Short code representing the county or province. May be empty (<c>""</c>)</summary>
    [JsonPropertyName("county_code")]
    public string CountyCode { get; set; } = null!;

    /// <summary>UPRN stands for Unique Property Reference Number and is maintained by the Ordnance Survey (OS). Local governments in the UK have allocated a unique number for each land or property.</summary>
    [JsonPropertyName("uprn")]
    public string Uprn { get; set; } = null!;

    /// <summary>UDPRN stands for 'Unique Delivery Point Reference Number'. Royal Mail assigns a unique UDPRN code for each premise on PAF. Simple, unique reference number for each Delivery Point. Unlikely to be reused when an address expires.</summary>
    [JsonPropertyName("udprn")]
    public Scalar Udprn { get; set; }

    /// <summary>A small minority of individual premises (as identified by a UDPRN) may have multiple occupants behind the same letterbox. These are known as Multiple Residence occupants and can be queried via the Multiple Residence dataset. Simple, unique reference number for each Multiple Residence occupant.</summary>
    [JsonPropertyName("umprn")]
    public Scalar Umprn { get; set; }

    /// <summary>The first part of a postcode is known as the outward code. e.g. The outward code of BR8 7RE is BR8. Enables mail to be sorted to the correct local area for delivery. This part of the code contains the area and the district to which the mail is to be delivered, e.g. 'PO1', 'SW1A' or 'B23'.</summary>
    [JsonPropertyName("postcode_outward")]
    public string PostcodeOutward { get; set; } = null!;

    /// <summary>The second part of a postcode is known as the inward code. e.g. The inward code of BR8 7RE is 7RE.</summary>
    [JsonPropertyName("postcode_inward")]
    public string PostcodeInward { get; set; } = null!;

    /// <summary>A locality that qualifies the thoroughfare. Used where the same thoroughfare name occurs more than once in a post town and no dependant thoroughfare distinguishes them. May be empty.</summary>
    [JsonPropertyName("dependant_locality")]
    public string DependantLocality { get; set; } = null!;

    /// <summary>Supplements dependant locality. Supplied where the dependant locality itself occurs twice in the same locality. May be empty.</summary>
    [JsonPropertyName("double_dependant_locality")]
    public string DoubleDependantLocality { get; set; } = null!;

    /// <summary>Also known as the street or road name. May be empty.</summary>
    [JsonPropertyName("thoroughfare")]
    public string Thoroughfare { get; set; } = null!;

    /// <summary>Supplements thoroughfare. Used where a thoroughfare name occurs twice in the same post town, to identify the address uniquely. May be empty.</summary>
    [JsonPropertyName("dependant_thoroughfare")]
    public string DependantThoroughfare { get; set; } = null!;

    /// <summary>Number identifying the premise on a thoroughfare or dependant thoroughfare. May be empty.</summary>
    [JsonPropertyName("building_number")]
    public string BuildingNumber { get; set; } = null!;

    /// <summary>Name of a residential or commercial premise. May be empty.</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    /// <summary>Identifies a unit where a premise is split into flats, apartments or business units. Cannot be present without either building_name or building_number. E.g. Flat 1, A, 10B. May be empty.</summary>
    [JsonPropertyName("sub_building_name")]
    public string SubBuildingName { get; set; } = null!;

    /// <summary>PO Box number for the address, occasionally a combination of numbers and letters. Allocated to Large User postcodes only. May be empty.</summary>
    [JsonPropertyName("po_box")]
    public string PoBox { get; set; } = null!;

    /// <summary>Supplements organisation name to identify a department within the organisation. May be empty.</summary>
    [JsonPropertyName("department_name")]
    public string DepartmentName { get; set; } = null!;

    /// <summary>Name of the business or organisation at this address. May be empty.</summary>
    [JsonPropertyName("organisation_name")]
    public string OrganisationName { get; set; } = null!;

    /// <summary>Royal Mail postcode user type. UK addresses only. Known values: <c>S</c>, <c>L</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("postcode_type")]
    public Scalar PostcodeType { get; set; }

    /// <summary><c>Y</c> where an organisation is present at a small user postcode. Empty (<c>""</c>) otherwise. UK addresses only.</summary>
    [JsonPropertyName("su_organisation_indicator")]
    public string SuOrganisationIndicator { get; set; } = null!;

    /// <summary>Two-character code (the first numeric, the second alphabetical) which, added to the postcode, uniquely identifies a delivery point. May be reused once a delivery point is deleted, though not until every remaining code in the range has been allocated. Always <c>1A</c> for a large user postcode, since each large user has its own postcode. Empty (<c>""</c>) where not available.</summary>
    [JsonPropertyName("delivery_point_suffix")]
    public string DeliveryPointSuffix { get; set; } = null!;

    /// <summary>A pre-computed string which sensibly combines building_number, building_name and sub_building_name. Those three fields hold raw dataset values and can be difficult to parse if you are unaware of how they work together, so we also provide this single, simple premise string. Ideal if you want to pull premise information and thoroughfare information separately instead of using our address lines data.</summary>
    [JsonPropertyName("premise")]
    public string Premise { get; set; } = null!;

    /// <summary>The current administrative county to which the postcode has been assigned.</summary>
    [JsonPropertyName("administrative_county")]
    public string AdministrativeCounty { get; set; } = null!;

    /// <summary>Postal counties were used for the distribution of mail before the Postcode system was introduced in the 1970s. The Former Postal County was the Administrative County at the time. This data rarely changes. May be empty.</summary>
    [JsonPropertyName("postal_county")]
    public string PostalCounty { get; set; } = null!;

    /// <summary>Traditional counties are provided by the Association of British Counties. It is historical data, and can date from the 1800s. May be empty.</summary>
    [JsonPropertyName("traditional_county")]
    public string TraditionalCounty { get; set; } = null!;

    /// <summary>The current district/unitary authority to which the postcode has been assigned. May be empty.</summary>
    [JsonPropertyName("district")]
    public string District { get; set; } = null!;

    /// <summary>The current administrative/electoral area to which the postcode has been assigned. May be empty for a small number of addresses.</summary>
    [JsonPropertyName("ward")]
    public string Ward { get; set; } = null!;

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>Eastings reference using the [Ordnance Survey National Grid reference system](https://en.wikipedia.org/wiki/Ordnance_Survey_National_Grid).</summary>
    [JsonPropertyName("eastings")]
    public Scalar Eastings { get; set; }

    /// <summary>Northings reference using the [Ordnance Survey National Grid reference system](https://en.wikipedia.org/wiki/Ordnance_Survey_National_Grid).</summary>
    [JsonPropertyName("northings")]
    public Scalar Northings { get; set; }

    /// <summary>The raw dataset record backing this address. On these two endpoints it is returned for AddressBase (<c>ab</c>, <c>abp</c>) and non-UK datasets only, never for the PAF family. Use any other endpoint for a PAF native record.</summary>
    [JsonPropertyName("native")]
    [JsonConverter(typeof(Json.LenientObjectConverter<IAddressListItemNative>))]
    public IAddressListItemNative? Native { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
