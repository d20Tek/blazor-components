using Microsoft.AspNetCore.Components.Rendering;

namespace D20Tek.BlazorComponents.UnitTests.Timer;

[TestClass]
public sealed class TimerStaticRenderTests
{
    [TestMethod]
    public void Timer_WithStaticRenderer_RendersScriptAttributesAndDoesNotTick()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();

        // act
        var comp = ctx.Render<BlazorComponents.Timer>(parameters => parameters
            .Add(p => p.TimerDuration, 90)
            .Add(p => p.WarningThreshold, 20)
            .Add(p => p.AlertThreshold, 5)
            .Add(p => p.RemainingTimeColor, "blue")
            .Add(p => p.WarningTimeColor, "yellow")
            .Add(p => p.AlertTimeColor, "purple")
            .Add(p => p.ExpirationMessage, "Done"));

        // assert
        var root = comp.Find("[role=timer]");
        Assert.AreEqual("radial", root.GetAttribute("data-d20tek-timer"));
        Assert.AreEqual("90", root.GetAttribute("data-remaining"));
        Assert.AreEqual("90", root.GetAttribute("data-duration"));
        Assert.AreEqual("20", root.GetAttribute("data-warning"));
        Assert.AreEqual("5", root.GetAttribute("data-alert"));
        Assert.AreEqual("blue", root.GetAttribute("data-remaining-color"));
        Assert.AreEqual("yellow", root.GetAttribute("data-warning-color"));
        Assert.AreEqual("purple", root.GetAttribute("data-alert-color"));
        Assert.AreEqual("Done", root.GetAttribute("data-expiration-message"));
        Assert.AreEqual("1:30", comp.Find(".base-timer__label-inner").TextContent);
        Assert.IsFalse(comp.Instance.IsTicking);
    }

    [TestMethod]
    public void Timer_WithInteractiveRenderer_OmitsScriptAttributesAndTicks()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();

        // act
        var comp = ctx.Render<BlazorComponents.Timer>();

        // assert
        Assert.DoesNotContain("data-", comp.Markup);
        Assert.IsTrue(comp.Instance.IsTicking);
        comp.Instance.Dispose();
    }

    [TestMethod]
    public void Timer_WithStaticRendererAndAttributes_MergesScriptAttributes()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();

        // act
        var comp = ctx.Render<BlazorComponents.Timer>(parameters => parameters
            .AddUnmatched("data-test", "timer")
            .AddUnmatched("class", "my-timer"));

        // assert
        var root = comp.Find("[role=timer]");
        Assert.AreEqual("timer", root.GetAttribute("data-test"));
        Assert.AreEqual("radial", root.GetAttribute("data-d20tek-timer"));
        Assert.IsTrue(root.ClassList.Contains("my-timer"));
    }

    [TestMethod]
    public void SpanTimer_WithStaticRenderer_RendersDurationFromSpan()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();

        // act
        var comp = ctx.Render<SpanTimer>(parameters => parameters
            .Add(p => p.TimerDurationSpan, new TimeSpan(1, 2, 3)));

        // assert
        var root = comp.Find("[role=timer]");
        Assert.AreEqual("radial", root.GetAttribute("data-d20tek-timer"));
        Assert.AreEqual("3723", root.GetAttribute("data-remaining"));
        Assert.AreEqual("3723", root.GetAttribute("data-duration"));
        Assert.AreEqual("1:02:03", comp.Find(".base-timer__label-inner").TextContent);
        Assert.IsFalse(comp.Instance.IsTicking);
    }

    [TestMethod]
    [ExcludeFromCodeCoverage]
    public void CountdownTimer_WithStaticRenderer_RendersRemainingTimeAndAttributes()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();
        var target = DateTimeOffset.Now.AddDays(2).AddHours(3);

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters
            .Add(p => p.CountdownTarget, target)
            .Add(p => p.LabelText, "Sale ends in:")
            .Add(p => p.ExpirationMessage, "Sale over"));

        // assert
        var root = comp.Find("[role=timer]");
        Assert.AreEqual("countdown", root.GetAttribute("data-d20tek-timer"));
        Assert.AreEqual("Sale over", root.GetAttribute("data-expiration-message"));
        var remaining = long.Parse(root.GetAttribute("data-remaining-ms")!);
        var expected = (long)TimeSpan.FromHours(51).TotalMilliseconds;
        Assert.IsTrue(remaining > expected - 5000 && remaining <= expected, remaining.ToString());
        Assert.AreEqual("2D 2:59:59", comp.Find(".base-timer__display").TextContent);
        Assert.AreEqual("Sale ends in: ", comp.Find("label").TextContent);
        Assert.IsFalse(comp.Instance.IsTicking);
    }

    [TestMethod]
    public void CountdownTimer_WithPastTarget_RendersExpirationMessageAndZero()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters
            .Add(p => p.CountdownTarget, DateTimeOffset.Now.AddMinutes(-5)));

        // assert
        Assert.AreEqual("0", comp.Find("[role=timer]").GetAttribute("data-remaining-ms"));
        Assert.AreEqual("Time's up!", comp.Find(".base-timer__display").TextContent);
    }

    [TestMethod]
    public void Timer_WithStaticRendererTickToZero_RaisesTimerExpiredWithoutServerTimer()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();
        var expired = false;
        var comp = ctx.Render<BlazorComponents.Timer>(parameters => parameters
            .Add(p => p.TimerDuration, 1)
            .Add(p => p.TimerExpired, () => expired = true));

        // act
        comp.Instance.OnTimerChanged(null);

        // assert
        Assert.AreEqual(0, comp.Instance.TimeRemaining);
        Assert.IsTrue(expired);
        Assert.IsFalse(comp.Instance.IsTicking);
    }

    [TestMethod]
    public void DerivedTimer_WithoutScriptAttributes_RendersOnlyItsOwnAttributes()
    {
        // arrange
        var ctx = new BunitContext().UseStaticRenderer();

        // act
        var comp = ctx.Render<ProbeTimer>(parameters => parameters.AddUnmatched("data-test", "probe"));

        // assert
        comp.MarkupMatches(@"<div data-test=""probe"" role=""timer""></div>");
    }

    [TestMethod]
    public void CountdownTimer_WithInteractiveRenderer_OmitsScriptAttributes()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters
            .Add(p => p.CountdownTarget, DateTimeOffset.Now.AddHours(1)));

        // assert
        Assert.DoesNotContain("data-", comp.Markup);
        Assert.AreEqual("0:59:59", comp.Find(".base-timer__display").TextContent);
        Assert.IsTrue(comp.Instance.IsTicking);
        comp.Instance.Dispose();
    }

    // A third-party TimerBase that adds no script attributes and keeps the default InitializeTime.
    private sealed class ProbeTimer : TimerBase
    {
        [ExcludeFromCodeCoverage]
        protected override int ProcessTimerChange() => 1;

        protected override string? CalculateCssClasses() => null;

        protected override string? CalculateCssStyles() => null;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "div");
            builder.AddMultipleAttributes(1, ElementAttributes);
            builder.AddAttribute(2, "role", "timer");
            builder.CloseElement();
        }
    }
}
