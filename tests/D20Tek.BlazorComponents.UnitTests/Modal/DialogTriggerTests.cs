namespace D20Tek.BlazorComponents.UnitTests.Modal;

[TestClass]
public sealed class DialogTriggerTests : BunitContext
{
    [TestMethod]
    public void Render_WithDialogId_RendersShowModalInvoker()
    {
        // arrange - act
        var cut = Render<DialogTrigger>(parameters => parameters
            .Add(p => p.DialogId, "help")
            .AddChildContent("Help"));

        // assert
        cut.MarkupMatches(@"
<button type=""button"" commandfor=""help"" command=""show-modal"" aria-haspopup=""dialog"">Help</button>");
        Assert.DoesNotContain("blazor:", cut.Markup);
    }

    [TestMethod]
    public void Render_WithAttributes_AppliesAttributes()
    {
        // arrange - act
        var cut = Render<DialogTrigger>(parameters => parameters
            .Add(p => p.DialogId, "help")
            .AddUnmatched("class", "btn btn-link")
            .AddUnmatched("aria-label", "Open help"));

        // assert
        var button = cut.Find("button");
        Assert.AreEqual("btn btn-link", button.GetAttribute("class"));
        Assert.AreEqual("Open help", button.GetAttribute("aria-label"));
    }

    [TestMethod]
    public void Render_AttributesCannotOverrideWiring()
    {
        // arrange - act
        var cut = Render<DialogTrigger>(parameters => parameters
            .Add(p => p.DialogId, "help")
            .AddUnmatched("type", "submit")
            .AddUnmatched("commandfor", "other")
            .AddUnmatched("command", "close"));

        // assert
        var button = cut.Find("button");
        Assert.AreEqual("button", button.GetAttribute("type"));
        Assert.AreEqual("help", button.GetAttribute("commandfor"));
        Assert.AreEqual("show-modal", button.GetAttribute("command"));
    }
}
