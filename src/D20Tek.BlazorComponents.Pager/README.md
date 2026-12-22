# D20Tek.BlazorComponents.Pager

A content-agnostic Blazor pagination component. The `Pager` renders first/previous/numbered/next/last
controls, an optional "page X of Y" description, and an optional page-size selector.

## Features

- First, previous, numbered pages, next, and last controls (numbered + prev/next shown by default;
  first/last, description, and page-size selector are opt-in).
- MudBlazor-style windowed page list with anchored ends and ellipsis, tuned via `BoundaryCount`
  (default 1) and `MiddleCount` (default 5).
- Fully controlled state: bindable `CurrentPage` and `PageSize` with change callbacks.
- Theme-agnostic scoped CSS that inherits `currentColor` and exposes CSS custom properties, so it
  renders correctly in light mode, dark mode, or any custom theme without a stylesheet `<link>`.
- Responsive collapse driven by CSS container queries (no JavaScript); opt out with
  `DisableResponsive`.

## Usage

```razor
<Pager CurrentPage="page"
	   CurrentPageChanged="OnPageChanged"
	   PageSize="20"
	   TotalItems="totalItems"
	   ShowFirstLast="true"
	   ShowDescription="true"
	   ShowPageSizeSelector="true" />
```

Because the styles are scoped (isolated) CSS, no consumer `<link>` is required.

## Theming the page-size selector

The page-size `<select>` inherits the host's `color-scheme`, so an app that declares
`color-scheme: dark` at its root automatically gets a correctly themed native option flyout with no
extra work. For finer control, override these CSS custom properties (defaults preserve the current
theme-agnostic appearance):

| Variable | Default | Purpose |
| --- | --- | --- |
| `--pager-select-bg` | `transparent` (closed control), `canvas` (option flyout) | Background of the page-size selector and its options. |
| `--pager-select-color` | `inherit` (closed control), `canvastext` (option flyout) | Text color of the page-size selector and its options. |

```css
:root {
    --pager-select-bg: #2a2a3c;
    --pager-select-color: #e0e0e0;
}
```

No dependency on internal class names or `!important` is required.

## Using with static SSR

`Pager` raises `CurrentPageChanged` from buttons, so it needs an interactive render mode. For static
server-side rendering, use `LinkPager` from the same package. It renders the same controls and
styles, but every control is a link with the target page in the query string, so paging is a normal
GET request that enhanced navigation handles. It also works in interactive render modes.

```razor
@page "/products"

<LinkPager CurrentPage="CurrentPage"
           PageSize="CurrentPageSize"
           TotalItems="totalItems"
           PageSizeOptions="_pageSizes"
           ShowFirstLast="true"
           ShowDescription="true"
           ShowPageSizeSelector="true" />

@code {
    private static readonly IReadOnlyList<int> _pageSizes = [10, 20, 50];

    [SupplyParameterFromQuery]
    public int? Page { get; set; }

    [SupplyParameterFromQuery(Name = "pageSize")]
    public int? PageSizeValue { get; set; }

    // Query values come from the URL, so check them before using them.
    private int CurrentPage => Math.Max(1, Page ?? 1);

    private int CurrentPageSize => PageSizeValue is int size && _pageSizes.Contains(size) ? size : _pageSizes[0];
}
```

- Links keep the page's other query values. Page 1 leaves the page parameter out of the URL, and
  link targets are clamped to the page range.
- `PageParameterName` (default `"page"`) and `PageSizeParameterName` (default `"pageSize"`) set the
  query keys.
- `HrefBuilder` builds each URL from `(page, pageSize)` for route-based paging, for example
  `HrefBuilder="@((page, _) => $"products/page/{page}")"`.
- With `ShowPageSizeSelector`, the page sizes render as links; choosing one goes back to page 1.
- Controls that aren't available (Previous on page 1) render as disabled links
  (`aria-disabled="true"`, no `href`), and the current page has `aria-current="page"`.
- There is no `CurrentPageChanged` callback; read the page from the URL instead.
