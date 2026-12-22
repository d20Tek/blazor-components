namespace D20Tek.BlazorComponents.UnitTests.Modal;

[TestClass]
public sealed class StaticDialogTests : BunitContext
{
    private IRenderedComponent<StaticDialog> RenderDialog(
        Action<ComponentParameterCollectionBuilder<StaticDialog>>? configure = null) =>
        Render<StaticDialog>(parameters =>
        {
            parameters.Add(p => p.Id, "help");
            configure?.Invoke(parameters);
        });

    [TestMethod]
    public void Render_Defaults_RendersDialogWithoutFormOrFooter()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.Title, "Help"));

        // assert
        var expectedHtml = @"
<dialog id=""help"" class=""modal-dialog modal-dialog-md modal-dialog--center static-dialog""
        aria-labelledby=""help-title"" closedby=""closerequest"">
    <header class=""modal-dialog__header"">
        <div class=""modal-dialog__header-content"">
            <h2 class=""modal-dialog__title"" id=""help-title"">Help</h2>
        </div>
        <button type=""button"" class=""modal-dialog__close-btn"" commandfor=""help"" command=""close""
                aria-label=""Close"">&times;</button>
    </header>
    <div class=""modal-dialog__body""></div>
</dialog>";

        cut.MarkupMatches(expectedHtml);
        Assert.DoesNotContain("blazor:", cut.Markup);
    }

    [TestMethod]
    public void Render_WithSummary_DescribesDialogBySummary()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.Summary, "How to use this page"));

        // assert
        Assert.AreEqual("help-summary", cut.Find("dialog").GetAttribute("aria-describedby"));
        var summary = cut.Find("p.modal-dialog__summary");
        Assert.AreEqual("help-summary", summary.GetAttribute("id"));
        Assert.AreEqual("How to use this page", summary.TextContent);
    }

    [TestMethod]
    public void Render_WithChildContent_RendersBody()
    {
        // arrange - act
        var cut = RenderDialog(p => p.AddChildContent("<p>Body text</p>"));

        // assert
        cut.Find(".modal-dialog__body").MarkupMatches(@"<div class=""modal-dialog__body""><p>Body text</p></div>");
    }

    [TestMethod]
    public void Render_WithoutCloseButton_OmitsCloseButton()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.ShowCloseButton, false));

        // assert
        Assert.IsEmpty(cut.FindAll(".modal-dialog__close-btn"));
    }

    [TestMethod]
    public void Render_LightDismiss_ClosedByAny()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.LightDismiss, true));

        // assert
        Assert.AreEqual("any", cut.Find("dialog").GetAttribute("closedby"));
    }

    [TestMethod]
    public void Render_OpenOnRender_RendersOpenAndMarker()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.OpenOnRender, true));

        // assert
        var dialog = cut.Find("dialog");
        Assert.IsTrue(dialog.HasAttribute("open"));
        Assert.IsTrue(dialog.HasAttribute("data-open-on-render"));
    }

    [TestMethod]
    public void Render_NotOpenOnRender_OmitsOpenAndMarker()
    {
        // arrange - act
        var cut = RenderDialog();

        // assert
        var dialog = cut.Find("dialog");
        Assert.IsFalse(dialog.HasAttribute("open"));
        Assert.IsFalse(dialog.HasAttribute("data-open-on-render"));
    }

    [TestMethod]
    public void Render_WithFooterContent_RendersFooterWithoutButtons()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.FooterContent, "<a href=\"help\">All help</a>"));

        // assert
        var footer = cut.Find("footer.modal-dialog__footer");
        Assert.AreEqual("help", footer.QuerySelector("a")!.GetAttribute("href"));
        Assert.IsEmpty(footer.QuerySelectorAll("button"));
    }

    [TestMethod]
    public void Render_WithCancelButton_RendersCloseCommandButton()
    {
        // arrange - act
        var cut = RenderDialog(p => p
            .Add(x => x.ShowCancelButton, true)
            .Add(x => x.CancelButtonText, "Dismiss"));

        // assert
        cut.Find("footer").MarkupMatches(@"
<footer class=""modal-dialog__footer"">
    <button type=""button"" class=""modal-dialog__btn modal-dialog__btn-cancel"" commandfor=""help""
            command=""close"">Dismiss</button>
</footer>");
    }

    [TestMethod]
    public void Render_SubmitButtonWithoutForm_IsNotRendered()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.ShowSubmitButton, true));

        // assert
        Assert.IsEmpty(cut.FindAll("form"));
        Assert.IsEmpty(cut.FindAll("footer"));
    }

    [TestMethod]
    public void Render_WithFormName_WrapsBodyAndFooterInPostForm()
    {
        // arrange - act
        var cut = RenderDialog(p => p
            .Add(x => x.FormName, "rename")
            .Add(x => x.ShowCancelButton, true)
            .Add(x => x.SubmitButtonText, "Save")
            .AddChildContent("<input name=\"Model.Name\" />"));

        // assert
        var form = cut.Find("dialog > form");
        Assert.AreEqual("post", form.GetAttribute("method"));
        Assert.IsTrue(form.HasAttribute("data-enhance"));
        Assert.AreEqual("static-dialog__form", form.GetAttribute("class"));
        Assert.IsNotNull(form.QuerySelector(".modal-dialog__body input[name='Model.Name']"));

        var buttons = form.QuerySelectorAll("footer button");
        Assert.HasCount(2, buttons);
        Assert.AreEqual("button", buttons[0].GetAttribute("type"));
        Assert.AreEqual("submit", buttons[1].GetAttribute("type"));
        Assert.AreEqual("Save", buttons[1].TextContent.Trim());
    }

    [TestMethod]
    public void Submit_WithOnSubmit_InvokesCallback()
    {
        // arrange
        var submitted = false;
        var cut = RenderDialog(p => p
            .Add(x => x.FormName, "rename")
            .Add(x => x.OnSubmit, () => submitted = true));

        // act
        cut.Find("form").Submit();

        // assert
        Assert.IsTrue(submitted);
    }

    [TestMethod]
    public void Render_WithFormNameWithoutSubmitButton_OmitsFooter()
    {
        // arrange - act
        var cut = RenderDialog(p => p
            .Add(x => x.FormName, "rename")
            .Add(x => x.ShowSubmitButton, false));

        // assert
        Assert.IsNotNull(cut.Find("form"));
        Assert.IsEmpty(cut.FindAll("footer"));
    }

    [TestMethod]
    public void Render_WithSizePositionAndAttributes_AppliesToDialog()
    {
        // arrange - act
        var cut = RenderDialog(p => p
            .Add(x => x.Size, Size.Large)
            .Add(x => x.Position, VerticalPosition.Top)
            .AddUnmatched("class", "extra")
            .AddUnmatched("style", "margin: 1px")
            .AddUnmatched("data-test", "dialog"));

        // assert
        var dialog = cut.Find("dialog");
        Assert.AreEqual("modal-dialog modal-dialog-lg modal-dialog--top static-dialog extra", dialog.GetAttribute("class"));
        Assert.AreEqual("margin: 1px;", dialog.GetAttribute("style"));
        Assert.AreEqual("dialog", dialog.GetAttribute("data-test"));
    }

    [TestMethod]
    public void Render_SizeNone_OmitsSizeClass()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.Size, Size.None));

        // assert
        Assert.AreEqual("modal-dialog modal-dialog--center static-dialog", cut.Find("dialog").GetAttribute("class"));
    }

    [TestMethod]
    public void Render_AttributesCannotOverrideWiring()
    {
        // arrange - act
        var cut = RenderDialog(p => p
            .AddUnmatched("aria-labelledby", "other-title")
            .AddUnmatched("closedby", "none"));

        // assert
        var dialog = cut.Find("dialog");
        Assert.AreEqual("help-title", dialog.GetAttribute("aria-labelledby"));
        Assert.AreEqual("closerequest", dialog.GetAttribute("closedby"));
    }

    [TestMethod]
    public void Render_IsVisibleFalse_RendersNothing()
    {
        // arrange - act
        var cut = RenderDialog(p => p.Add(x => x.IsVisible, false));

        // assert
        cut.MarkupMatches(string.Empty);
    }
}
