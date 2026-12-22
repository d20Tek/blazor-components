# D20Tek.BlazorComponents.Vertically

Blazor UI components that integrate with the [D20Tek.Vertically](https://www.nuget.org/packages/D20Tek.Vertically)
framework.

## OffsetPager&lt;T&gt;

`OffsetPager<T>` is a strongly-typed pagination component that binds to a `PageOf<T>` paged result
and raises a page-query callback when the user navigates. It composes the content-agnostic `Pager`
from `D20Tek.BlazorComponents.Pager` and renders the pagination controls only; you render the list
of items yourself.

```razor
<OffsetPager Page="currentPage"
			 OnPageQuery="LoadPageAsync"
			 ShowFirstLast="true"
			 ShowDescription="true"
			 ShowPageSizeSelector="true" />
```

```csharp
private PageOf<Item> currentPage = PageOf<Item>.Empty(new PagedRequest());

private async Task LoadPageAsync(PagedRequest request)
{
	currentPage = await _service.GetPageAsync(request);
}
```

Because the underlying `Pager` uses scoped (isolated) CSS, no consumer stylesheet `<link>` is required.

`OffsetPager<T>` raises `OnPageQuery` from the pager's buttons, so it needs an interactive render mode.
For static server-side rendering, use `OffsetLinkPager<T>`.

## OffsetLinkPager&lt;T&gt;

`OffsetLinkPager<T>` is the static server-side rendering (SSR) sibling of `OffsetPager<T>`. It binds to
the same `PageOf<T>`, but renders a `LinkPager` instead of a `Pager`: every control is a link with the
target page in the query string, so paging is a normal GET request that enhanced navigation handles.
There is no `OnPageQuery` callback; the page reads the page and page size back from the URL and builds
the `PagedRequest` itself. It also works in interactive render modes.

```razor
@page "/items"

<ul>
    @foreach (var item in _page.Items)
    {
        <li>@item.Name</li>
    }
</ul>

<OffsetLinkPager Page="_page"
                 PageSizeOptions="_pageSizes"
                 ShowFirstLast="true"
                 ShowDescription="true"
                 ShowPageSizeSelector="true" />

@code {
    private static readonly IReadOnlyList<int> _pageSizes = [10, 20, 50];
    private PageOf<Item> _page = PageOf<Item>.Empty(new PagedRequest());

    [SupplyParameterFromQuery]
    public int? Page { get; set; }

    [SupplyParameterFromQuery(Name = "pageSize")]
    public int? PageSizeValue { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        // Query values come from the URL, so check them before using them.
        var request = new PagedRequest
        {
            PageNumber = Math.Max(1, Page ?? 1),
            PageSize = PageSizeValue is int size && _pageSizes.Contains(size) ? size : _pageSizes[0],
        };
        _page = await _service.GetPageAsync(request);
    }
}
```

- It takes the same display parameters as `OffsetPager<T>`, with the same defaults: `ShowNumbers`,
  `ShowFirstLast`, `ShowDescription`, `ShowPageSizeSelector`, `PageSizeOptions`, `BoundaryCount`,
  `MiddleCount`, `DisableResponsive`, `Size` and `IsVisible`.
- `PageParameterName` (default `"page"`) and `PageSizeParameterName` (default `"pageSize"`) set the
  query keys; `HrefBuilder` builds each URL from `(page, pageSize)` for route-based paging.
- Links keep the page's other query values, page 1 leaves the page parameter out of the URL, and
  choosing a page size goes back to page 1.
- A page number past the last page renders whatever your query returns (usually no items), while the
  pager's links stay within the real page range.
