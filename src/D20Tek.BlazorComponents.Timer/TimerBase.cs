using Sys = System.Threading;

namespace D20Tek.BlazorComponents;

public abstract class TimerBase : BaseComponent, IDisposable
{
    private const int _millisecondsPerSec = 1000;

    private Sys.Timer? _timer;

    [Parameter]
    public EventCallback TimerExpired { get; set; }

    [Parameter]
    public string ExpirationMessage { get; set; } = "Time's up!";

    public int TimeRemaining { get; protected set; } = 0;

    public bool IsDisposed { get; private set; }

    internal bool IsTicking => _timer is not null;

    public TimerBase() => Size = Size.Medium;

    // Without interactivity the server can't re-render, so static SSR renders data-* attributes instead and the
    // optional Timer.ssr.js ticks the timer in the browser.
    protected IReadOnlyDictionary<string, object> ElementAttributes =>
        IsInteractive ? RemainingAttributes : MergeScriptAttributes();

    protected virtual IReadOnlyDictionary<string, object> ScriptAttributes => new Dictionary<string, object>();

    protected override void OnInitialized()
    {
        base.OnInitialized();

        ResetTimer();
        InitializeTime();
        if (IsInteractive)
        {
            _timer = new Sys.Timer(OnTimerChanged, null, _millisecondsPerSec, _millisecondsPerSec);
        }
    }

    public void ResetTimer()
    {
        InitializeTime();
        _ = InvokeAsync(StateHasChanged);

        _timer?.Change(_millisecondsPerSec, _millisecondsPerSec);
    }

    protected virtual void InitializeTime() { }

    protected abstract int ProcessTimerChange();

    internal void OnTimerChanged(object? state)
    {
        if (IsDisposed) return;

        if (ProcessTimerChange() <= 0)
        {
            if (_timer is not null) _timer.Change(Timeout.Infinite, Timeout.Infinite);
            _ = TimerExpired.InvokeAsync();
        }

        _ = InvokeAsync(StateHasChanged);
    }

    private Dictionary<string, object> MergeScriptAttributes()
    {
        var attributes = new Dictionary<string, object>(RemainingAttributes);
        foreach (var (name, value) in ScriptAttributes)
        {
            attributes[name] = value;
        }

        return attributes;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!IsDisposed)
        {
            if (disposing)
            {
                _timer?.Dispose();
                _timer = null;
            }

            IsDisposed = true;
        }
    }

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
