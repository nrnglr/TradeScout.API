namespace TradeScout.API.DTOs.Certificates;

public class CertificateSearchQuery
{
    public string? Q { get; set; }
    public string? Source { get; set; }
    public string? Level { get; set; }
    public int? IssuerId { get; set; }
    public int? Tier { get; set; }
    public int? MinHours { get; set; }
    public int? MaxHours { get; set; }
    /// <summary>relevance (varsayılan) | title | priceAsc | priceDesc | hoursDesc</summary>
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 24;
}

public record CertificateListItemDto(
    string Slug, string Title, int? DurationHours, string Source, string? Level, string? CategoryHint,
    int IssuerId, string IssuerName, decimal? PriceGrossTry, bool Purchasable);

public record CertificateDetailDto(
    string Slug, string Title, int? DurationHours, string Source, string? Level, string? CategoryHint,
    int IssuerId, string IssuerName, decimal? PriceGrossTry, bool Purchasable,
    bool UniversityAffiliationVerified, bool EdevletVisibilityVerified);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize);
}

public record FacetItem(string Value, int Count);
public record IssuerFacet(int Id, string Name, int Count);
public record TierFacet(int Id, decimal Price, int Count);

public record CertificateFacetsDto(
    IReadOnlyList<FacetItem> Sources,
    IReadOnlyList<FacetItem> Levels,
    IReadOnlyList<IssuerFacet> Issuers,
    IReadOnlyList<TierFacet> Tiers);