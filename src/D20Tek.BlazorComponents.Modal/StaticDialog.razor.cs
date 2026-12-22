namespace D20Tek.BlazorComponents;

public partial class StaticDialog : BaseComponent
{
    private const string _cssStaticDialog = "static-dialog";
    private const string _closedByAny = "any";
    private const string _closedByCloseRequest = "closerequest";

    public StaticDialog() => Size = Size.Medium;

    [Parameter]
    [EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public string Summary { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment? FooterContent { get; set; }

    [Parameter]
    public string? FormName { get; set; }

    [Parameter]
    public EventCallback OnSubmit { get; set; }

    [Parameter]
    public bool ShowCloseButton { get; set; } = true;

    [Parameter]
    public bool ShowCancelButton { get; set; }

    [Parameter]
    public bool ShowSubmitButton { get; set; } = true;

    [Parameter]
    public string SubmitButtonText { get; set; } = Constants.SubmitButtonTextDefault;

    [Parameter]
    public string CancelButtonText { get; set; } = Constants.CancelButtonTextDefault;

    [Parameter]
    public VerticalPosition Position { get; set; } = VerticalPosition.Center;

    [Parameter]
    public bool LightDismiss { get; set; }

    [Parameter]
    public bool OpenOnRender { get; set; }

    private string TitleId => $"{Id}-title";

    private bool HasSummary => !string.IsNullOrWhiteSpace(Summary);

    private string? SummaryId => HasSummary ? $"{Id}-summary" : null;

    private string ClosedBy => LightDismiss ? _closedByAny : _closedByCloseRequest;

    private bool HasForm => !string.IsNullOrWhiteSpace(FormName);

    private bool ShowFormSubmitButton => HasForm && ShowSubmitButton;

    private bool HasFooter => FooterContent is not null || ShowCancelButton || ShowFormSubmitButton;

    protected override string? CalculateCssClasses() =>
        new CssBuilder(Constants.CssModalDialog)
            .AddClass(ModalDialogSizeMetadata.GetSizeCss(Size), Size != Size.None)
            .AddClass(ModalDialogPositionMetadata.GetPositionCss(Position))
            .AddClass(_cssStaticDialog)
            .AddClassFromAttributes(RemainingAttributes)
            .Build();

    protected override string? CalculateCssStyles() =>
        new StyleBuilder().AddStyleFromAttributes(RemainingAttributes).Build();
}
