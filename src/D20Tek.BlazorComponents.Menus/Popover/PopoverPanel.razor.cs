namespace D20Tek.BlazorComponents;

public partial class PopoverPanel : BaseComponent
{
    private const string _anchorPrefix = "--";
    private static readonly Dictionary<MenuPlacement, string> _placementCss = new()
    {
        { MenuPlacement.BottomStart, $"{Constants.CssPopoverPanelPanel}--bottom-start" },
        { MenuPlacement.BottomEnd, $"{Constants.CssPopoverPanelPanel}--bottom-end" },
        { MenuPlacement.TopStart, $"{Constants.CssPopoverPanelPanel}--top-start" },
        { MenuPlacement.TopEnd, $"{Constants.CssPopoverPanelPanel}--top-end" },
        { MenuPlacement.LeftStart, $"{Constants.CssPopoverPanelPanel}--left-start" },
        { MenuPlacement.LeftEnd, $"{Constants.CssPopoverPanelPanel}--left-end" },
        { MenuPlacement.RightStart, $"{Constants.CssPopoverPanelPanel}--right-start" },
        { MenuPlacement.RightEnd, $"{Constants.CssPopoverPanelPanel}--right-end" },
    };

    private readonly string _generatedId = $"{Constants.CssPopoverPanel}-{Guid.NewGuid():N}";

    public PopoverPanel() => Size = Size.None;

    [Parameter]
    [EditorRequired]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment? Trigger { get; set; }

    [Parameter]
    public RenderFragment? OpenIcon { get; set; }

    [Parameter]
    public RenderFragment? CloseIcon { get; set; }

    [Parameter]
    public bool ShowCloseIcon { get; set; } = true;

    [Parameter]
    public string? TriggerAriaLabel { get; set; } = Constants.DefaultPopoverPanelAriaLabel;

    [Parameter]
    public string? Id { get; set; }

    [Parameter]
    public MenuPlacement Placement { get; set; } = MenuPlacement.BottomEnd;

    [Parameter]
    public string? AnchorName { get; set; }

    [Parameter]
    public bool FullWidth { get; set; }

    [Parameter]
    public string? PanelCssClass { get; set; }

    [Parameter]
    public string? TriggerCssClass { get; set; }

    private string PanelId => string.IsNullOrWhiteSpace(Id) ? _generatedId : Id;

    private string? TriggerLabel => string.IsNullOrWhiteSpace(TriggerAriaLabel) ? null : TriggerAriaLabel;

    private bool HasCustomAnchor => !string.IsNullOrWhiteSpace(AnchorName);

    // The trigger is the anchor unless the app names its own element (e.g. the site header).
    private string Anchor => HasCustomAnchor ? ToDashedIdent(AnchorName!) : ToDashedIdent(PanelId);

    private string? TriggerStyle => HasCustomAnchor ? null : $"anchor-name: {Anchor};";

    private string PanelStyle => $"position-anchor: {Anchor};";

    private bool HasTriggerCssClass => !string.IsNullOrWhiteSpace(TriggerCssClass);

    // The built-in trigger look applies only without app classes, so e.g. Bootstrap .btn classes aren't overridden.
    private string? TriggerClasses =>
        new CssBuilder(Constants.CssPopoverPanelTrigger)
            .AddClass($"{Constants.CssPopoverPanelTrigger}--default", !HasTriggerCssClass)
            .AddClass(TriggerCssClass!, HasTriggerCssClass)
            .Build();

    private string? PanelClasses =>
        new CssBuilder(Constants.CssPopoverPanelPanel)
            .AddClass(_placementCss[Placement], !FullWidth)
            .AddClass($"{Constants.CssPopoverPanelPanel}--full-width", FullWidth)
            .AddClass(PanelCssClass!, !string.IsNullOrWhiteSpace(PanelCssClass))
            .Build();

    protected override string? CalculateCssClasses() =>
        new CssBuilder(Constants.CssPopoverPanel)
            .AddClassFromAttributes(RemainingAttributes)
            .Build();

    protected override string? CalculateCssStyles() =>
        new StyleBuilder().AddStyleFromAttributes(RemainingAttributes).Build();

    // CSS anchor names are dashed idents: prefix "--" when missing and replace characters an ident can't hold.
    private static string ToDashedIdent(string name)
    {
        var trimmed = name.Trim();
        var body = trimmed.StartsWith(_anchorPrefix, StringComparison.Ordinal) ? trimmed[2..] : trimmed;
        var safe = string.Concat(body.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '-'));
        return _anchorPrefix + safe;
    }
}
