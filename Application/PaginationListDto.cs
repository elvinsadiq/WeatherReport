using System.Text.Json.Serialization;

namespace Application
{
    public static class PaginationDefaults
    {
        public const int DefaultPageIndex = 1;
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;

        public static void Validate(int pageIndex, int pageSize)
        {
            if (pageIndex < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageIndex), "PageIndex must be at least 1.");
            }

            if (pageSize < 1 || pageSize > MaxPageSize)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    $"PageSize must be between 1 and {MaxPageSize}.");
            }
        }
    }

    public sealed class PaginationListDto<T>
    {
        [JsonConstructor]
        public PaginationListDto(IReadOnlyList<T> items, int pageIndex, int pageSize, int totalCount)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentOutOfRangeException.ThrowIfLessThan(pageIndex, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
            ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

            Items = items;
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = totalCount;
            TotalPage = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
        }

        public IReadOnlyList<T> Items { get; }
        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPage { get; }
        public bool HasNext => PageIndex < TotalPage;
        public bool HasPrev => PageIndex > 1 && TotalPage > 0;
    }
}
