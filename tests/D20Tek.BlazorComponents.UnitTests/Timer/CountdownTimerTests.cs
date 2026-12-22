namespace D20Tek.BlazorComponents.UnitTests.Timer;

[TestClass]

public class CountdownTimerTests
{
    [TestMethod]
    public void DefaultRender()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();

        // act
        var comp = ctx.Render<CountdownTimer>();

        // assert
        var expectedHtml = @$"
<div role=""timer"" class=""base-timer"">
  <span class=""base-timer__display"">23:59:59</span>
</div>
";

        comp.MarkupMatches(expectedHtml);
    }

    [TestMethod]
    public void Render_WithCountdownTarget()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();
        var time = DateTimeOffset.Now.AddHours(1);

        // act
        var comp = ctx.Render<CountdownTimer>(parameters =>
            parameters.Add(p => p.CountdownTarget, time)
                      .Add(p => p.ExpirationMessage, "Test Expired"));

        // assert
        var expectedHtml = @$"
<div role=""timer"" class=""base-timer"">
  <span class=""base-timer__display"">0:59:59</span>
</div>
";

        comp.MarkupMatches(expectedHtml);
        Assert.AreEqual(time, comp.Instance.CountdownTarget);
        Assert.AreEqual("Test Expired", comp.Instance.ExpirationMessage);
    }

    [TestMethod]
    public void Render_WithLabelText()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();
        var time = DateTimeOffset.Now.AddHours(1);

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters.Add(p => p.LabelText, "My timer:"));

        // assert
        var expectedHtml = @$"
<div role=""timer"" class=""base-timer"">
  <label class=""base-timer-label"">My timer:&nbsp;</label>
  <span class=""base-timer__display"">23:59:59</span>
</div>
";

        comp.MarkupMatches(expectedHtml);
    }

    [TestMethod]
    public void Render_WithSizeSmall()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();
        var time = DateTimeOffset.Now.AddHours(1);

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters.Add(p => p.Size, Size.Small));

        // assert
        var expectedHtml = @$"
<div role=""timer"" class=""base-timer base-timer-sm"">
  <span class=""base-timer__display"">23:59:59</span>
</div>
";

        comp.MarkupMatches(expectedHtml);
    }

    [TestMethod]
    public void Render_WithSizeMedium()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();
        var time = DateTimeOffset.Now.AddHours(1);

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters.Add(p => p.Size, Size.Medium));

        // assert
        var expectedHtml = @$"
<div role=""timer"" class=""base-timer base-timer-md"">
  <span class=""base-timer__display"">23:59:59</span>
</div>
";

        comp.MarkupMatches(expectedHtml);
    }

    [TestMethod]
    public void Render_WithSizeLarge()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();
        var time = DateTimeOffset.Now.AddHours(1);

        // act
        var comp = ctx.Render<CountdownTimer>(parameters => parameters.Add(p => p.Size, Size.Large));

        // assert
        var expectedHtml = @$"
<div role=""timer"" class=""base-timer base-timer-lg"">
  <span class=""base-timer__display"">23:59:59</span>
</div>
";

        comp.MarkupMatches(expectedHtml);
    }

    [TestMethod]
    public void OnTimerChanged()
    {
        // arrange
        var ctx = new BunitContext().UseInteractiveRenderer();
        var comp = ctx.Render<CountdownTimer>(parameters =>
            parameters.Add(p => p.CountdownTarget, DateTimeOffset.Now.AddSeconds(10)));

        // act
        comp.Instance.OnTimerChanged(true);

        // assert
        Assert.AreEqual("0:00:09", comp.Instance.TimerDisplay);
    }
}
