# SSR Component Enhancements

## Understanding
Add static server-side rendering (SSR) support to the component suite so Blazor apps that use static SSR with enhanced navigation (no circuit, no WebAssembly) get working components. Some components only need a fix to their non-interactive render path. Most get a new SSR-friendly sibling component in the **existing** package. The new components must also work under interactive render modes, so they are named by behavior (`LinkTile`, `LinkPager`) rather than by render mode.

Scope (branch `features/ssr-component-enhancements`):
1. **Pager**: new `LinkPager` (anchor/query-string based).
2. **LinkTile**: fix `TileFrame` so it is inert-handler free in SSR.
3. **ResultAlert**: hide the close button when rendering non-interactively.
4. **Modal**: new `StaticDialog` built on native `<dialog>` + invoker commands.
5. **ToggleSwitch**: new `SwitchInput`, a styled native checkbox form control.
6. **FlyoutMenu**: new `PopoverMenu` built on the Popover API.
7. **Menus**: new `PopoverPanel`, a generic popover disclosure for arbitrary content (navigation links, search forms).

## Packaging Decision
SSR components live as new component types in the existing per-family packages. **No `*.Ssr` package.**
- Packages are grouped by component family, not by render mode. Users looking for a pager look in `.Pager`.
- SSR siblings reuse the existing internal types (`PageWindow`, `PageListHelper`, `*SizeMetadata`, `TileFrame`), scoped CSS and `BaseComponent`. A separate package would force those types to become public.
- Everything needed is in `Microsoft.AspNetCore.Components.Web` (already referenced): anchors, `NavigationManager.GetUriWithQueryParameter`, `[SupplyParameterFromQuery]`, `[SupplyParameterFromForm]`, `RendererInfo.IsInteractive` (net9.0+, both target frameworks). WASM consumers take on no new dependencies.
- The `.All` meta-package, release pipeline and versioning are unchanged.

**Exception rule:** if a future component needs server-only APIs (`HttpContext`, `IHttpContextAccessor`, `FrameworkReference Microsoft.AspNetCore.App`), it goes into a new `D20Tek.BlazorComponents.Server` package so WASM consumers never pull a server framework reference. Nothing in this plan needs that.

## Assumptions
- Target frameworks stay `net9.0;net10.0` (`src/Directory.Build.props`). `RendererInfo.IsInteractive` and `RendererInfo.Name` are available on both.
- "Fix" changes must be non-breaking: no parameter removals, and interactive behavior stays the same.
- New SSR components inherit `BaseComponent` and follow existing conventions (`Size` metadata, `CssClass`/`CssStyles`, `RemainingAttributes`, `IsVisible`, BEM-style class names, `--d20tek-*` tokens).
- **Browser baseline:** native `<dialog>`, the Popover API (`popover`, `popovertarget`) and Invoker Commands (`commandfor`, `command`) are relied on directly. `<dialog closedby="any">` is used as progressive enhancement only (no fallback required where unsupported). CSS anchor positioning is progressive enhancement for menu placement, with a fixed default placement as the fallback.
- **Enhanced navigation cleanup:** open top-layer elements (`dialog[open]`, `:popover-open`) can survive an enhanced-navigation DOM patch. Each package that ships a top-layer component (Modal, Menus) ships a tiny optional script that subscribes to `Blazor.addEventListener('enhancedload', …)` and closes open D20Tek dialogs/popovers. It is opt-in via a `<script>` tag (documented). Core is a plain `Microsoft.NET.Sdk` library with no `wwwroot`, so the script lives in each package's existing `wwwroot`.
- **SwitchInput usage modes** (confirmed): (a) a field inside a posted form, read with `[SupplyParameterFromForm]` / `EditForm FormName`; (b) a field inside a `method="get"` filter form, read back with `[SupplyParameterFromQuery]`.
- No JS interop (`IJSRuntime`) in any SSR component. Optional static scripts only, and every component works without them.

## Component Plans

### 1. LinkPager (new, `.Pager`)
Renders the same visual structure as `Pager`, but every control is an `<a href>` with the target page in the query string, so paging is a normal GET and works with enhanced navigation.

| Parameter | Type | Default | Purpose |
|---|---|---|---|
| `CurrentPage` | `int` | `1` | Active page (consumer reads it via `[SupplyParameterFromQuery]`). |
| `TotalItems` / `PageSize` | `int` | (as `Pager`) | Same semantics as `Pager`. |
| `PageParameterName` | `string` | `"page"` | Query key written to hrefs. |
| `PageSizeParameterName` | `string` | `"pageSize"` | Query key for the page-size selector. |
| `HrefBuilder` | `Func<int, int, string>?` | `null` | Builds the href from (page, pageSize) for custom routes (e.g. `/books/page/3`). When null, uses `NavigationManager.GetUriWithQueryParameters`, keeping other query values; page 1 omits the page parameter. |
| `ShowNumbers`, `ShowFirstLast`, `ShowDescription`, `DisableResponsive`, labels | | (as `Pager`) | Parity with `Pager`. |
| `ShowPageSizeSelector` | `bool` | `false` | Renders the page sizes as links (`pager__page-size-option`, active one marked with `aria-current`). Each sets the page size and returns to page 1. Links were chosen over a GET form because a form needs script (or a separate submit button) to apply a selection, and inline script conflicts with a strict Content Security Policy. |

