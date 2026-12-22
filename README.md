[![CI/CD Build](https://github.com/d20Tek/blazor-components/actions/workflows/blazor-components-ci.yml/badge.svg)](https://github.com/d20Tek/blazor-components/actions/workflows/blazor-components-ci.yml)
[![Release](https://github.com/d20Tek/blazor-components/actions/workflows/release.yml/badge.svg)](https://github.com/d20Tek/blazor-components/actions/workflows/release.yml)
[![NuGet](https://img.shields.io/nuget/v/D20Tek.BlazorComponents.All.svg)](https://www.nuget.org/packages/D20Tek.BlazorComponents.All)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

# d20Tek Blazor-Components

## Introduction
This package suite provides custom, reusable Blazor components. These components are easy to use right out of the box, so developers can focus on building their applications. To keep the libraries small and independent, we have a project and NuGet package for each component, so that developers can just include what they need (and a huge component library).

**Live demo:** [components.d20tek.com](https://components.d20tek.com)

Supported components: Spinner, ContentSpinner, Timer, SpanTimer, CountdownTimer, Tile, LinkTile, ToggleSwitch, SwitchInput, ModalDialog, ModalFormDialog, MessageBox, StaticDialog, DialogTrigger, MarkdownView, TogglePanel, FlyoutMenu, PopoverMenu, PopoverPanel, ResultValidator, ResultAlert, ResultView, Toast, ResultToast, Pager, LinkPager, OffsetPager, and OffsetLinkPager.

Many components also work in Blazor apps that use static server-side rendering (no interactive render mode). See [Static SSR support](#static-ssr-support) for which ones, and for the components built for it.

Components ship grouped by package, so a single package can contain more than one component:

| NuGet package | Components |
| --- | --- |
| `D20Tek.BlazorComponents.Spinner` | Spinner, ContentSpinner |
| `D20Tek.BlazorComponents.Timer` | Timer, SpanTimer, CountdownTimer |
| `D20Tek.BlazorComponents.Tiles` | Tile, LinkTile (isolated CSS, no link needed) |
| `D20Tek.BlazorComponents.Toast` | Toast (ToastProvider) |
| `D20Tek.BlazorComponents.ToggleSwitch` | ToggleSwitch, SwitchInput |
| `D20Tek.BlazorComponents.Modal` | ModalDialog, ModalFormDialog, MessageBox, StaticDialog, DialogTrigger (link `Modal.css`) |
| `D20Tek.BlazorComponents.Markdown` | MarkdownView |
| `D20Tek.BlazorComponents.Menus` | FlyoutMenu, PopoverMenu, PopoverPanel (link `Menu.css`) |
| `D20Tek.BlazorComponents.TogglePanel` | TogglePanel |
| `D20Tek.BlazorComponents.Functionally` | ResultValidator, ResultAlert, ResultView, ResultToast |
| `D20Tek.BlazorComponents.Pager` | Pager, LinkPager |
| `D20Tek.BlazorComponents.Vertically` | OffsetPager, OffsetLinkPager |

### The "All" meta-package
references the full component suite (Functionally, Markdown, Menus, Modal, Pager, Spinner, Tiles, Timer, Toast, TogglePanel, ToggleSwitch, and Vertically) through a single `PackageReference`.

> Note: because the meta-package includes the Menus, Modal, and Toast components, apps that use `All` still need to link their static CSS files - see [Component-Specific Setup](#component-specific-setup) below.

## Installation
These libraries are in NuGet packages so they are easy to add to your project. To install these packages into your solution, you can use the Package Manager. In PM, please use the following commands:
> Tip: omit the `-Version` argument to install the latest published version of any package.
> The 1.11.23 examples below are for the next patch release and are not available on NuGet yet.
```  
PM > Install-Package D20Tek.BlazorComponents.Spinner -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Tiles -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Timer -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Toast -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.ToggleSwitch -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Modal -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Markdown -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Menus -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.TogglePanel -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Functionally -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Pager -Version 1.11.23
PM > Install-Package D20Tek.BlazorComponents.Vertically -Version 1.11.23
``` 

Or install everything at once with the meta-package:
```  
PM > Install-Package D20Tek.BlazorComponents.All -Version 1.11.23
```

To install in the Visual Studio UI, go to the Tools menu > "Manage NuGet Packages". Then search for D20Tek.BlazorComponents.Spinner and install it from there.

Read more about this release in our [Release Notes](ReleaseNotes.md).

## Usage
Once you've installed the component NuGet package, you can start using it in your Blazor project. For this example we will use the Spinner component, but other components will follow the same usage pattern.

1. You must add our namespace to your Blazor project's ```_Imports.razor``` file to make our types available to all of your pages/components.
```
@using D20Tek.BlazorComponents
```
2. Place the component in your razor file (for example in your Index.Razor file):
```
<Spinner />
```
3. Many components have additional parameters that you can call (see the component documentation for list of available parameters).
```
<Spinner Type=SpinType.Pulse Label="Loading..." />
```
4. Further customization is available by defining your own CSS or styles on the component.
```
<Spinner Type=SpinType.Hourglass class="my-custom-spinner" style="color: red; height: 120px; width: 120px" />
```
5. The ContentSpinner component allows you to spin any child content, like an image.
```
<ContentSpinner Size=Size.Medium>
    <img src="./images/my-image.png" style="width: 100%; height: 100%" />
</ContentSpinner>
```

### Component-Specific Setup

Some components require a one-time setup step in addition to the standard usage above.

**ModalDialog / ModalFormDialog / MessageBox / StaticDialog** - These components use a static CSS file that must be linked in your app's `wwwroot/index.html` (Blazor WASM) or `App.razor` / `_Host.cshtml` (Blazor Server) inside the `<head>` tag:
```html
<link href="_content/D20Tek.BlazorComponents.Modal/Modal.css" rel="stylesheet" />
```

The modal inherits the host's `color-scheme` and exposes CSS custom properties (all prefixed with `--modal-`) so you can retheme it - including for dark mode - without overriding internal class names or using `!important`. Set the variables on the `.modal-dialog` selector (or a scope that contains it):
```css
.modal-dialog {
    --modal-surface: #1e1e2a;
    --modal-footer-bg: #171722;
    --modal-border-color: #33334a;
    --modal-title-color: #f5f5f7;
    --modal-summary-color: #a0a0b0;
    --modal-body-color: #e0e0e6;
}
```
The defaults reproduce the original light appearance, so existing apps are unaffected.

**Toast / ResultToast** - The Toast package uses a static CSS file that must be linked inside the `<head>` tag, and the `<ToastProvider />` component must be placed once in your layout (e.g. `MainLayout.razor`). Register the service with `builder.Services.AddToast();`:
```html
<link href="_content/D20Tek.BlazorComponents.Toast/Toast.css" rel="stylesheet" />
```
You can optionally configure app-wide default presentation settings that apply to every toast (both generic `Show` and `ResultToast.ShowResult`):
```csharp
builder.Services.AddToast(options =>
{
    options.Position = ToastPosition.TopRight;
    options.DefaultTimeout = TimeSpan.FromSeconds(4);
    options.ShowIcon = true;
    options.Dismissible = true;
    options.Animate = true;
});
```
These defaults cover presentation chrome only (`Position`, `DefaultTimeout`, `ShowIcon`, `Dismissible`, `Animate`). Values resolve in the order: **component built-in defaults -> app defaults (`AddToast`) -> per-call `configure`** on `Show`/`ShowResult`, so any individual call can still override the app defaults. Note that `DefaultTimeout` seeds the timeout for generic toasts and for `ResultToast` success toasts; `ResultToast` failure toasts remain sticky by default.
> Note: `ResultToast` (in the `D20Tek.BlazorComponents.Functionally` package) is built on top of Toast. When you install `Functionally`, the `D20Tek.BlazorComponents.Toast` package comes with it transitively, so no extra package reference is needed - but you still need the setup above: link `Toast.css`, add `<ToastProvider />` to your layout, and call `builder.Services.AddToast();`.

**Pager / OffsetPager** - The `Pager` component (in `D20Tek.BlazorComponents.Pager`) uses scoped CSS, so there is no static stylesheet to link. Its styles derive from `currentColor`, allowing it to adapt to any light, dark, or custom theme. `Pager` is fully controlled: bind `CurrentPage`/`CurrentPageChanged`, `PageSize`/`PageSizeChanged`, and `TotalItems`. Numbered pages use a MudBlazor-style anchored window controlled by two knobs, `BoundaryCount` (default 1) and `MiddleCount` (default 5, centered on the current page). The pager collapses its subcomponents (description, first/last, page-size selector, then numbers) as its container narrows using CSS container queries; set `DisableResponsive="true"` to opt out. Container queries require a modern browser (Chrome/Edge 105+, Firefox 110+, Safari 16+).
>
> `OffsetPager<T>` (in `D20Tek.BlazorComponents.Vertically`) wraps `Pager` for the D20Tek.Vertically paging types. Bind its `Page` parameter to a `PageOf<T>` result and handle `OnPageQuery`, which raises a new `PagedRequest` (one-based `PageNumber` plus `PageSize`) whenever the user navigates or changes the page size. For static SSR, `OffsetLinkPager<T>` wraps `LinkPager` the same way (see [Static SSR support](#static-ssr-support)).

**FlyoutMenu / PopoverMenu / PopoverPanel** - The `FlyoutMenu` component (in `D20Tek.BlazorComponents.Menus`) portals its popup to `<body>` and builds its items in code, so it uses a static CSS file that must be linked inside the `<head>` tag. `PopoverMenu` and `PopoverPanel` use the same file:
```html
<link href="_content/D20Tek.BlazorComponents.Menus/Menu.css" rel="stylesheet" />
```
Trigger it from the built-in kebab button or supply a custom `Trigger` fragment that receives the open state and a toggle callback. Populate it with data-driven entries (`MenuActionItem`, `MenuLinkItem`, `MenuSeparatorItem`, `MenuHeaderItem` bound via `Items`) or the equivalent templated child components (`MenuItem`, `MenuLink`, `MenuSeparator`, `MenuHeader`). Menus that share a `GroupName` enforce a single-open policy, and the `Size` parameter (`ExtraSmall` through `ExtraLarge`) controls item density. The menu ships light defaults and exposes `--d20tek-menu-*` CSS custom properties for theming:
```css
.d20tek-flyout-menu,
.d20tek-flyout-menu__popup {
    --d20tek-menu-bg: #1e1e1e;
    --d20tek-menu-color: #e6e6e6;
    --d20tek-menu-border: 1px solid #333333;
}
```
Dark mode is opt-in: add a `data-theme="dark"`, `data-bs-theme="dark"`, or `.dark` marker to an ancestor, or use `data-theme="auto"` to follow the OS `prefers-color-scheme`. Because the popup is portaled to `<body>` when open, place the dark marker on `<html>` or `<body>`; if it must live on an inner wrapper, add the `d20tek-menu--dark` class to the popup via the `MenuCssClass` parameter. The derived hover/active/focus states use `color-mix`, which requires a modern browser (Chrome/Edge 105+, Firefox 110+, Safari 16.2+).

### Samples:
For more detailed examples on how to use the D20Tek.BlazorComponents libraries, please review the following samples:

* [Sample - D20Tek.FullSample.Wasm](samples/D20Tek.FullSample.Wasm)
See this sample app running live at https://components.d20tek.com.
* [Sample - D20Tek.FullSample.Ssr](samples/D20Tek.FullSample.Ssr)
A Blazor Web App that uses static SSR only (no interactive render mode), with a demo page for each component built for static SSR.

## Static SSR support
Blazor Web Apps can render pages with static server-side rendering (SSR): the server renders HTML, `blazor.web.js` adds enhanced navigation and form handling, and there is no circuit or WebAssembly runtime. Components that rely on `@onclick`, JavaScript interop or timers don't respond in that mode, so some components have a sibling built for static SSR. The siblings live in the same packages and are named for what they do (`LinkPager`, `StaticDialog`), not for the render mode, because they also work in interactive render modes.

### Compatibility
| Component | Package | Static SSR | Notes |
| --- | --- | --- | --- |
| Spinner, ContentSpinner | Spinner | Yes | CSS animation only. |
| Timer, SpanTimer, CountdownTimer | Timer | Yes, with limitations | The server renders the correct value; the optional `Timer.ssr.js` makes them tick (see [Optional scripts](#optional-scripts)). `TimerExpired` doesn't fire (the script raises a `d20tek:timer-expired` DOM event instead), `ResetTimer()` has no effect, and a duration timer starts when the page loads. |
| Tile | Tiles | Interactive only | A `<button>` that raises `Clicked`. Use `LinkTile`. |
| LinkTile | Tiles | Yes, with limitations | Navigates with its `href`; `Clicked` doesn't fire. A failed image falls back to the initials avatar without `@onerror`. |
| Toast | Toast | Interactive only | Toasts are shown by a service at run time. |
| ToggleSwitch | ToggleSwitch | Interactive only | Use `SwitchInput`. |
| SwitchInput | ToggleSwitch | Yes | Built for static SSR. |
| ModalDialog, ModalFormDialog, MessageBox | Modal | Interactive only | Opened through JavaScript interop. Use `StaticDialog`. |
| StaticDialog, DialogTrigger | Modal | Yes | Built for static SSR. |
| MarkdownView | Markdown | Yes | Renders on the server. The code-block copy buttons need `markdown-copy.js`, as in interactive apps. |
| TogglePanel | TogglePanel | Yes, with limitations | Opens and closes natively (it renders `<details>`), and `IsOpen` sets the starting state. `IsOpenChanged` and `OnToggle` don't fire. |
| FlyoutMenu | Menus | Interactive only | Uses JavaScript interop and `@onclick`. Use `PopoverMenu`. |
| PopoverMenu, PopoverPanel | Menus | Yes | Built for static SSR. |
| ResultValidator | Functionally | Yes | Works in a posted `EditForm` (set `FormName`): call `HandleResult` from the submit handler, and the messages render with the response. See [Notes](#static-ssr-notes) about enhanced forms. |
| ResultAlert | Functionally | Yes, with limitations | The close button is hidden, since it could never raise `OnDismiss`. `OnResultRendered`, `OnErrorsShown` and `OnSuccessShown` still fire. |
| ResultView | Functionally | Yes | Pass a `Result` that stays the same between renders. See [Notes](#static-ssr-notes). |
| ResultToast | Functionally | Interactive only | Built on Toast. |
| Pager | Pager | Interactive only | Raises `CurrentPageChanged` from buttons. Use `LinkPager`. |
| LinkPager | Pager | Yes | Built for static SSR. |
| OffsetPager | Vertically | Interactive only | Wraps `Pager`. Use `OffsetLinkPager<T>`. |
| OffsetLinkPager | Vertically | Yes | Built for static SSR. |

### Static SSR notes
* **ResultView: keep the `Result` instance stable.** `ResultView` raises `OnStateChanged` when it receives a different `Result` instance. If the page creates the `Result` in a property or in markup (so each render makes a new one) and handles `OnStateChanged`, every callback re-renders the page and produces another new `Result`, so rendering never settles. In static SSR the server waits for rendering to finish, so the request never completes. Create the `Result` once, for example in `OnParametersSet`, and pass the field:
  ```razor
  <ResultView Result="_result" OnStateChanged="HandleStateChanged">...</ResultView>

  @code {
      private Result<Order>? _result;

      [SupplyParameterFromQuery]
      public int? OrderId { get; set; }

      protected override void OnParametersSet() => _result = LoadOrder(OrderId);
  }
  ```
* **ResultValidator: prefer a full-page post over `Enhance`.** With enhanced form handling (`<EditForm Enhance>` or `data-enhance`), Blazor patches the current page with the response. When a field that had an error becomes valid, its old `ValidationMessage` can stay on the page, even though the server's response no longer contains it. This is Blazor behavior and happens with `DataAnnotationsValidator` too, not only with `ResultValidator`. Leave `Enhance` off the `EditForm` so each post loads the full response and the messages always match it.

### Components built for static SSR
* **LinkPager** (`.Pager`): the same look as `Pager`, but every control is a link with the page in the query string (`?page=3`), so paging is a normal GET that enhanced navigation handles. Read the page with `[SupplyParameterFromQuery]`; use `HrefBuilder` for route-based URLs such as `/books/page/3`. See the [Pager README](src/D20Tek.BlazorComponents.Pager/README.md#using-with-static-ssr).
* **OffsetLinkPager&lt;T&gt;** (`.Vertically`): the static SSR sibling of `OffsetPager<T>`. It binds to the same `PageOf<T>` and renders a `LinkPager`, so there is no `OnPageQuery`; read the page and page size from the query string and build the `PagedRequest`. See the [Vertically README](src/D20Tek.BlazorComponents.Vertically/README.md#offsetlinkpagert).
* **StaticDialog and DialogTrigger** (`.Modal`): a native `<dialog>` with the `ModalDialog` styles. `DialogTrigger` opens it with an invoker command, so no script is needed. Set `FormName` to wrap the body in an enhanced POST form with an antiforgery token, and `OnSubmit` runs on the server when it posts. `OpenOnRender` reopens it after a failed post.
  ```razor
  <DialogTrigger DialogId="rename-dialog" class="btn btn-primary">Rename</DialogTrigger>

  <StaticDialog Id="rename-dialog" Title="Rename project" FormName="rename-project" OnSubmit="HandleRename"
                ShowCancelButton="true" SubmitButtonText="Save" OpenOnRender="@(_error is not null)">
      <input name="Rename.Name" value="@Rename!.Name" class="form-control" />
  </StaticDialog>
  ```
  Without `FormName` it is an informational dialog; add `LightDismiss="true"` to close it on a backdrop click, and `FooterContent` for footer links.
* **SwitchInput** (`.ToggleSwitch`): a switch-styled native checkbox (`role="switch"`) that styles itself, so it doesn't need Bootstrap. It posts with a form or submits with a GET filter form. Browsers don't send unchecked checkboxes, so it also renders a hidden `false` value after the checkbox (`EmitHiddenFalse`, on by default); Blazor binds the first value, so a checked switch binds `true` and an unchecked one `false`.
  ```razor
  <form method="post" @formname="settings" data-enhance>
      <AntiforgeryToken />
      <SwitchInput Name="Settings.EmailUpdates" Checked="Settings!.EmailUpdates" Label="Email me updates" />
      <button type="submit">Save</button>
  </form>

  <form method="get" data-enhance>
      <SwitchInput Name="inStock" Checked="InStock" Label="In stock only" />
      <button type="submit">Apply</button>
  </form>
  ```
  Read the first with `[SupplyParameterFromForm(FormName = "settings")]` and the second with `[SupplyParameterFromQuery]`.
* **PopoverMenu** (`.Menus`): a menu of links built on the browser's Popover API, with the same items and styles as `FlyoutMenu`. It takes links, headers and separators only, because an action callback can't run in static SSR. See the [Menus README](src/D20Tek.BlazorComponents.Menus/README.md#popovermenu).
* **PopoverPanel** (`.Menus`): a Popover API disclosure for any content, such as site navigation and a search form collapsed behind a hamburger button on small screens. See the [Menus README](src/D20Tek.BlazorComponents.Menus/README.md#popoverpanel).

### Optional scripts
The Modal, Menus and Timer packages each ship a small optional script for static SSR apps. Every component works without them; they add fallbacks, keep open dialogs and popovers in step with enhanced navigation, and make timers tick. They are plain external files (no inline script), so they work with a strict Content Security Policy. Include the ones you need once, after `blazor.web.js`:
```html
<script src="_framework/blazor.web.js"></script>
<script src="_content/D20Tek.BlazorComponents.Modal/Modal.ssr.js"></script>
<script src="_content/D20Tek.BlazorComponents.Menus/Menu.ssr.js"></script>
<script src="_content/D20Tek.BlazorComponents.Timer/Timer.ssr.js"></script>
```
* `Modal.ssr.js` (StaticDialog): handles `DialogTrigger` and close buttons in browsers without invoker commands, and light dismiss in browsers without `<dialog closedby>`. It closes a dialog when a link inside it is clicked and after enhanced navigation, and reopens `OpenOnRender` dialogs as modals.
* `Menu.ssr.js` (PopoverMenu, PopoverPanel): closes a popover when a link or form inside it starts navigation and after enhanced navigation, and adds menu keyboard support (arrow keys, Home/End, type-ahead, and Tab to close). Without it, Tab moves through the menu links.
* `Timer.ssr.js` (Timer, SpanTimer, CountdownTimer): ticks the timers in the browser, using the same formats, ring and threshold colors as the components. At zero it shows the expiration message and dispatches a bubbling `d20tek:timer-expired` DOM event, the static stand-in for `TimerExpired`; listen for it from your own script with `document.addEventListener("d20tek:timer-expired", e => ...)`. A countdown counts from the remaining time the server computed, so a wrong clock on the visitor's machine doesn't skew it. Without the script, each timer shows the correct value for the moment the page was rendered.

### Browser support
The static SSR components use the native `<dialog>` element and the Popover API, which current versions of Chrome, Edge, Firefox and Safari support. Invoker commands (`commandfor`) and `<dialog closedby>` are newer; `Modal.ssr.js` covers browsers without them. Popovers are placed next to their trigger with CSS anchor positioning; where it isn't supported, they appear at a fixed position near the top right of the window.

## Feedback
If you use these libraries and have any feedback, bugs, or suggestions, please file them in the Issues section of this repository.

## License
This project is licensed under the [MIT License](LICENSE).
