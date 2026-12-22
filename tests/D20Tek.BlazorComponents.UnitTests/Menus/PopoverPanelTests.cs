namespace D20Tek.BlazorComponents.UnitTests.Menus;

[TestClass]
public sealed class PopoverPanelTests : BunitContext
{
    private IRenderedComponent<PopoverPanel> RenderPanel(
        Action<ComponentParameterCollectionBuilder<PopoverPanel>>? configure = null) =>
        Render<PopoverPanel>(parameters =>
        {
            parameters.AddChildContent("<nav><a href=\"books\">Books</a></nav>");
            configure?.Invoke(parameters);
        });

    [TestMethod]
    public void Render_WithId_RendersWiredTriggerAndPanel()
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.Id, "site-menu"));

        // assert
        var expectedHtml = @"
<div class=""d20tek-popover-panel"">
    <button type=""button"" class=""d20tek-popover-panel__trigger d20tek-popover-panel__trigger--default"" popovertarget=""site-menu""
            aria-controls=""site-menu"" aria-label=""Menu"" style=""anchor-name: --site-menu;"">
        <span class=""d20tek-popover-panel__icon-open"" aria-hidden=""true"">
            <svg width=""24"" height=""24"" viewBox=""0 0 24 24"" focusable=""false"">
                <path d=""M3 6h18M3 12h18M3 18h18"" stroke=""currentColor"" stroke-width=""2"" stroke-linecap=""round"" />
            </svg>
        </span>
        <span class=""d20tek-popover-panel__icon-close"" aria-hidden=""true"">
            <svg width=""24"" height=""24"" viewBox=""0 0 24 24"" focusable=""false"">
                <path d=""M6 6l12 12M18 6L6 18"" stroke=""currentColor"" stroke-width=""2"" stroke-linecap=""round"" />
            </svg>
        </span>
    </button>
    <div id=""site-menu"" popover=""auto""
         class=""d20tek-popover-panel__panel d20tek-popover-panel__panel--bottom-end""
         style=""position-anchor: --site-menu;"">
        <nav><a href=""books"">Books</a></nav>
    </div>
