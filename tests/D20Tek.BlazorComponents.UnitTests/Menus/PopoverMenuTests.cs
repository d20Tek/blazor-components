namespace D20Tek.BlazorComponents.UnitTests.Menus;

[TestClass]
public sealed class PopoverMenuTests : BunitContext
{
    private static readonly IReadOnlyList<IMenuEntry> _items =
    [
        new MenuHeaderItem { Label = "Book" },
        new MenuLinkItem { Label = "Edit", Href = "books/3/edit" },
        new MenuSeparatorItem(),
        new MenuActionItem { Label = "Delete" },
    ];

    private IRenderedComponent<PopoverMenu> RenderMenu(
        Action<ComponentParameterCollectionBuilder<PopoverMenu>>? configure = null) =>
        Render<PopoverMenu>(parameters =>
        {
            parameters.Add(x => x.Items, _items);
            configure?.Invoke(parameters);
        });

    [TestMethod]
    public void Render_WithId_RendersWiredTriggerAndMenu()
    {
        // arrange
        this.UseStaticRenderer();

        // act
        var cut = RenderMenu(p => p.Add(x => x.Id, "row-menu"));

        // assert
        var expectedHtml = @"
<div class=""d20tek-flyout-menu d20tek-popover-menu d20tek-flyout-menu--md"">
    <div class=""d20tek-flyout-menu__trigger"">
        <button type=""button"" class=""d20tek-popover-menu__trigger d20tek-popover-menu__trigger--default"" popovertarget=""row-menu""
                aria-controls=""row-menu"" aria-haspopup=""menu"" aria-label=""More actions""
                style=""anchor-name: --row-menu;"">
            <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" width=""20"" height=""20"" aria-hidden=""true"" focusable=""false"">
                <circle cx=""12"" cy=""5"" r=""1.6"" fill=""currentColor"" />
                <circle cx=""12"" cy=""12"" r=""1.6"" fill=""currentColor"" />
                <circle cx=""12"" cy=""19"" r=""1.6"" fill=""currentColor"" />
            </svg>
        </button>
    </div>
    <div id=""row-menu"" popover=""auto"" role=""menu"" aria-label=""More actions""
         class=""d20tek-flyout-menu__popup d20tek-popover-menu__popup d20tek-popover-menu__popup--bottom-end d20tek-flyout-menu--md d20tek-flyout-menu__popup--animate""
         style=""position-anchor: --row-menu;"">
        <div role=""group"" class=""d20tek-flyout-menu__header"" aria-label=""Book"">Book</div>
        <a role=""menuitem"" class=""d20tek-flyout-menu__item"" href=""books/3/edit"">
            <span class=""d20tek-flyout-menu__item-label"">Edit</span>
        </a>
        <div role=""separator"" class=""d20tek-flyout-menu__separator""></div>
    </div>
</div>";

        cut.MarkupMatches(expectedHtml);
        Assert.DoesNotContain("blazor:", cut.Markup);
        Assert.DoesNotContain("tabindex", cut.Markup);
        Assert.DoesNotContain("Delete", cut.Markup);
    }

    [TestMethod]
    public void Render_WithoutId_GeneratesUniqueIds()
    {
        // arrange - act
        var first = RenderMenu();
        var second = RenderMenu();

        // assert
        var firstId = first.Find("[popover]").GetAttribute("id")!;
        var secondId = second.Find("[popover]").GetAttribute("id")!;
        Assert.StartsWith("d20tek-popover-menu-", firstId);
        Assert.AreNotEqual(firstId, secondId);
        Assert.AreEqual(firstId, first.Find("button").GetAttribute("popovertarget"));
        Assert.AreEqual(firstId, first.Find("button").GetAttribute("aria-controls"));
        Assert.AreEqual($"anchor-name: --{firstId};", first.Find("button").GetAttribute("style"));
    }

