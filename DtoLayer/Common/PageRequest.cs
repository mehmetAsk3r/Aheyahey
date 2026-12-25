namespace DtoLayer.Common;

public sealed class PageRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;
}