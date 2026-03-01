using MotoLube.Application.Abstractions.Messaging;
using MotoLube.Application.DTOs.Requests;
using MotoLube.Domain.Repositories;
using SharedKernel.Pagination;
using SharedKernel.Results;

namespace MotoLube.Application.UseCases.Products.Get;

public sealed record GetProductsQuery(PagingParameters Paging, SearchFilters Filters) : IQuery<PagedList<ProductResponse>>;

internal sealed class GetProductsQueryHandler(IProductRepository repo) : IQueryHandler<GetProductsQuery, PagedList<ProductResponse>>
{
    public async Task<Result<PagedList<ProductResponse>>> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        (int page, int size) = query.Paging;

        var products = await repo.GetPagedListAsync(
            page,
            size,
            query.Filters,
            selector: p => new ProductResponse(
                p.Id,
                p.Name,
                p.Description ?? string.Empty,
                p.Price,
                p.Sku,
                p.Stock),
            cancellationToken);

        int totalCount = await repo.CountAsync();

        return PagedList<ProductResponse>.Create(products, page, size, totalCount);
    }
}