namespace D20Tek.BlazorComponents;

// Maps a PageOf<T> onto pager parameters; shared by OffsetPager and OffsetLinkPager so they can't drift apart.
internal static class OffsetPageMetrics
{
    private const int _fallbackPageSize = 10;

    public static int CurrentPage<T>(PageOf<T>? page) => page?.PageNumber ?? 1;

    public static int PageSize<T>(PageOf<T>? page, IReadOnlyList<int> pageSizeOptions) =>
        page?.PageSize ?? (pageSizeOptions.Count > 0 ? pageSizeOptions[0] : _fallbackPageSize);

    public static int TotalItems<T>(PageOf<T>? page) =>
        page is null ? 0 : (int)Math.Min(int.MaxValue, page.TotalCount);
}
