using System.Text.Json.Serialization;

namespace ExternalApiHub.Models;

public record Company
{
    public string? Organisasjonsnummer { get; init; }
    public string? Navn { get; init; }
    public OrganizationForm? Organisasjonsform { get; init; }
    public string? Hjemmeside { get; init; }
    public Address? Postadresse { get; init; }
    public Address? Forretningsadresse { get; init; }
    public DateTime? RegistreringsdatoEnhetsregisteret { get; init; }
    public bool? RegistrertIMvaregisteret { get; init; }
    public BusinessCode? Naeringskode1 { get; init; }
    public BusinessCode? Hjelpeenhetskode { get; init; }
    public bool HarRegistrertAntallAnsatte { get; init; }
    public int? AntallAnsatte { get; init; }
    public string? Epostadresse { get; init; }
    public string? Telefon { get; init; }
    public string? Mobil { get; init; }
    public DateTime? Stiftelsesdato { get; init; }
    public InstitutionalSectorCode? InstitusjonellSektorkode { get; init; }
    public bool? RegistrertIForetaksregisteret { get; init; }
    public bool? RegistrertIStiftelsesregisteret { get; init; }
    public bool? RegistrertIFrivillighetsregisteret { get; init; }
    public bool? RegistrertIPartiregisteret { get; init; }
    public string? SisteInnsendteAarsregnskap { get; init; }
    public bool? Konkurs { get; init; }
    public bool? UnderAvvikling { get; init; }
    public bool? UnderTvangsavviklingEllerTvangsopplosning { get; init; }
    public string? Maalform { get; init; }
    public DateTime? Vedtektsdato { get; init; }
    public List<string>? VedtektsfestetFormaal { get; init; }
    public List<string>? Aktivitet { get; init; }
    public List<string>? FrivilligMvaRegistrertBeskrivelser { get; init; }
    public DateTime? RegistreringsdatoForetaksregisteret { get; init; }
    public DateTime? RegistreringsdatoFrivillighetsregisteret { get; init; }
    public DateTime? RegistreringsdatoMerverdiavgiftsregisteret { get; init; }
    public DateTime? RegistreringsdatoMerverdiavgiftsregisteretEnhetsregisteret { get; init; }
    public DateTime? RegistreringsdatoFrivilligMerverdiavgiftsregisteret { get; init; }
    public DateTime? RegistreringsdatoAntallAnsatteEnhetsregisteret { get; init; }
    public DateTime? RegistreringsdatoAntallAnsatteNAVAaregisteret { get; init; }
    public List<string>? Paategninger { get; init; }
    public string? FravalgRevisjonDato { get; init; }
    public DateTime? FravalgRevisjonBeslutningsDato { get; init; }
    public bool? ErIKonsern { get; init; }
    public Capital? Kapital { get; init; }
    public string? RegistreringsnummerIHjemlandet { get; init; }
    public ForeignEntityForm? ForetaksformIHjemlandet { get; init; }
    public string? UnderlagtLovgivningLand { get; init; }
    public string? UtenlandskRegisterNavn { get; init; }
    public ForeignRegisterAddress? UtenlandskRegisterAdresse { get; init; }
    public Links? _links { get; init; }
}

public record OrganizationForm
{
    public string? Kode { get; init; }
    public string? Beskrivelse { get; init; }
    public Links? _links { get; init; }
}

public record Address
{
    public string? Land { get; init; }
    public string? Landkode { get; init; }
    public string? Postnummer { get; init; }
    public string? Poststed { get; init; }
    public List<string>? Adresse { get; init; }
    public string? Kommune { get; init; }
    public string? Kommunenummer { get; init; }
}

public record BusinessCode
{
    public string? Kode { get; init; }
    public string? Beskrivelse { get; init; }
    public string? BeskrivelseBokmaal { get; init; }
}

public record InstitutionalSectorCode
{
    public string? Kode { get; init; }
    public string? Beskrivelse { get; init; }
}

public record Capital
{
    public decimal? Belop { get; init; }
    public int? AntallAksjer { get; init; }
    public string? Type { get; init; }
    public string? Valuta { get; init; }
    public DateTime? InnfortDato { get; init; }
}

public record ForeignEntityForm
{
    public string? Kode { get; init; }
    public string? Beskrivelse { get; init; }
    public string? BeskrivelseBokmaal { get; init; }
}

public record ForeignRegisterAddress
{
    public string? Land { get; init; }
    public string? Poststed { get; init; }
    public List<string>? Adresse { get; init; }
}

public record Link
{
    public string? Href { get; init; }
}

public record Links
{
    public Link? Self { get; init; }
}

public record CompanySearchResult
{
    public EmbeddedCompanies? _embedded { get; init; }
    public Links? _links { get; init; }
    [System.Text.Json.Serialization.JsonPropertyName("page")]
    public PageInfo? Page { get; init; }
}

public record EmbeddedCompanies
{
    [System.Text.Json.Serialization.JsonPropertyName("enheter")]
    public List<Company>? Enheter { get; init; }
}

public record FrontendCompany
{
    public string? id { get; init; }
    public string? name { get; init; }
    public string? organizationNumber { get; init; }
    public string? address { get; init; }
}

public record CompanySearchResponse
{
    public List<FrontendCompany>? Companies { get; init; }
    public int Total { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record PageInfo
{
    public int Size { get; init; }
    public int TotalElements { get; init; }
    public int TotalPages { get; init; }
    public int Number { get; init; }
}