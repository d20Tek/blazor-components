using System.Globalization;

namespace D20Tek.BlazorComponents;

public partial class CountdownTimer : TimerBase
{
    private const string _cssTimerMain = "base-timer";

    [Parameter]
    public DateTimeOffset CountdownTarget { get; set; } = DateTimeOffset.Now.AddDays(1);

    [Parameter]
    public string? LabelText { get; set; } = null;

    public string TimerDisplay { get; private set; } = "...";

    private bool HasLabelText => !string.IsNullOrWhiteSpace(LabelText);

    // Milliseconds left at render time. The script counts down from this rather than from CountdownTarget, so a
    // wrong client clock can't skew the countdown.
    private long _remainingMilliseconds;

    public CountdownTimer() => Size = Size.None;

    protected override IReadOnlyDictionary<string, object> ScriptAttributes => new Dictionary<string, object>
    {
        ["data-d20tek-timer"] = "countdown",
        ["data-remaining-ms"] = _remainingMilliseconds.ToString(CultureInfo.InvariantCulture),
        ["data-expiration-message"] = ExpirationMessage,
    };

    // Show the real remaining time on the first render instead of waiting for the first tick.
    protected override void InitializeTime()
    {
        var delta = CountdownTarget - DateTimeOffset.Now;
        _remainingMilliseconds = Math.Max(0, (long)delta.TotalMilliseconds);
        ProcessTimerDelta(delta);
    }

    protected override string? CalculateCssClasses() =>
        new CssBuilder(_cssTimerMain).AddClass(TimerSizeMetadata.GetSizeCss(Size))
                                     .AddClassFromAttributes(RemainingAttributes)
                                     .Build();

    protected override string? CalculateCssStyles() =>
        new StyleBuilder().AddStyleFromAttributes(RemainingAttributes)
                          .Build();

    protected override int ProcessTimerChange() => ProcessTimerDelta(CountdownTarget - DateTimeOffset.Now);

    private int ProcessTimerDelta(TimeSpan delta)
    {
        TimerDisplay = TimeDisplayFormatter.FormatTimeSpanRemaining(delta, ExpirationMessage);
        return (int)Math.Floor(delta.TotalSeconds);
    }
}
