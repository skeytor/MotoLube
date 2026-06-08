namespace SharedKernel.Pagination;

public sealed record SearchFilters(
    string? SearchTerm = null,
    string? SortColumn = null,
    SortOrder SortOrder = PagingOptions.DefaultSortOrder);