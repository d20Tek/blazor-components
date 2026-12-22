namespace D20Tek.BlazorComponents;

public partial class LinkPager : PagerBase
{
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Parameter]
    public string PageParameterName { get; set; } = "page";

    [Parameter]
    public string PageSizeParameterName { get; set; } = "pageSize";

    // Builds the href for a (page, pageSize) pair, for apps whose paging is in the route instead of the query string.
    [Parameter]
    public Func<int, int, string>? HrefBuilder { get; set; }

    // Clamped like Pager.GoToPageAsync, so an out-of-range CurrentPage still links to a real page. Page 1 drops the
    // query parameter so the first page has a clean URL.
    internal string GetPageHref(int page)
    {
        var target = Math.Clamp(page, 1, Math.Max(1, TotalPages));
        return HrefBuilder?.Invoke(target, PageSize) ??
            Navigation.GetUriWithQueryParameters(new Dictionary<string, object?>
            {
                [PageParameterName] = target > 1 ? target : null
            });
    }

    // Changing the page size returns to the first page.
    internal string GetPageSizeHref(int pageSize) =>
        HrefBuilder?.Invoke(1, pageSize) ??
        Navigation.GetUriWithQueryParameters(new Dictionary<string, object?>
        {
            [PageSizeParameterName] = pageSize,
            [PageParameterName] = null
        });
}
