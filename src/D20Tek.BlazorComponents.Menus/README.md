# D20Tek.BlazorComponents.Menus

A generic, reusable Blazor `FlyoutMenu` (popover) component. It is triggered from a built-in kebab
button or a fully custom trigger element, positions itself with collision-aware placement, and
supports both data-driven entries and templated child components with full keyboard accessibility.

The package also includes two components built on the browser's Popover API that work without
Blazor interactivity, for static server-side rendering (they work in interactive render modes too):

- [`PopoverMenu`](#popovermenu): a menu of links with the same items and styles as `FlyoutMenu`.
- [`PopoverPanel`](#popoverpanel): a disclosure for any content, such as site navigation and a
  search form.

`FlyoutMenu` uses JavaScript interop and `@onclick`, so it needs an interactive render mode.

## Features

- Self-positioning flyout triggered from a built-in kebab button or a custom `Trigger` fragment that
  receives the open state and a toggle callback.
- Data-driven entries (`MenuActionItem`, `MenuLinkItem`, `MenuSeparatorItem`, `MenuHeaderItem`) or
  templated child components (`MenuItem`, `MenuLink`, `MenuSeparator`, `MenuHeader`) that produce
  identical markup.
- Collision-aware placement (flip and shift) via a minimal isolated JavaScript module that portals
  the popup to `<body>`, with the geometry mirrored in a pure, unit-testable `PlacementCalculator`.
- Group-aware single-open policy: menus sharing a `GroupName` close one another when opened, while
  menus in different groups stay independent.
- Full keyboard accessibility (`aria-haspopup`, `aria-expanded`, `aria-controls`, `role="menu"`,
  `role="menuitem"`), Escape-to-close with focus return, arrow/Home/End navigation, and type-ahead.
- Density tiers via the shared `Size` parameter (`ExtraSmall` through `ExtraLarge`).
- Efficient theming through `--d20tek-menu-*` CSS custom properties with light defaults and an
  opt-in dark mode.

## Setup

The popup is portaled to `<body>` and its items are built in code, so a static CSS file must be
linked in your app's `wwwroot/index.html` (Blazor WASM) or `App.razor` / `_Host.cshtml`
(Blazor Server) inside the `<head>` tag:

```html
<link href="_content/D20Tek.BlazorComponents.Menus/Menu.css" rel="stylesheet" />
```

## Usage

Data-driven kebab menu:

```razor
<FlyoutMenu Items="_items" TriggerAriaLabel="Document actions" />

@code {
    private readonly IReadOnlyList<IMenuEntry> _items =
    [
        new MenuHeaderItem { Label = "Document" },
        new MenuActionItem { Label = "Rename", Icon = "oi oi-pencil", OnClick = OnRename },
        new MenuLinkItem { Label = "Open in new tab", Href = "/doc", Target = "_blank" },
        new MenuSeparatorItem(),
        new MenuActionItem { Label = "Delete", Icon = "oi oi-trash", IsDestructive = true },
    ];
}
```

Custom trigger:

```razor
<FlyoutMenu Items="_items">
    <Trigger Context="menu">
        <button @onclick="menu.Toggle">@(menu.IsOpen ? "Close" : "Open")</button>
    </Trigger>
</FlyoutMenu>
```

Templated children:

```razor
<FlyoutMenu>
    <MenuHeader Label="Document" />
    <MenuItem Label="Rename" Icon="oi oi-pencil" OnClick="OnRename" />
    <MenuLink Label="Open in new tab" Href="/doc" Target="_blank" />
    <MenuSeparator />
    <MenuItem Label="Delete" Icon="oi oi-trash" IsDestructive="true" />
</FlyoutMenu>
```

## PopoverMenu

`PopoverMenu` is a menu of links for static SSR. The trigger opens a `popover="auto"` popup with
`role="menu"`, so the browser opens and closes it, closes it on an outside click or Esc, keeps only
one menu open at a time, and returns focus to the trigger. CSS anchor positioning places it next to
the trigger.

```razor
<PopoverMenu Items="_items" TriggerAriaLabel="Actions for Dune" />

@code {
    private readonly IReadOnlyList<IMenuEntry> _items =
    [
        new MenuLinkItem { Label = "View", Href = "books/2", Icon = "oi oi-eye" },
        new MenuLinkItem { Label = "Edit", Href = "books/2/edit", Icon = "oi oi-pencil" },
        new MenuSeparatorItem(),
        new MenuLinkItem { Label = "Delete", Href = "books/2/delete", IsDestructive = true },
    ];
}
```

With a text trigger and child components:

```razor
<PopoverMenu TriggerAriaLabel="Account" TriggerCssClass="btn btn-outline-primary btn-sm">
    <Trigger>Account</Trigger>
    <ChildContent>
        <MenuHeader Label="Signed in as Example User" />
        <MenuLink Label="Profile" Href="profile" />
        <MenuLink Label="Blazor docs" Href="https://learn.microsoft.com/aspnet/core/blazor" Target="_blank" />
        <MenuSeparator />
        <MenuLink Label="Sign out" Href="sign-out" IsDestructive="true" />
    </ChildContent>
</PopoverMenu>
```

How it differs from `FlyoutMenu`:

- **Links only.** It renders `MenuLinkItem`, `MenuHeaderItem` and `MenuSeparatorItem` entries and the
  `MenuLink`, `MenuHeader` and `MenuSeparator` children. Action entries (`MenuActionItem`, `MenuItem`)
  are skipped, with a debug warning, because a callback can't run in static SSR. A link's
  `CloseOnClick` is ignored, since navigation replaces the page.
- **`Trigger`** is the button's content (a `RenderFragment`), not a fragment that receives a toggle
  callback.
- **`TriggerCssClass`** replaces the built-in trigger look, so classes such as Bootstrap's `.btn`
  apply as written.
- **Not supported:** `Boundary`, `ShiftEnabled`, `SingleOpen`, `GroupName` (one popover menu is open
  at a time), `CloseOnScroll`, `CloseOnOutsideClick` (always on), `ZIndex` (popovers render in the
  top layer), `OnOpen`, `OnClose` and `IsOpen`.

Its other parameters work as they do on `FlyoutMenu`: `Items`, `ChildContent`, `TriggerIcon`,
`TriggerAriaLabel`, `Id`, `Placement`, `Offset`, `FlipEnabled`, `Disabled`, `Animate`,
`MenuCssClass` and `Size`.

Keyboard: Esc and focus return come from the browser, and Tab moves through the links. The optional
`Menu.ssr.js` script (below) adds arrow keys, Home/End and type-ahead, focuses the first item when
the menu opens, and closes the menu on Tab.

## PopoverPanel

`PopoverPanel` is a popover disclosure for any content. A common use is a site header that shows its
navigation links and search form inline on wide screens and collapses them behind a hamburger button
on small screens. It has no menu roles, so it can hold forms, inputs and any markup.

```razor
<header class="site-header">
    <a class="brand" href="">Example Site</a>
    <PopoverPanel Id="site-menu" AnchorName="site-header" FullWidth="true">
        <form method="get" action="search" role="search" data-enhance>
            <input name="q" type="search" placeholder="Search" />
            <button type="submit">Search</button>
        </form>
        <nav aria-label="Site">
            <a href="products">Products</a>
            <a href="about">About</a>
        </nav>
    </PopoverPanel>
</header>
```

```css
.site-header {
    anchor-name: --site-header;
}
```

| Parameter | Default | Purpose |
| --- | --- | --- |
| `ChildContent` | (required) | The panel content. |
| `Trigger` | `null` | Custom trigger content, such as a text label. Replaces the icons. |
| `OpenIcon` / `CloseIcon` | hamburger / X | Icons shown while the panel is closed / open. |
| `ShowCloseIcon` | `true` | Swap to the close icon while open (CSS only). |
| `TriggerAriaLabel` | `"Menu"` | The trigger's accessible name; null or blank leaves it out (for a text `Trigger`). |
| `Id` | generated | The panel id. |
| `Placement` | `BottomEnd` | Where the panel sits relative to the trigger; it flips when there isn't room. |
| `AnchorName` | `null` | Anchor the panel to an app element (declare `anchor-name` on it) instead of the trigger. |
| `FullWidth` | `false` | Place the panel directly below the anchor at the anchor's width. |
| `PanelCssClass` / `TriggerCssClass` | `null` | Extra classes. `TriggerCssClass` replaces the built-in trigger look. |

To switch between the inline layout and the panel, render both and toggle them with your own media
queries.

## Static SSR script (Menu.ssr.js)

`PopoverMenu` and `PopoverPanel` work without script. In static SSR apps, the optional `Menu.ssr.js`
script closes an open menu or panel when a link or form inside it starts navigation, and after
enhanced navigation (popover state isn't an attribute, so enhanced navigation would otherwise leave
it open). It also adds the menu keyboard support described above. It is a plain external file, so it
works with a strict Content Security Policy. Include it once, after `blazor.web.js`:

```html
<script src="_framework/blazor.web.js"></script>
<script src="_content/D20Tek.BlazorComponents.Menus/Menu.ssr.js"></script>
```

Popovers are placed with CSS anchor positioning. Where it isn't supported, they appear at a fixed
position near the top right of the window (`--d20tek-popover-panel-top` sets the distance from the
top).

## Theming

The menu ships light defaults and exposes `--d20tek-menu-*` CSS custom properties. Declare overrides
on both the root and the popup (the popup is portaled to `<body>`, so it does not inherit variables
that are only defined on the root):

```css
.d20tek-flyout-menu,
.d20tek-flyout-menu__popup {
    --d20tek-menu-bg: #1e1e1e;
    --d20tek-menu-color: #e6e6e6;
    --d20tek-menu-border: 1px solid #333333;
}
```

`PopoverMenu` uses the same classes, so the same overrides apply. For `PopoverPanel`, set the tokens on
`.d20tek-popover-panel`; the panel stays inside it, so it inherits them.

Dark mode is opt-in: add a `data-theme="dark"`, `data-bs-theme="dark"`, or `.dark` marker to an
ancestor, or use `data-theme="auto"` to follow the OS `prefers-color-scheme`. Because the popup is
portaled to `<body>` when open, place the dark marker on `<html>` or `<body>`; if it must live on an
inner wrapper, add the `d20tek-menu--dark` class to the popup via the `MenuCssClass` parameter.

The derived hover/active/focus states use `color-mix`, which requires a modern browser
(Chrome/Edge 105+, Firefox 110+, Safari 16.2+).
