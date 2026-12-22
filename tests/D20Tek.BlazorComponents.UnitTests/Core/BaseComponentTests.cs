using Microsoft.AspNetCore.Components.Rendering;

namespace D20Tek.BlazorComponents.UnitTests.Core;

[TestClass]
public sealed class BaseComponentTests
{
    [TestMethod]
    public void IsInteractive_WithStaticRenderer_IsFalse()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();

        // act
        var comp = ctx.Render<RenderModeProbe>();

        // assert
        Assert.AreEqual("False", comp.Find("span").TextContent);
    }

    [TestMethod]
    public void IsInteractive_WithInteractiveRenderer_IsTrue()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();

        // act
        var comp = ctx.Render<RenderModeProbe>();

        // assert
        Assert.AreEqual("True", comp.Find("span").TextContent);
    }

    private sealed class RenderModeProbe : BaseComponent
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "span");
            builder.AddContent(1, IsInteractive.ToString());
            builder.CloseElement();
        }

        protected override string? CalculateCssClasses() => null;

        protected override string? CalculateCssStyles() => null;
    }
}
