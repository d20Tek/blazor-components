using D20Tek.Vertically.Queries.Pagination;

namespace D20Tek.BlazorComponents.UnitTests.Vertically;

[TestClass]
public sealed class OffsetLinkPagerTests : BunitContext
{
    private static PageOf<string> CreatePage(int pageNumber, int pageSize, long totalCount)
    {
        var request = new PagedRequest { PageNumber = pageNumber, PageSize = pageSize };
        var items = Enumerable.Range(1, pageSize).Select(i => $"item-{i}").ToList();
        return PageOf<string>.Create(items, request, totalCount);
    }

    [ExcludeFromCodeCoverage]
    private IRenderedComponent<OffsetLinkPager<string>> RenderPager(
        PageOf<string>? page, Action<ComponentParameterCollectionBuilder<OffsetLinkPager<string>>>? configure = null) =>
        Render<OffsetLinkPager<string>>(parameters =>
        {
            parameters.Add(p => p.Page, page);
            configure?.Invoke(parameters);
        });

    [TestMethod]
    public void Render_NullPage_RendersSinglePage()
    {
        // arrange - act
        var cut = RenderPager(null, p => p.Add(x => x.ShowDescription, true));

        // assert
        Assert.Contains("Page 1 of 1", cut.Markup);
    }

    [TestMethod]
    public void Render_PopulatedPage_DrivesLinkPagerFromMetadata()
    {
        // arrange - act
        this.UseStaticRenderer();
        var cut = RenderPager(CreatePage(2, 10, 60), p => p.Add(x => x.ShowDescription, true));

        // assert
        Assert.Contains("Page 2 of 6", cut.Markup);
        Assert.AreEqual("2", cut.Find(".pager__page--active").TextContent.Trim());
        Assert.AreEqual("http://localhost/", cut.Find(".pager__prev").GetAttribute("href"));
        Assert.AreEqual("http://localhost/?page=3", cut.Find(".pager__next").GetAttribute("href"));
        Assert.IsEmpty(cut.FindAll("button"));
        Assert.DoesNotContain("blazor:", cut.Markup);
    }

    [TestMethod]
    public void Render_TotalCountAboveIntMax_ClampsTotalItems()
    {
        // arrange - act
        var cut = RenderPager(CreatePage(1, 10, (long)int.MaxValue + 100), p => p
            .Add(x => x.ShowDescription, true)
            .Add(x => x.ShowFirstLast, true));

        // assert
        var lastPage = (int.MaxValue + 9L) / 10;
        Assert.Contains($"Page 1 of {lastPage}", cut.Markup);
        Assert.AreEqual($"http://localhost/?page={lastPage}", cut.Find(".pager__last").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_CustomParameterNames_UsesThemInLinks()
    {
        // arrange - act
        var cut = RenderPager(CreatePage(2, 10, 60), p => p
            .Add(x => x.PageParameterName, "p")
            .Add(x => x.PageSizeParameterName, "size")
            .Add(x => x.ShowPageSizeSelector, true)
            .Add(x => x.PageSizeOptions, [10, 20]));

        // assert
        Assert.AreEqual("http://localhost/?p=3", cut.Find(".pager__next").GetAttribute("href"));
        Assert.AreEqual("http://localhost/?size=20",
            cut.Find(".pager__page-size-option:not(.pager__page-size-option--active)").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_WithHrefBuilder_UsesBuilderForLinks()
    {
        // arrange - act
        var cut = RenderPager(CreatePage(2, 10, 60), p => p
            .Add(x => x.HrefBuilder, (page, size) => $"/books/page/{page}?size={size}"));

        // assert
        Assert.AreEqual("/books/page/3?size=10", cut.Find(".pager__next").GetAttribute("href"));
        Assert.AreEqual("/books/page/1?size=10", cut.Find(".pager__prev").GetAttribute("href"));
    }

    [TestMethod]
    public void Render_PassesThroughDisplayOptionsAndAttributes()
    {
        // arrange - act
        var cut = RenderPager(CreatePage(5, 10, 200), p => p
            .Add(x => x.ShowNumbers, false)
            .Add(x => x.ShowFirstLast, true)
            .Add(x => x.ShowPageSizeSelector, true)
            .Add(x => x.PageSizeOptions, [10, 25])
            .Add(x => x.DisableResponsive, true)
            .Add(x => x.Size, Size.Large)
            .AddUnmatched("PreviousLabel", "Back")
            .AddUnmatched("class", "my-pager"));

        // assert
        Assert.IsEmpty(cut.FindAll(".pager__page"));
        Assert.IsNotNull(cut.Find(".pager__first"));
        Assert.HasCount(2, cut.FindAll(".pager__page-size-option"));
        Assert.AreEqual("Back", cut.Find(".pager__prev").GetAttribute("aria-label"));
        Assert.Contains("my-pager", cut.Markup);
    }

    [TestMethod]
    public void Render_WindowCounts_PassThroughToPageWindow()
    {
        // arrange - act
        var cut = RenderPager(CreatePage(10, 10, 200), p => p
            .Add(x => x.BoundaryCount, 2)
            .Add(x => x.MiddleCount, 3));

        // assert
        var pages = cut.FindAll(".pager__page").Select(e => e.TextContent.Trim()).ToList();
        CollectionAssert.AreEqual(new[] { "1", "2", "9", "10", "11", "19", "20" }, pages);
    }

    [TestMethod]
    public void PageSize_NullPageWithOptions_UsesFirstOption()
    {
        // arrange - act
        var cut = RenderPager(null, p => p
            .Add(x => x.ShowPageSizeSelector, true)
            .Add(x => x.PageSizeOptions, [15, 30]));

        // assert
        Assert.AreEqual("15", cut.Find(".pager__page-size-option--active").TextContent);
    }

    [TestMethod]
    public void PageSize_NullPageWithEmptyOptions_UsesDefaultOfTen()
    {
        // arrange - act
        var cut = RenderPager(null, p => p
            .Add(x => x.ShowDescription, true)
            .Add(x => x.PageSizeOptions, []));

        // assert
        Assert.Contains("Page 1 of 1", cut.Markup);
        Assert.AreEqual(10, cut.FindComponent<LinkPager>().Instance.PageSize);
    }

    [TestMethod]
    public void Render_IsVisibleFalse_RendersNothing()
    {
        // arrange - act
        var cut = RenderPager(CreatePage(1, 10, 50), p => p.Add(x => x.IsVisible, false));

        // assert
        Assert.AreEqual(string.Empty, cut.Markup.Trim());
    }
}