    [TestMethod]
    public void Render_IdWithInvalidIdentCharacters_SanitizesAnchorName()
    {
        // arrange - act
        var cut = RenderMenu(p => p.Add(x => x.Id, "row.menu 3"));

        // assert
        Assert.AreEqual("row.menu 3", cut.Find("[popover]").GetAttribute("id"));
        Assert.AreEqual("anchor-name: --row-menu-3;", cut.Find("button").GetAttribute("style"));
        Assert.AreEqual("position-anchor: --row-menu-3;", cut.Find("[popover]").GetAttribute("style"));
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
        var cut = RenderMenu(p => p.Add(x => x.Placement, placement));

        // assert
        var classes = cut.Find("[popover]").ClassList;
        Assert.IsTrue(classes.Contains($"d20tek-popover-menu__popup--{expected}"));
        Assert.HasCount(1, classes.Where(c => c.StartsWith("d20tek-popover-menu__popup--")));
    }

    [TestMethod]
    public void Render_PopupOptions_AppliesClassesAndOffset()
    {
        // arrange - act
        var cut = RenderMenu(p => p
            .Add(x => x.FlipEnabled, false)
            .Add(x => x.Animate, false)
            .Add(x => x.Size, Size.None)
            .Add(x => x.Offset, 10)
            .Add(x => x.MenuCssClass, "row-actions"));

        // assert
        var popup = cut.Find("[popover]");
        Assert.IsTrue(popup.ClassList.Contains("d20tek-popover-menu__popup--no-flip"));
        Assert.IsFalse(popup.ClassList.Contains("d20tek-flyout-menu__popup--animate"));
        Assert.IsFalse(popup.ClassList.Any(c => c.StartsWith("d20tek-flyout-menu--")));
        Assert.IsTrue(popup.ClassList.Contains("row-actions"));
        Assert.EndsWith("--d20tek-menu-offset: 10px;", popup.GetAttribute("style")!);
        Assert.AreEqual("d20tek-flyout-menu d20tek-popover-menu", cut.Find("div").GetAttribute("class"));
    }

    [TestMethod]
    public void Render_WithTriggerIcon_RendersIconElement()
    {
        // arrange - act
        var cut = RenderMenu(p => p.Add(x => x.TriggerIcon, "bi bi-three-dots"));

        // assert
        cut.Find("button").MarkupMatches(
            @"<button diff:ignoreAttributes><i class=""bi bi-three-dots"" aria-hidden=""true""></i></button>");
    }

    [TestMethod]
    public void Render_WithTrigger_ReplacesIcon()
    {
        // arrange - act
        var cut = RenderMenu(p => p
            .Add(x => x.Trigger, "<span>Account</span>")
            .Add(x => x.TriggerIcon, "bi bi-three-dots"));

        // assert
        cut.Find("button").MarkupMatches(@"<button diff:ignoreAttributes><span>Account</span></button>");
    }

    [TestMethod]
    public void Render_WithTriggerOptions_AppliesToTrigger()
    {
        // arrange - act
        var cut = RenderMenu(p => p
            .Add(x => x.TriggerCssClass, "btn btn-light")
            .Add(x => x.TriggerAriaLabel, "Account menu")
            .Add(x => x.Disabled, true)
            .AddUnmatched("class", "account")
            .AddUnmatched("style", "margin: 1px")
            .AddUnmatched("data-test", "menu"));

        // assert
        var button = cut.Find("button");
        Assert.AreEqual("d20tek-popover-menu__trigger btn btn-light", button.GetAttribute("class"));
        Assert.AreEqual("Account menu", button.GetAttribute("aria-label"));
        Assert.AreEqual("Account menu", cut.Find("[popover]").GetAttribute("aria-label"));
        Assert.IsTrue(button.HasAttribute("disabled"));

        var root = cut.Find("div");
        Assert.AreEqual("d20tek-flyout-menu d20tek-popover-menu d20tek-flyout-menu--md account", root.GetAttribute("class"));
        Assert.AreEqual("margin: 1px;", root.GetAttribute("style"));
        Assert.AreEqual("menu", root.GetAttribute("data-test"));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow(" ")]
    public void Render_WithoutTriggerCssClass_UsesDefaultTriggerLook(string? triggerCssClass)
    {
        // arrange - act
        var cut = RenderMenu(p => p.Add(x => x.TriggerCssClass, triggerCssClass));

        // assert
        Assert.AreEqual(
            "d20tek-popover-menu__trigger d20tek-popover-menu__trigger--default",
            cut.Find("button").GetAttribute("class"));
    }

