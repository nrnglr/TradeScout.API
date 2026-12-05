using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeScout.API.DTOs.Certificates;
using TradeScout.API.Services.Certificates;

namespace TradeScout.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/certificates")]
public class CertificatesController : ControllerBase
{
    private readonly ICertificateCatalogService _catalog;

    public CertificatesController(ICertificateCatalogService catalog) => _catalog = catalog;

    // GET /api/certificates?q=&source=&level=&tier=&sort=&page=&pageSize=
    [HttpGet]
    public async Task<ActionResult<PagedResult<CertificateListItemDto>>> Search(
        [FromQuery] CertificateSearchQuery query, CancellationToken ct) =>
        Ok(await _catalog.SearchAsync(query, ct));

    // GET /api/certificates/facets  (filtre seçenekleri + sayılar)
    [HttpGet("facets")]
    public async Task<ActionResult<CertificateFacetsDto>> Facets(CancellationToken ct) =>
        Ok(await _catalog.GetFacetsAsync(ct));

    // GET /api/certificates/{slug}
    [HttpGet("{slug}")]
    public async Task<ActionResult<CertificateDetailDto>> Detail(string slug, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 120) return NotFound();
        var item = await _catalog.GetBySlugAsync(slug, ct);
        return item is null ? NotFound() : Ok(item);
    }
}