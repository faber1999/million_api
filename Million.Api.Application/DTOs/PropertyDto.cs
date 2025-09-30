namespace Million.Api.Application.DTOs;

public record PropertyDto(
    string Id,
    string IdOwner,
    string Name,
    string Address,
    decimal Price,
    string Image,
    string? OwnerName = null
);

public record CreatePropertyDto(
    string IdOwner,
    string Name,
    string Address,
    decimal Price,
    int CodeInternal,
    int Year,
    string Image
);

public record UpdatePropertyDto(
    string? Name = null,
    string? Address = null,
    decimal? Price = null,
    string? Image = null
);

public record PropertyFilterDto(
    string? Name = null,
    string? Address = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 10
);

public record PagedResultDto<T>(
    IEnumerable<T> Data,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages
)
{
    public static PagedResultDto<T> Create(IEnumerable<T> data, long totalCount, int page, int pageSize)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResultDto<T>(data, totalCount, page, pageSize, totalPages);
    }
}