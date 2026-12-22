namespace D20Tek.BlazorComponents.UnitTests.Pagination;

[TestClass]
public sealed class LinkPagerTests : BunitContext
{
    private IRenderedComponent<LinkPager> RenderPager(
        int currentPage, int totalItems = 100, Action<ComponentParameterCollectionBuilder<LinkPager>>? configure = null) =>
        Render<LinkPager>(parameters =>
        {
            parameters
                .Add(p => p.CurrentPage, currentPage)
                .Add(p => p.PageSize, 10)
                .Add(p => p.TotalItems, totalItems);
            configure?.Invoke(parameters);
        });

    [TestMethod]
    public void Render_MiddlePage_RendersControlsAsLinksWithoutClickHandlers()
    {
        // arrange - act
        var cut = RenderPager(5, configure: p => p.Add(x => x.ShowFirstLast, true));

        // assert
        Assert.IsEmpty(cut.FindAll("button"));
        Assert.DoesNotContain("blazor:", cut.Markup);
        foreach (var control in cut.FindAll(".pager__button"))
        {
            Assert.AreEqual("A", control.TagName);
            Assert.IsTrue(control.HasAttribute("href"));
        }
    }

    [TestMethod]
    public void Render_MiddlePage_LinksPreviousAndNextPages()
    {
        // arrange - act
        var cut = RenderPager(5);

        // assert
        Assert.AreEqual("http://localhost/?page=4", cut.Find(".pager__prev").GetAttribute("href"));
        Assert.AreEqual("http://localhost/?page=6", cut.Find(".pager__next").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_PageOneLink_OmitsPageParameter()
    {
        // arrange - act
        var cut = RenderPager(2, configure: p => p.Add(x => x.ShowFirstLast, true));

        // assert
        Assert.AreEqual("http://localhost/", cut.Find(".pager__first").GetAttribute("href"));
        Assert.AreEqual("http://localhost/", cut.Find(".pager__prev").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_WithExistingQuery_PreservesOtherParameters()
    {
        // arrange
        Services.GetRequiredService<NavigationManager>().NavigateTo("books?sort=title&page=3");

        // act
        var cut = RenderPager(3);

        // assert
        Assert.AreEqual("http://localhost/books?sort=title&page=4", cut.Find(".pager__next").GetAttribute("href"));
        Assert.AreEqual("http://localhost/books?sort=title&page=2", cut.Find(".pager__prev").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_FirstPage_RendersPreviousAndFirstAsDisabledLinks()
    {
        // arrange - act
        var cut = RenderPager(1, configure: p => p.Add(x => x.ShowFirstLast, true));

        // assert
        foreach (var selector in new[] { ".pager__first", ".pager__prev" })
        {
            var control = cut.Find(selector);
            Assert.AreEqual("A", control.TagName);
            Assert.IsFalse(control.HasAttribute("href"));
            Assert.AreEqual("true", control.GetAttribute("aria-disabled"));
            Assert.AreEqual("link", control.GetAttribute("role"));
        }
    }

    [TestMethod]
    public void Render_LastPage_RendersNextAndLastAsDisabledLinks()
    {
        // arrange - act
        var cut = RenderPager(10, configure: p => p.Add(x => x.ShowFirstLast, true));

        // assert
        Assert.AreEqual("true", cut.Find(".pager__next").GetAttribute("aria-disabled"));
        Assert.AreEqual("true", cut.Find(".pager__last").GetAttribute("aria-disabled"));
        Assert.IsFalse(cut.Find(".pager__next").HasAttribute("href"));
    }

    [TestMethod]
    public void Render_FirstAndLast_LinkToBoundaryPages()
    {
        // arrange - act
        var cut = RenderPager(5, configure: p => p.Add(x => x.ShowFirstLast, true));

        // assert
        Assert.AreEqual("http://localhost/", cut.Find(".pager__first").GetAttribute("href"));
        Assert.AreEqual("http://localhost/?page=10", cut.Find(".pager__last").GetAttribute("href"));
        Assert.AreEqual("First", cut.Find(".pager__first").GetAttribute("aria-label"));
    }

    [TestMethod]
    public void Render_PageNumbers_MarksCurrentPageAndLinksOthers()
    {
        // arrange - act
        var cut = RenderPager(5);

        // assert
        var current = cut.Find(".pager__page--active");
        Assert.AreEqual("5", current.TextContent.Trim());
        Assert.AreEqual("page", current.GetAttribute("aria-current"));
        var other = cut.Find(".pager__page[aria-label='Page 4']");
        Assert.AreEqual("http://localhost/?page=4", other.GetAttribute("href"));
        Assert.IsFalse(other.HasAttribute("aria-current"));
    }

    [TestMethod]
    public void Render_ManyPages_RendersEllipses()
    {
        // arrange - act
        var cut = RenderPager(10, totalItems: 200);

        // assert
        Assert.HasCount(2, cut.FindAll(".pager__ellipsis"));
    }

    [TestMethod]
    public void Render_OutOfRangeCurrentPage_ClampsLinkTargets()
    {
        // arrange - act
        var cut = RenderPager(99);

        // assert
        Assert.AreEqual("http://localhost/?page=10", cut.Find(".pager__prev").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_CustomParameterNames_UsesThemInLinks()
    {
        // arrange
        Services.GetRequiredService<NavigationManager>().NavigateTo("?p=5&size=10");

        // act
        var cut = RenderPager(5, configure: p => p
            .Add(x => x.PageParameterName, "p")
            .Add(x => x.PageSizeParameterName, "size")
            .Add(x => x.ShowPageSizeSelector, true));

        // assert
        Assert.AreEqual("http://localhost/?p=6&size=10", cut.Find(".pager__next").GetAttribute("href"));
        Assert.AreEqual("http://localhost/?size=20",
            cut.Find(".pager__page-size-option:not(.pager__page-size-option--active)").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_WithHrefBuilder_UsesBuilderForPageAndPageSizeLinks()
    {
        // arrange - act
        var cut = RenderPager(5, configure: p => p
            .Add(x => x.HrefBuilder, (page, size) => $"/books/page/{page}?size={size}")
            .Add(x => x.ShowPageSizeSelector, true)
            .Add(x => x.PageSizeOptions, [10, 25]));

        // assert
        Assert.AreEqual("/books/page/6?size=10", cut.Find(".pager__next").GetAttribute("href"));
        Assert.AreEqual("/books/page/1?size=25",
            cut.Find(".pager__page-size-option:not(.pager__page-size-option--active)").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_PageSizeSelector_RendersLinksThatResetToFirstPage()
    {
        // arrange
        Services.GetRequiredService<NavigationManager>().NavigateTo("?page=5&sort=title");

        // act
        var cut = RenderPager(5, configure: p => p
            .Add(x => x.ShowPageSizeSelector, true)
            .Add(x => x.PageSizeOptions, [10, 20]));

        // assert
        Assert.IsEmpty(cut.FindAll("select"));
        Assert.AreEqual("Rows:", cut.Find(".pager__page-size-label").TextContent);
        var options = cut.FindAll(".pager__page-size-option");
        Assert.HasCount(2, options);
        Assert.AreEqual("http://localhost/?sort=title&pageSize=20", options[1].GetAttribute("href"));
    }

    [TestMethod]
    public void Render_PageSizeSelector_MarksActivePageSize()
    {
        // arrange - act
        var cut = RenderPager(1, configure: p => p
            .Add(x => x.ShowPageSizeSelector, true)
            .Add(x => x.PageSizeOptions, [10, 20]));

        // assert
        var active = cut.Find(".pager__page-size-option--active");
        Assert.AreEqual("10", active.TextContent);
        Assert.AreEqual("true", active.GetAttribute("aria-current"));
        Assert.IsFalse(cut.FindAll(".pager__page-size-option")[1].HasAttribute("aria-current"));
    }

    [TestMethod]
    public void CurrentPage_BelowMinimum_ThrowsArgumentOutOfRange()
    {
        // arrange - act
        [ExcludeFromCodeCoverage]
        void Act() => RenderPager(0);

        // assert
        var ex = Assert.ThrowsExactly<InvalidOperationException>(Act);
        Assert.IsInstanceOfType<ArgumentOutOfRangeException>(ex.InnerException);
    }
}
