namespace D20Tek.BlazorComponents;

public partial class Pager : PagerBase
{
    [Parameter]
    public EventCallback<int> CurrentPageChanged { get; set; }

    [Parameter]
    public EventCallback<int> PageSizeChanged { get; set; }

    internal async Task GoToPageAsync(int page)
    {
        var target = Math.Clamp(page, 1, Math.Max(1, TotalPages));
        if (target == CurrentPage || TotalPages <= 0) return;

        _currentPage = target;
        await CurrentPageChanged.InvokeAsync(target);
    }

    internal async Task OnPageSizeChangedAsync(ChangeEventArgs args)
    {
        if (!int.TryParse(args.Value?.ToString(), out var newSize) || newSize < 1) return;
        if (newSize == PageSize) return;

        _pageSize = newSize;
        await PageSizeChanged.InvokeAsync(newSize);
    }
}
