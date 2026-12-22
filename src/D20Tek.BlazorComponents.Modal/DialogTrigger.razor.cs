namespace D20Tek.BlazorComponents;

public partial class DialogTrigger : ComponentBase
{
    [Parameter]
    [EditorRequired]
    public string DialogId { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> RemainingAttributes { get; set; } = [];
}
