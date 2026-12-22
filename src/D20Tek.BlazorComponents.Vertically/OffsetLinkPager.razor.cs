namespace D20Tek.BlazorComponents;

// The static SSR sibling of OffsetPager: renders a LinkPager, so the page and page size travel in the URL instead of
// an OnPageQuery callback. Consumers read them back with [SupplyParameterFromQuery] and build the PagedRequest.
public partial class OffsetLinkPager<T> : ComponentBase
{
    [Parameter]
    public PageOf<T>? Page { get; set; }

    [Parameter]
    public string PageParameterName { get; set; } = "page";

    [Parameter]
    public string PageSizeParameterName { get; set; } = "pageSize";

    [Parameter]
    public Func<int, int, string>? HrefBuilder { get; set; }

    [Parameter]
    public bool ShowNumbers { get; set; } = true;

    [Parameter]
    public bool ShowFirstLast { get; set; }

    [Parameter]
    public bool ShowDescription { get; set; }

    [Parameter]
    public bool ShowPageSizeSelector { get; set; }

    [Parameter]
    public IReadOnlyList<int> PageSizeOptions { get; set; } = [10, 20, 50, 100];

    [Parameter]
    public int BoundaryCount { get; set; } = 1;

    [Parameter]
    public int MiddleCount { get; set; } = 5;

    [Parameter]
    public bool DisableResponsive { get; set; }

    [Parameter]
    public Size Size { get; set; } = Size.Small;

    [Parameter]
    public bool IsVisible { get; set; } = true;

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> RemainingAttributes { get; set; } = [];

    private int CurrentPage => OffsetPageMetrics.CurrentPage(Page);

    private int PageSize => OffsetPageMetrics.PageSize(Page, PageSizeOptions);

    private int TotalItems => OffsetPageMetrics.TotalItems(Page);
}
