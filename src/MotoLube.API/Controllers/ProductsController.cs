using Microsoft.AspNetCore.Mvc;
using MotoLube.API.Extensions;
using MotoLube.Application.Abstractions.Messaging;
using MotoLube.Application.DTOs.Requests;
using MotoLube.Application.UseCases.Products.Get;
using SharedKernel.Pagination;

namespace MotoLube.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    [HttpGet]
    [EndpointDescription("Retrieves a paginated list of products based on the provided search filters.")]
    [ProducesResponseType(typeof(PagedList<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HttpValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedList<ProductResponse>>> GetProducts(
        [FromQuery] PagingParameters paging,
        [FromQuery] SearchFilters searchFilters,
        [FromServices] IQueryHandler<GetProductsQuery, PagedList<ProductResponse>> handler,
        CancellationToken cancellation = default)
    {
        GetProductsQuery query = new(paging, searchFilters);
        var result = await handler.HandleAsync(query, cancellation);

        return result.Match<ActionResult>(
            onSuccess: Ok,
            onFailure: error => BadRequest(result.ToHttpProblemDetails(Request)));
    }
}