    [TestMethod]
    public void Render_LinkEntries_RenderDisabledAndExternalLinks()
    {
        // arrange
        IReadOnlyList<IMenuEntry> items =
        [
            new MenuLinkItem { Label = "Docs", Href = "https://example.com", Target = "_blank" },
            new MenuLinkItem { Label = "Archive", Href = "archive", IsDisabled = true, IsDestructive = true },
        ];

        // act
        var cut = Render<PopoverMenu>(p => p.Add(x => x.Items, items));

        // assert
        var links = cut.FindAll("a");
        Assert.AreEqual("_blank", links[0].GetAttribute("target"));
        Assert.AreEqual("noopener noreferrer", links[0].GetAttribute("rel"));
        Assert.IsFalse(links[1].HasAttribute("href"));
        Assert.AreEqual("true", links[1].GetAttribute("aria-disabled"));
        Assert.IsTrue(links[1].ClassList.Contains("d20tek-flyout-menu__item--destructive"));
        Assert.DoesNotContain("tabindex", cut.Markup);
    }

    [TestMethod]
    public void Render_WithChildComponents_RendersLinksAndSkipsActions()
    {
        // arrange
        this.UseStaticRenderer();

        // act
        var cut = Render<PopoverMenu>(p => p.AddChildContent(child =>
        {
            child.OpenComponent<MenuHeader>(0);
            child.AddAttribute(1, nameof(MenuHeader.Label), "Account");
            child.CloseComponent();
            child.OpenComponent<MenuLink>(2);
            child.AddAttribute(3, nameof(MenuLink.Label), "Profile");
            child.AddAttribute(4, nameof(MenuLink.Href), "profile");
            child.CloseComponent();
            child.OpenComponent<MenuSeparator>(5);
            child.CloseComponent();
            child.OpenComponent<MenuItem>(6);
            child.AddAttribute(7, nameof(MenuItem.Label), "Sign out");
            child.CloseComponent();
        }));

        // assert
        cut.Find("[popover]").MarkupMatches(@"
<div diff:ignoreAttributes>
    <div role=""group"" class=""d20tek-flyout-menu__header"" aria-label=""Account"">Account</div>
    <a role=""menuitem"" class=""d20tek-flyout-menu__item"" href=""profile"">
        <span class=""d20tek-flyout-menu__item-label"">Profile</span>
    </a>
    <div role=""separator"" class=""d20tek-flyout-menu__separator""></div>
</div>");
        Assert.DoesNotContain("blazor:", cut.Markup);
    }

    [TestMethod]
    public void Render_UnknownEntry_RendersNothingForIt()
    {
        // arrange
        IReadOnlyList<IMenuEntry> items = [new Fakes.FakeMenuEntry()];

        // act
        var cut = Render<PopoverMenu>(p => p.Add(x => x.Items, items));

        // assert
        Assert.IsEmpty(cut.Find("[popover]").Children);
    }

    [TestMethod]
    public void Render_WithoutItems_RendersEmptyMenu()
    {
        // arrange - act
        var cut = Render<PopoverMenu>();

        // assert
        Assert.IsEmpty(cut.Find("[popover]").Children);
    }

    [TestMethod]
    public void Render_IsVisibleFalse_RendersNothing()
    {
        // arrange - act
        var cut = RenderMenu(p => p.Add(x => x.IsVisible, false));

        // assert
        cut.MarkupMatches(string.Empty);
    }
}