</div>";

        cut.MarkupMatches(expectedHtml);
        Assert.DoesNotContain("blazor:", cut.Markup);
        Assert.DoesNotContain("role=", cut.Markup);
    }

    [TestMethod]
    public void Render_WithoutId_GeneratesUniqueIds()
    {
        // arrange - act
        var first = RenderPanel();
        var second = RenderPanel();

        // assert
        var firstId = first.Find("[popover]").GetAttribute("id")!;
        var secondId = second.Find("[popover]").GetAttribute("id")!;
        Assert.StartsWith("d20tek-popover-panel-", firstId);
        Assert.AreNotEqual(firstId, secondId);
        Assert.AreEqual(firstId, first.Find("button").GetAttribute("popovertarget"));
        Assert.AreEqual($"anchor-name: --{firstId};", first.Find("button").GetAttribute("style"));
    }

    [TestMethod]
    public void Render_IdWithInvalidIdentCharacters_SanitizesAnchorName()
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.Id, "menu.main 1"));

        // assert
        Assert.AreEqual("menu.main 1", cut.Find("[popover]").GetAttribute("id"));
        Assert.AreEqual("anchor-name: --menu-main-1;", cut.Find("button").GetAttribute("style"));
        Assert.AreEqual("position-anchor: --menu-main-1;", cut.Find("[popover]").GetAttribute("style"));
    }

    [TestMethod]
    [DataRow("site-header")]
    [DataRow("--site-header")]
    [DataRow(" --site-header ")]
    public void Render_WithAnchorName_AnchorsPanelToAppElement(string anchorName)
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.AnchorName, anchorName));

        // assert
        Assert.IsFalse(cut.Find("button").HasAttribute("style"));
        Assert.AreEqual("position-anchor: --site-header;", cut.Find("[popover]").GetAttribute("style"));
    }

    [TestMethod]
    [DataRow(MenuPlacement.BottomStart, "bottom-start")]
    [DataRow(MenuPlacement.BottomEnd, "bottom-end")]
    [DataRow(MenuPlacement.TopStart, "top-start")]
    [DataRow(MenuPlacement.TopEnd, "top-end")]
    [DataRow(MenuPlacement.LeftStart, "left-start")]
    [DataRow(MenuPlacement.LeftEnd, "left-end")]
    [DataRow(MenuPlacement.RightStart, "right-start")]
    [DataRow(MenuPlacement.RightEnd, "right-end")]
    public void Render_WithPlacement_AddsPlacementClass(MenuPlacement placement, string expected)
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.Placement, placement));

        // assert
        Assert.AreEqual(
            $"d20tek-popover-panel__panel d20tek-popover-panel__panel--{expected}",
            cut.Find("[popover]").GetAttribute("class"));
    }

    [TestMethod]
    public void Render_FullWidth_ReplacesPlacementClass()
    {
        // arrange - act
        var cut = RenderPanel(p => p
            .Add(x => x.FullWidth, true)
            .Add(x => x.Placement, MenuPlacement.TopStart));

        // assert
        Assert.AreEqual(
            "d20tek-popover-panel__panel d20tek-popover-panel__panel--full-width",
            cut.Find("[popover]").GetAttribute("class"));
    }

    [TestMethod]
    public void Render_WithCustomIcons_ReplacesBuiltInIcons()
    {
        // arrange - act
        var cut = RenderPanel(p => p
            .Add(x => x.OpenIcon, "<span class=\"oi oi-menu\"></span>")
            .Add(x => x.CloseIcon, "<span class=\"oi oi-x\"></span>"));

        // assert
        Assert.IsEmpty(cut.FindAll("svg"));
        Assert.IsNotNull(cut.Find(".d20tek-popover-panel__icon-open .oi-menu"));
        Assert.IsNotNull(cut.Find(".d20tek-popover-panel__icon-close .oi-x"));
    }

    [TestMethod]
    public void Render_ShowCloseIconFalse_OmitsCloseIcon()
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.ShowCloseIcon, false));

        // assert
        Assert.IsNotNull(cut.Find(".d20tek-popover-panel__icon-open"));
        Assert.IsEmpty(cut.FindAll(".d20tek-popover-panel__icon-close"));
    }

    [TestMethod]
    public void Render_WithTrigger_ReplacesIcons()
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.Trigger, "Browse"));

        // assert
        var button = cut.Find("button");
        Assert.AreEqual("Browse", button.TextContent.Trim());
        Assert.IsEmpty(button.QuerySelectorAll("span"));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow(" ")]
    public void Render_WithoutTriggerAriaLabel_OmitsAriaLabel(string? label)
    {
        // arrange - act
        var cut = RenderPanel(p => p
            .Add(x => x.Trigger, "Browse")
            .Add(x => x.TriggerAriaLabel, label));

        // assert
        Assert.IsFalse(cut.Find("button").HasAttribute("aria-label"));
    }

    [TestMethod]
    public void Render_WithCssClassesAndAttributes_AppliesToElements()
    {
        // arrange - act
        var cut = RenderPanel(p => p
            .Add(x => x.TriggerCssClass, "btn btn-light")
            .Add(x => x.PanelCssClass, "site-menu-panel")
            .Add(x => x.TriggerAriaLabel, "Site menu")
            .AddUnmatched("class", "site-menu")
            .AddUnmatched("style", "margin: 1px")
            .AddUnmatched("data-test", "panel"));

        // assert
        var wrapper = cut.Find("div.d20tek-popover-panel");
        Assert.AreEqual("d20tek-popover-panel site-menu", wrapper.GetAttribute("class"));
        Assert.AreEqual("margin: 1px;", wrapper.GetAttribute("style"));
        Assert.AreEqual("panel", wrapper.GetAttribute("data-test"));
        Assert.AreEqual("d20tek-popover-panel__trigger btn btn-light", cut.Find("button").GetAttribute("class"));
        Assert.AreEqual("Site menu", cut.Find("button").GetAttribute("aria-label"));
        Assert.EndsWith(" site-menu-panel", cut.Find("[popover]").GetAttribute("class")!);
    }

    [TestMethod]
    public void Render_IsVisibleFalse_RendersNothing()
    {
        // arrange - act
        var cut = RenderPanel(p => p.Add(x => x.IsVisible, false));

        // assert
        cut.MarkupMatches(string.Empty);
    }
}
