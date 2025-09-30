namespace Million.Api.Domain.ValueObjects;

public record PropertyFilter(
    string? Name = null,
    string? Address = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 10
)
{
    public int Skip => (Page - 1) * PageSize;
}