- Unavailable controls (e.g. Previous on page 1) render as `<a role="link" aria-disabled="true">` with no href (links can't be disabled); the current page gets `aria-current="page"`. Link targets are clamped to the page range, as `Pager.GoToPageAsync` clamps.
- **Shared implementation (TileBase/TileFrame pattern):** the shared parameters, range validation, `TotalPages`, `Window` and CSS classes live in `PagerBase` (derivable only within the assembly). `PagerFrame.razor` renders the markup for both components, buttons for `Pager` and links for `LinkPager`, and owns the scoped stylesheet (`Pager.razor.css` renamed to `PagerFrame.razor.css`, plus link/`aria-disabled`/page-size-option rules). `Pager` keeps its public API and markup.
- No `CurrentPageChanged` callback (there is nothing to call in SSR). This is documented as the key difference from `Pager`.

### 2. LinkTile (fix, `.Tiles`)
`LinkTile` already renders `<a href>` and navigates in SSR. Changes in `TileFrame.razor`:
- Attach `@onclick` only when `Owner.Clicked` has a delegate (a `ClickHandler` property returns a default `EventCallback` otherwise, which Blazor omits), so the render tree carries no dead handler.
- Image fallback: when `!RendererInfo.IsInteractive`, do not depend on `@onerror`. Render the abbreviation avatar with the image layered over it as a CSS `background-image` (`.tile-image-overlay`, URL escaped for CSS). A background that fails to load draws nothing, so the avatar shows through. (A broken `<img alt="">` was tried first, but Chrome still draws a broken-image icon when the image has a CSS size.)
- Footer `@onclick:stopPropagation` is harmless in SSR. Leave it.
- `Tile` (button-based) is interactive-only by nature. Document that SSR apps should use `LinkTile`.

### 3. ResultAlert (fix, `.Functionally`)
- Render the close button only when `ShowCloseButton && IsInteractive`. In static SSR the button is omitted, since it could never fire `OnDismiss`. No new parameters.
- Document in the README that `ShowCloseButton` / `OnDismiss` have no effect under static SSR.
- `OnResultRendered` / `OnErrorsShown` / `OnSuccessShown` callbacks: verify they still fire during static render (they are invoked from lifecycle methods, not events). Add tests.

### 4. StaticDialog (new, `.Modal`)
A modal that opens and closes with browser features only, and can post a form back to the server.

- Derives from `BaseComponent`, not `ModalDialogBase` (that base injects `IJSRuntime` and opens with interactive `ShowAsync`). Reuses `ModalDialogSizeMetadata`, `ModalDialogPositionMetadata` and the global `Modal.css` classes, plus a `static-dialog` marker class. `Size` defaults to `Medium`.
- Renders `<dialog id="@Id" class="modal-dialog … static-dialog" aria-labelledby="{Id}-title" aria-describedby="{Id}-summary" closedby="@(LightDismiss ? "any" : "closerequest")">` with the same header/body/footer structure as `ModalDialog`. `aria-describedby` renders only when `Summary` is set.
- Opening: a companion `DialogTrigger` component renders `<button type="button" commandfor="@DialogId" command="show-modal" aria-haspopup="dialog">@ChildContent</button>`. It takes `DialogId` (required), `ChildContent` and `RemainingAttributes` (class, `aria-label`, etc.). The attribute splat comes first, so it can't override `type`, `commandfor` or `command`.
- Closing: the close and cancel buttons use `command="close"`.
- **Form is optional:** setting `FormName` wraps the body and footer in `<form method="post" @formname="@FormName" @onsubmit="OnSubmit" data-enhance>` with `<AntiforgeryToken />`; the submit button (`ShowSubmitButton`, default `true`) renders only with a form. The post binds through `[SupplyParameterFromForm]`, and the `OnSubmit` callback runs on the server when the form posts (added during implementation: without it a page has no clean hook for the post). Without `FormName` the dialog is a plain informational modal. Consumers wanting `EditForm` validation can put their own form in `ChildContent` instead.
- `ShowCancelButton` defaults to `false` (an informational dialog closes with the close button, Esc or light dismiss).
- `FooterContent` (`RenderFragment?`): rendered in the footer before any cancel/submit buttons. The footer renders when `FooterContent`, the cancel button or the (form) submit button is present.
- `OpenOnRender` renders the `open` attribute plus `data-open-on-render` for server-driven cases (e.g. re-show after a failed validation post). `open` alone is non-modal, so `Modal.ssr.js` upgrades it with `showModal()`.
- Parameters: `Id` (required), `Title`, `Summary`, `ChildContent`, `FooterContent`, `FormName`, `OnSubmit`, `ShowCloseButton` (default `true`), `ShowCancelButton` (default `false`), `ShowSubmitButton` (default `true`, form only), `SubmitButtonText`, `CancelButtonText`, `Position`, `LightDismiss` (default `false`, matching `ModalDialog`), `OpenOnRender`.
- The close button, backdrop and sizing use the existing `ModalDialog` styles and `Modal.css` tokens. No new customization parameters.
- `wwwroot/Modal.ssr.js` (optional classic script, include once after `blazor.web.js`; external file so it works under a strict Content Security Policy) acts only on `dialog.static-dialog`, with one document-level click listener and an `enhancedload` listener:
  1. **Invoker commands fallback:** when `"command" in HTMLButtonElement.prototype` is false, handle `button[commandfor]` clicks for `show-modal` / `close`.
  2. **Light-dismiss fallback:** when `"closedBy" in HTMLDialogElement.prototype` is false, close the top `closedby="any"` modal when both the pointer press and the click land outside its box. Positions are tested rather than the click target, because in Chrome a backdrop click targets `<html>`, not the dialog. Keyboard-generated clicks (`detail === 0`) are ignored.
  3. **Close on link click:** a click on `a[href]` inside an open StaticDialog closes it *before* navigation, so enhanced navigation never patches an open modal.
  4. **Enhanced navigation cleanup:** on `enhancedload`, close StaticDialogs not marked `data-open-on-render`. Found during verification: Blazor's DOM update removes the `open` attribute from a modal dialog but Chrome keeps it in the top layer (`:modal` stays true), leaving the page inert behind an invisible modal; `close()` ignores a dialog without the attribute, so the script restores it first.
  5. **`OpenOnRender` upgrade:** on load and after each `enhancedload`, `close()` then `showModal()` dialogs marked `data-open-on-render` that aren't already modal.
- Testing: bUnit covers the markup (100% line and branch). The script was verified in headless Chrome over CDP against the SSR sample, both natively and with the features simulated as missing (prototype properties removed and native activation cancelled by a test-only shim), so the fallback paths ran. Chrome's `--disable-blink-features` flags did not turn the features off.

### 5. SwitchInput (new, `.ToggleSwitch`)
A switch is a checkbox with a different look, so the SSR version is a plain form control.
- Renders `<input type="checkbox" role="switch" name="@Name" value="@Value" id="…" checked="@Checked">` + `<label for>` (only when `Label` is set) inside a `div.switch-input` wrapper that takes the extra attributes, as `ToggleSwitch` does.
- **Self-contained styling:** `ToggleSwitch` gets its switch look from Bootstrap classes, so it is a plain checkbox in apps without Bootstrap. `SwitchInput.razor.css` draws the track and thumb itself on an `appearance: none` checkbox, with `--switch-input-*` tokens (`ToggleColor` sets `--switch-input-on-color`), focus/disabled states, reduced-motion support, and the `toggle-*` size classes from `ToggleSizeMetadata`.
- Parameters: `Name` (required), `Value` (`string`, default `"true"`), `Checked` (default `false`), `Label`, `ToggleColor`, `Disabled`, `Id` (generated when unset), `AriaDescribedBy` (on the input).
- **Unchecked posts:** browsers omit unchecked checkboxes, so a model `bool` that defaults to `true` would stay `true`. `EmitHiddenFalse` (`bool`, default `true`) renders `<input type="hidden" name="@Name" value="false">` **after** the checkbox: tested against .NET 10, Blazor's `[SupplyParameterFromForm]` and `[SupplyParameterFromQuery]` binding both take the **first** value, so a checked switch binds `true` and an unchecked one binds `false` (the ASP.NET MVC `CheckBox` convention). It is not rendered when `Disabled`, since disabled inputs aren't submitted.
- Usage mode (a): inside a posted form, bound with `[SupplyParameterFromForm]`. Usage mode (b): inside a `method="get"` filter form, read with `[SupplyParameterFromQuery]`. Document both with samples.
- Consider (later) whether the `EditForm`-bound case should be an `InputBase<bool>` derivative (`InputSwitch`) for validation integration. It is out of scope unless requested.
- Existing `ToggleSwitch`: no changes needed beyond documenting that it requires interactivity.

### 6. PopoverMenu (new, `.Menus`)
A flyout built on the Popover API. The browser handles the outside click, Esc, top-layer rendering and returning focus to the trigger. Hand-built `<details><summary>` menus get none of these, and they stay open across enhanced navigation.
- Markup: a root `<div class="d20tek-flyout-menu d20tek-popover-menu [size]">` (takes `RemainingAttributes`) holding the trigger `<button type="button" popovertarget="@PopupId" aria-controls="@PopupId" aria-haspopup="menu" style="anchor-name: --…">` (kebab SVG / `TriggerIcon` / `Trigger` content) and the popup `<div id="@PopupId" popover="auto" role="menu" aria-label="@TriggerAriaLabel" class="d20tek-flyout-menu__popup d20tek-popover-menu__popup …" style="position-anchor: --…">`. As with `PopoverPanel`, no `aria-expanded` is rendered (verified in Chrome's accessibility tree).
- Parameters kept from `FlyoutMenu` with the same meaning: `Items`, `ChildContent`, `TriggerIcon`, `TriggerAriaLabel`, `TriggerCssClass` (as in `PopoverPanel`: when set, the built-in `d20tek-popover-menu__trigger--default` look is omitted so classes such as Bootstrap's `.btn` aren't overridden by `Menu.css`; decision reversed from appending as `FlyoutMenu` does, after the sample showed `.btn` styling wiped out), `Id`, `Placement`, `Offset` (`--d20tek-menu-offset`), `FlipEnabled` (`--no-flip` modifier), `Disabled`, `Animate`, `MenuCssClass`, `Size` (default `Medium`). Changed: `Trigger` is a `RenderFragment?` with the button's content, not `RenderFragment<FlyoutMenuContext>` (its `Toggle` callback can't run in SSR). Dropped: `Boundary`, `ShiftEnabled`, `SingleOpen`/`GroupName` (auto popovers allow one open), `CloseOnScroll`, `CloseOnOutsideClick` (always on), `ZIndex` (the top layer ignores it), `OnOpen`/`OnClose`, `IsOpen`.
- **Links only for v1.** `MenuEntryRenderer.RenderStatic` renders `MenuLinkItem`, `MenuHeaderItem` and `MenuSeparatorItem` with a `default` `EventCallback` (`EventCallback.Empty` carries a no-op delegate, so Blazor would emit a click handler), and skips `MenuActionItem` with a `Debug.WriteLine` warning. `PopoverMenu` cascades itself: `MenuLink` children render without the roving `tabindex="-1"`, and `MenuItem` children render nothing (with the same warning). `CloseOnClick` is ignored, since navigation replaces the page. Form-post actions are a possible later addition.
- **Placement:** shared with `PopoverPanel` through `Shared/PopoverAnchor.cs` (dashed-ident anchor names and placement classes) and combined CSS selectors. The offset margin applies on the placement side only, so the popup is flush with the trigger's aligned edge (this also fixed a 6px cross-axis shift in `PopoverPanel`). Fallback where anchor positioning is unsupported: the same fixed top-right position as `PopoverPanel` (decision: CSS-only, no JS measurement).
- `popover="auto"` gives single-open behavior within the document for free (opening one auto popover closes others that aren't its ancestors), which covers `SingleOpen`.
- **Keyboard:** Esc, focus return and outside click come from the browser. Menu links keep their natural tab order, so without the script Tab moves through them. `Menu.ssr.js` adds ArrowDown/ArrowUp (wrapping), Home/End and type-ahead over enabled items; focuses the first item on open (a capturing `toggle` listener); ArrowDown/ArrowUp on the trigger opens with the first/last item focused; Tab calls `hidePopover()`, so focus returns to the trigger and the default Tab action moves past the menu.
- Link entries close the menu before navigation and after `enhancedload` (the `PopoverPanel` handlers now also cover `.d20tek-popover-menu__popup`). Without the script, links still navigate and the popover closes on a full page load.
- The popup keeps `d20tek-flyout-menu__popup`, so `Menu.css` tokens, dark theme, sizes, animation and item styles are shared with `FlyoutMenu`; `.d20tek-popover-menu__popup` only resets the browser's popover placement and keeps `::backdrop` transparent. The default trigger's open look comes from `:has(> .d20tek-popover-menu__popup:popover-open)`.
- Testing: bUnit covers the markup (100% line and branch on `PopoverMenu`, `PopoverAnchor`, `MenuEntryRenderer`, `MenuLink`, `MenuItem`, `MenuMarkup`). Verified in headless Chrome over CDP against the SSR sample: open/close, first-item focus, BottomEnd/TopStart geometry, flip, transparent backdrop, expanded state in the accessibility tree, arrows/Home/End/type-ahead (skipping a disabled link), Esc focus return, trigger ArrowUp/ArrowDown, Tab closing, single open, outside click, link clicks with enhanced navigation leaving the menu closed, and with the script blocked: Enter opens, Tab reaches the links, Esc closes.
- Sample: a `/popover-menu` page with row-action kebab menus built from `Items`, an "Account" menu with a text trigger and child components (header, disabled, external and destructive links), and placement examples.

### 7. PopoverPanel (new, `.Menus`)
A popover disclosure that holds arbitrary content. It covers the common SSR header pattern of collapsing the navigation links and a search form into a hamburger panel on small screens. Today that pattern is typically hand-built with `<details><summary>`, which doesn't close on an outside click, Esc, or enhanced navigation. Unlike `PopoverMenu`, it has no `role="menu"`, so it can contain forms, inputs and any markup, and it follows the ARIA disclosure pattern recommended for site navigation.

- Markup: a wrapper `<div class="d20tek-popover-panel">` (takes `RemainingAttributes`) holding the trigger `<button type="button" popovertarget="@PanelId" aria-controls="@PanelId" aria-label="@TriggerAriaLabel" style="anchor-name: --…">` and the panel `<div id="@PanelId" popover="auto" class="d20tek-popover-panel__panel …" style="position-anchor: --…">@ChildContent</div>`. The browser exposes the expanded state of a `popovertarget` invoker (verified in Chrome's accessibility tree), so no `aria-expanded` is rendered.
- Parameters (`TriggerIcon` was dropped during implementation: `OpenIcon` covers it):

| Parameter | Type | Default | Purpose |
|---|---|---|---|
| `ChildContent` | `RenderFragment` | (required) | Panel content: `<nav>`, a search `<form>`, anything. |
| `Trigger` | `RenderFragment?` | `null` | Custom trigger content, e.g. a text label. Replaces the icons (no icon swap). |
| `OpenIcon` | `RenderFragment?` | `null` | Icon shown while the panel is closed. Overrides the built-in hamburger SVG. |
| `CloseIcon` | `RenderFragment?` | `null` | Icon shown while the panel is open. Overrides the built-in "X" SVG. |
| `ShowCloseIcon` | `bool` | `true` | Swap to the close icon while open, via `.d20tek-popover-panel:has(> :popover-open)` (no script). When `false` the open icon stays. |
| `TriggerAriaLabel` | `string?` | `"Menu"` | Accessible name for the trigger; null or blank omits it (for a text `Trigger`). |
| `Id` | `string?` | generated | Stable panel id. The anchor name is derived from it, with characters invalid in a CSS ident replaced by `-`. |
| `Placement` | `MenuPlacement` | `BottomEnd` | Maps to a `position-area` class (e.g. `BottomEnd` → `bottom span-left`), with `position-try-fallbacks: flip-block, flip-inline`. |
| `AnchorName` | `string?` | `null` | Anchor the panel to an app element (e.g. the site header). Accepts `site-header` or `--site-header`; the app declares `anchor-name` on that element. The trigger then gets no `anchor-name`. |
| `FullWidth` | `bool` | `false` | Panel sits directly below the anchor at its width (`top: anchor(bottom); left: anchor(left); width: anchor-size(width)`; explicit width because the browser's default popover style is `width: fit-content`). Replaces the placement class. |
| `PanelCssClass` / `TriggerCssClass` | `string?` | `null` | Extra classes. With `TriggerCssClass` set, the built-in trigger look (`__trigger--default` modifier) is omitted, so classes such as Bootstrap's `.btn` aren't overridden by `Menu.css`, which loads later with equal specificity. |

- **Styles live in the global `Menu.css`** (decision: not a scoped `PopoverPanel.razor.css`). The wrapper is added to the `--d20tek-menu-*` token and dark-theme selectors, and the panel inherits them because it stays a DOM descendant of the wrapper in the top layer. The panel resets the browser's default popover styles (`margin: auto`, `inset: 0`, border, padding) and keeps its `::backdrop` transparent, because `Modal.css` styles `::backdrop` globally, which dimmed the page behind an open panel.
- **Fallback without anchor positioning:** a fixed panel at the top right (top from `--d20tek-popover-panel-top`, default `3.5rem`); `FullWidth` spans the viewport. Not verifiable in current Chrome.
- **Responsive use** (documented, not built in): apps render their inline nav/search for wide screens and wrap the same content in a `PopoverPanel` for narrow screens, toggled with their own media queries. A `HideAbove` breakpoint parameter is out of scope for v1.
- `wwwroot/Menu.ssr.js` (optional classic script, include once after `blazor.web.js`) acts on `.d20tek-popover-panel__panel` (and, since step 7, `.d20tek-popover-menu__popup`): it calls `hidePopover()` on the containing open panel when a link inside it is clicked or a form inside it is submitted (before navigation), and closes every open panel on `enhancedload` as a backstop, because popover open state is not an attribute and an enhanced-navigation DOM update leaves it open. Step 7 extended it to `PopoverMenu` and added menu keyboard support (see section 6).
- Works identically in interactive render modes (no `@onclick`).
- Testing: bUnit covers the markup (100% line and branch). Verified in headless Chrome over CDP against the SSR sample: open/close, Esc, outside click, icon swap, expanded state in the accessibility tree, full-width geometry against the header, four placements, enhanced search and link navigation leaving the panel closed, a GET filter form in a panel, and the wide/narrow header switch.
- Sample: a `/popover-panel` page with a site header like TomeShelf's (inline nav and search on wide screens, a full-width `PopoverPanel` anchored to the header below 64rem, and a "?" `DialogTrigger` + `StaticDialog` help), placement examples and a filter form panel. The layout's top bar has a "?" help `StaticDialog`; the sidebar layout is unchanged (decision).

## Cross-cutting Work
1. **Render-mode detection helper:** add `protected bool IsInteractive => RendererInfo.IsInteractive;` to `BaseComponent` (Core) so fixes read consistently.
2. **SSR sample app:** add `samples/D20Tek.FullSample.Ssr` (Blazor Web App, static SSR + enhanced navigation, no interactive render mode). Add one page per component exercising GET paging, form posts, dialog submit and menu links. Register it in `blazor-components.slnx`.
   - **Real-app migration check:** the sample's layout reproduces the motivating app's header (TomeShelf). The sample's own header puts nav links and a GET search form inline on wide screens, and inside a `PopoverPanel` anchored to the header (`AnchorName`, `FullWidth`, custom `OpenIcon`/`CloseIcon`) below 64rem. A "?" `DialogTrigger` opens an informational `StaticDialog` (`LightDismiss`, markdown body, `FooterContent` link, no form). Verify: outside click, Esc, link click and search submit all leave the panel/dialog closed after enhanced navigation; the dialog works with the `Modal.ssr.js` fallbacks forced on.
3. **Tests (bUnit):** for each fixed component, render with a non-interactive `RendererInfo` (bUnit `SetRendererInfo(new RendererInfo("Static", false))`) and assert no `blazor:onclick` handlers are emitted and the fallback markup is present. For new components, assert the href/query generation (`LinkPager`), hidden-false emission (`SwitchInput`), `commandfor`/`command`/`popovertarget` wiring and id uniqueness (`StaticDialog`, `PopoverMenu`, `PopoverPanel`), no menu roles on `PopoverPanel` content, `OpenIcon`/`CloseIcon` and `AnchorName` output on `PopoverPanel`, and on `StaticDialog`: `aria-labelledby` matching the title id, no `<form>` when `ShowSubmitButton`/`FormName` are unset, form/antiforgery output when set, `FooterContent` rendering, and `DialogTrigger` attribute pass-through.
4. **Docs (SSR compatibility documented explicitly):**
   - Root README: a new "Static SSR support" section with a compatibility table covering **every** component and whether it works under static SSR (Yes / Yes, with limitations / Interactive only). Each limitation gets a note, e.g. `ResultAlert` hides its close button, and `Tile` needs interactivity, so SSR apps should use `LinkTile`. Also update the package table with the new components.
   - Per-package READMEs: a "Using with static SSR" section for each affected component. Done in the Pager and Menus READMEs (plus a note in Vertically). Modal, ToggleSwitch, Tiles and Functionally have no package README (every package ships the root README), so their SSR usage lives in the root README's "Static SSR support" section (decision).
   - The optional `Modal.ssr.js` / `Menu.ssr.js` scripts: what they do and how to include them.
   - CHANGELOG / ReleaseNotes entries.
   - The SSR sample app's home page lists the same SSR-compatible components and links to each demo page, so the docs and the sample stay in sync. The rows for components without a demo page (Spinner, MarkdownView, TogglePanel, ResultView, ResultValidator, Timer) were verified in a throwaway static SSR app over CDP, not assumed.
5. **Live demo:** decide whether the SSR sample also deploys alongside `components.d20tek.com` (out of scope for this branch unless requested).

## Suggested Order
1. Cross-cutting: the `BaseComponent.IsInteractive` helper + the SSR sample app skeleton (gives a place to verify everything else).
2. `LinkTile` fix and `ResultAlert` fix (small, validates the test approach).
3. `LinkPager`.
4. `SwitchInput`.
5. `StaticDialog` + `Modal.ssr.js`.
6. `PopoverPanel` + `Menu.ssr.js` (simplest popover; establishes the shared popover CSS/anchor placement).
7. `PopoverMenu` (builds on the `PopoverPanel` plumbing).
8. Docs, README table, changelog, release notes.
9. SSR sample completeness: a page for every component that supports static SSR, modeled on the Wasm sample, and a tile-based home page (see below).
10. `OffsetLinkPager<T>` in `.Vertically`: a static SSR sibling of `OffsetPager<T>` (see below).
11. Static SSR timers: `Timer`, `SpanTimer` and `CountdownTimer` render correctly without interactivity and tick with an optional `Timer.ssr.js` (see below).

### Step 9: SSR sample pages and home page
Every component marked "Yes" or "Yes, with limitations" in the README compatibility table gets a page in `samples/D20Tek.FullSample.Ssr`, so the sample shows the whole SSR story, not only the new components.

- **New pages**, modeled on the Wasm pages (same sections, examples and wording where it still holds):
  - `/spinners` (Spinner) and `/content-spinner` (ContentSpinner): the static example sections (default, label, label placement, colors, types, styles, sizes, content). The Wasm "Parameters" panel (`@bind` inputs plus a `ToggleSwitch`) becomes a GET form (text inputs, selects and a `SwitchInput`) read back with `[SupplyParameterFromQuery]`, and the "Visibility" button becomes a link that toggles `?visible=`.
  - `/markdown-view` (MarkdownView): the static sections (default, tables, task lists, code blocks with the copy button). The live `oninput` editor becomes a POST form (`textarea` plus a Render button) that renders the posted markdown.
  - `/toggle-panel` (TogglePanel): the static sections. The parameters panel becomes a GET form, and the page says that the panel opens and closes natively while `IsOpenChanged`/`OnToggle` don't fire. The Wasm "two-way binding with `@bind-IsOpen`" section becomes "set the starting state from the URL" (a link that sets `?open=`).
  - `/result-view` (ResultView): the Show Success / Show Failure / Reset buttons become links (`?state=success|failure|empty`). The "Simulate Loading" button is dropped because static SSR has no second render; the Loading template is still shown with `?state=loading`.
  - `/result-validator` (ResultValidator): the same registration form as an `EditForm` with `FormName` posting to the server, with the same validation rules and messages. `ResultValidator.HandleResult` runs in the submit handler.
- **Existing pages stay** (Link Pager, Popover Menu, Popover Panel, Result Alert, Static Dialog, Switch Input, Tiles); they already cover their components.
- **Project setup:** reference the Spinner, Markdown and TogglePanel projects; register `AddMarkdownRenderer()` and `AddResultValidator()` in `Program.cs`; link `markdown-view.css` and include `markdown-copy.js` in `App.razor`.
- **Home page:** replace the bulleted demo list with a grid of `LinkTile`s (`Size.Small`, Open Iconic icons, one-line descriptions), laid out and recolored like the Wasm `Index.razor` (`.component-grid` flex-wrap grid with the dark green tile tokens). It has one tile per SSR page, in alphabetical order. The intro paragraph stays, plus one line pointing to the README compatibility table for the components that need an interactive render mode.
- **Nav menu:** add the new pages, in alphabetical order.
- **Verification:** build, then visit every page in headless Chrome over CDP: each renders with the static renderer and no `blazor:` attributes, the forms round-trip (GET options, markdown POST, validator POST), the links change state, and the home page tiles link to every page.
- **Found during implementation:**
  - `[SupplyParameterFromQuery]` doesn't bind enums, so the option forms read strings and parse them (`SampleOptions.ParseEnum`, with the shared size list).
  - ResultView: a page property that builds a new `Result` on every render never settles in static SSR. `ResultView` raises `OnStateChanged` for each new instance, the callback re-renders the page, and the static renderer waits for quiescence, so the request hangs. The page builds its result once in `OnParametersSet` (the Wasm page keeps it in a field, so it never hit this).
  - ResultValidator: with enhanced form handling (`Enhance`), Blazor's DOM update can leave a field's old `ValidationMessage` in place after that field becomes valid. The server response is correct, and the same happens with a plain `DataAnnotationsValidator`, so it's framework behavior. The validator form uses a full-page post (no `Enhance`), with a comment explaining why.
  - `AddResultValidator()` is optional (it only sets a default field selector), so the sample registers only `AddMarkdownRenderer()` and `RegistrationService`, as the Wasm sample does.

### Step 10: OffsetLinkPager&lt;T&gt; (new, `.Vertically`)
`OffsetPager<T>` wraps `Pager` and raises `OnPageQuery` from its button callbacks, so it needs interactivity. `OffsetLinkPager<T>` is its static SSR sibling: it takes the same `PageOf<T>` and renders a `LinkPager`, just as `OffsetPager<T>` renders a `Pager`. The name follows the behavior-naming decision (`LinkPager` → `OffsetLinkPager`). It also works in interactive render modes.

- **Parameters:**
  - The same as `OffsetPager<T>`, with the same defaults: `Page`, `ShowNumbers`, `ShowFirstLast`, `ShowDescription`, `ShowPageSizeSelector`, `PageSizeOptions`, `BoundaryCount`, `MiddleCount`, `DisableResponsive`, `Size` (default `Small`), `IsVisible`, `RemainingAttributes`.
  - Passed through from `LinkPager`: `PageParameterName`, `PageSizeParameterName`, `HrefBuilder`.
  - No `OnPageQuery`: the page and page size travel in the URL.
- **Mapping** (the same as `OffsetPager<T>`): `CurrentPage` = `Page.PageNumber` (1 when null), `PageSize` = `Page.PageSize` (else the first `PageSizeOptions` entry, else 10), `TotalItems` = `Page.TotalCount` clamped to `int.MaxValue`. Move this mapping into a small internal helper that both components use, so they can't drift.
- **Reading the request back:** the consumer reads `page` and `pageSize` with `[SupplyParameterFromQuery]` and builds the `PagedRequest`. Documented with a sample in the Vertically README; no new public helper API in v1.
- **Tests (bUnit, 100% line and branch):** the mapping (including a null `Page` and a `TotalCount` above `int.MaxValue`), the hrefs it produces (query keys, `HrefBuilder`), parameter pass-through to `LinkPager`, `IsVisible`, and no `blazor:` attributes under the static renderer. Existing `OffsetPager<T>` tests still pass after the helper refactor.
- **Docs:**
  - Vertically README: an `OffsetLinkPager<T>` section replacing the "use `LinkPager`" note.
  - Root README: components list, package table, a compatibility row (Yes), and the OffsetPager row pointing to `OffsetLinkPager<T>`.
  - The v1.11.23 release notes and the Vertically package description.
- **Sample:** the SSR sample references `.Vertically` and gets an `/offset-link-pager` page (a `PageOf<T>` built from an in-memory list, query-string paging, a page-size selector), plus a home page tile and a nav link.
- **Verification:** headless Chrome over CDP: paging and page-size links navigate with enhanced navigation, the list and pager agree on the page, and out-of-range query values are clamped.
- **Done:** `OffsetLinkPager<T>` and the shared internal `OffsetPageMetrics` helper (`OffsetPager<T>`'s 12 tests pass unchanged); 100% line and branch coverage on all three classes. Labels such as `PreviousLabel` reach `LinkPager` through the attribute splat, as they reach `Pager` today. The sample page pages 137 items with a `PagedRequest` built from the query; `?page=999` shows an empty list with links clamped to page 14, and invalid values fall back to page 1 and the first page size.

### Step 11: Static SSR timers (fix, `.Timer`)
Today the timers tick from a server-side `System.Threading.Timer` and re-render, which needs a circuit. Under static SSR they render once and freeze: `Timer` and `SpanTimer` show their full duration, and `CountdownTimer` shows `"..."` because its display is only set on the first tick. Their markup is already static HTML (an SVG ring plus a label), so this is a fix in place, like `LinkTile` and `ResultAlert`, not a new sibling: the same components work in every render mode.

- **Server side (`TimerBase`):** start the `System.Threading.Timer` only when `IsInteractive`. Without interactivity there is nothing to re-render, and the timer would only run until the request ends. Interactive behavior is unchanged.
- **Correct first render:** `CountdownTimer` computes its display during initialization instead of waiting for the first tick, so a static page shows the real remaining time (this also removes the one-second `"..."` in interactive apps). The display text moves into a `<span class="base-timer__display">` so a script can update it without touching the label.
- **Data attributes (static render only):** the root `role="timer"` element gets the values a script needs:
  - `Timer`/`SpanTimer`: `data-d20tek-timer="radial"`, `data-remaining`, `data-duration`, `data-warning`, `data-alert`, the three path colors, and `data-expiration-message`.
  - `CountdownTimer`: `data-d20tek-timer="countdown"`, `data-remaining-ms` (milliseconds to `CountdownTarget` at render time), and `data-expiration-message`. Counting from the server's remaining time, not the absolute target, keeps a wrong client clock from skewing it.
  - Interactive renders omit them, so a prerendered timer stops being script-driven once Blazor takes over.
- **`wwwroot/Timer.ssr.js`** (optional classic script, include once after `blazor.web.js`, like the Modal and Menus scripts): one shared interval ticks every element with `data-d20tek-timer`. It ports the label formats (`m:ss`, `h:mm:ss`, `dD h:mm:ss`), the ring's dash-array fraction and the warning/alert colors from the C# helpers, measures elapsed time with `performance.now()` so throttled background tabs catch up, picks up new timers after `enhancedload`, and stops driving an element that lost its data attribute or left the DOM. At zero it shows the expiration message and dispatches a bubbling `d20tek:timer-expired` DOM event, the static stand-in for `TimerExpired`.
- **Without the script:** each timer shows the correct value for the moment the page was rendered.
- **Limitations (documented):** `TimerExpired` doesn't fire and `ResetTimer()` has no effect under static SSR; a duration timer starts counting when the page loads.
- **Tests (bUnit, 100% line and branch on changed code):** static renderer: data attributes present and correct, no server timer started, `CountdownTimer` shows the real remaining time; interactive renderer: no data attributes, ticking and `TimerExpired` unchanged (existing tests). C# formatting stays the source of truth; the script's formats are checked against it in the browser verification.
- **Docs:** README compatibility rows become "Yes, with limitations"; the optional scripts section gains `Timer.ssr.js`; the v1.11.23 release notes and the Timer package description.
- **Sample:** `/timer`, `/span-timer` and `/countdown-timer` pages in the SSR sample, modeled on the Wasm pages (their parameter panels become GET forms, and reset buttons become links that reload the page), plus home tiles and nav links; `App.razor` includes `Timer.ssr.js`.
- **Verification:** headless Chrome over CDP: labels and rings tick each second and match the C# formats, colors change at the thresholds, the expiration message and `d20tek:timer-expired` event appear at zero, a countdown with hours and days formats correctly, timers on a page reached by enhanced navigation tick, and with the script blocked each timer shows its correct static value.
- **Done:**
  - `TimerBase` gained `ElementAttributes` (the splat for the root element: `RemainingAttributes`, plus `ScriptAttributes` when static) and a virtual `ScriptAttributes` (empty by default, so third-party `TimerBase` subclasses are unaffected). `RadialTimer` and `CountdownTimer` override it.
  - The existing timer tests now mark their bUnit contexts interactive (`UseInteractiveRenderer()`): bUnit throws when a component reads `RendererInfo` and no renderer info was set. The `CountdownTimer` markup tests expect the `base-timer__display` span and the real remaining time instead of `...`. New `TimerStaticRenderTests` cover the static path, including a tick to zero without a server timer and a `TimerBase` subclass without script attributes.
  - Coverage: 100% line and branch on the changed code; the only gaps left in `TimerBase` are two existing `Dispose` branches (`Dispose(false)` and a repeated dispose).
  - Browser parity check: right after load, the script's first tick reproduces exactly the label, dash array and color the server rendered for all 19 radial timers and every countdown on the sample pages.
  - Behavior note: because `CountdownTimer` now formats its display during initialization, an empty `ExpirationMessage` throws during the first render instead of on the first tick (the formatter already rejected it).

## Decisions
- `SwitchInput` supports both usage modes: posted form and GET filter form.
- Names describe behavior (`LinkPager`, `StaticDialog`, `SwitchInput`, `PopoverMenu`). No `Ssr` prefix. SSR compatibility is documented per component in the READMEs and shown in the SSR sample.
- `PopoverMenu` v1 supports links (plus separators and headers) only.
- `ResultAlert` hides its close button when not interactive.
- `PopoverPanel` and `StaticDialog` must be able to replace TomeShelf's hand-built header menu (`<details class="site-menu">`) and `HelpPopup` + `help.js`. That drove `OpenIcon`/`CloseIcon`, `AnchorName`, the link-click close, the optional dialog form, `FooterContent`, `DialogTrigger` content/attributes and the `Modal.ssr.js` fallbacks. The close button, accessible name and backdrop styling stay as planned, with no new customization parameters.
- Header flyouts mixing links and a search form are served by a separate `PopoverPanel` (in `.Menus`) rather than by widening `PopoverMenu`. A form can't live inside `role="menu"`, and ARIA guidance prefers a disclosure pattern for site navigation.
