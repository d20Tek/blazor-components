namespace D20Tek.BlazorComponents;

public partial class PopoverMenu : BaseComponent
{
    private readonly string _generatedId = $"{Constants.CssPopoverMenu}-{Guid.NewGuid():N}";

    public PopoverMenu() => Size = Size.Medium;

    [Parameter]
    public RenderFragment? Trigger { get; set; }

    [Parameter]
    public string? TriggerIcon { get; set; }

    [Parameter]
    public string TriggerAriaLabel { get; set; } = Constants.DefaultTriggerAriaLabel;

    [Parameter]
    public string? TriggerCssClass { get; set; }

    [Parameter]
    public IReadOnlyList<IMenuEntry>? Items { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public MenuPlacement Placement { get; set; } = MenuPlacement.BottomEnd;

    [Parameter]
    public int Offset { get; set; } = Constants.DefaultOffset;

    [Parameter]
    public bool FlipEnabled { get; set; } = true;

    [Parameter]
    public string? Id { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool Animate { get; set; } = true;

    [Parameter]
    public string? MenuCssClass { get; set; }

    private string PopupId => string.IsNullOrWhiteSpace(Id) ? _generatedId : Id;

    private string Anchor => PopoverAnchor.ToDashedIdent(PopupId);

    private string TriggerStyle => $"anchor-name: {Anchor};";

    private bool HasTriggerCssClass => !string.IsNullOrWhiteSpace(TriggerCssClass);

    // The built-in trigger look applies only without app classes, so e.g. Bootstrap .btn classes aren't overridden.
    private string? TriggerButtonCss =>
        new CssBuilder(Constants.CssPopoverMenuTrigger)
            .AddClass($"{Constants.CssPopoverMenuTrigger}--default", !HasTriggerCssClass)
            .AddClass(TriggerCssClass!, HasTriggerCssClass)
            .Build();

    private string? PopupCss =>
        new CssBuilder(Constants.CssPopup)
            .AddClass(Constants.CssPopoverMenuPopup)
            .AddClass(PopoverAnchor.PlacementClass(Constants.CssPopoverMenuPopup, Placement))
            .AddClass($"{Constants.CssPopoverMenuPopup}--no-flip", !FlipEnabled)
            .AddClass(MenuSizeMetadata.GetSizeCss(Size), Size != Size.None)
            .AddClass(Constants.CssPopup + "--animate", Animate)
            .AddClass(MenuCssClass!, !string.IsNullOrEmpty(MenuCssClass))
            .Build();

    private string? PopupStyle =>
        new StyleBuilder()
            .AddStyle("position-anchor", Anchor)
            .AddStyle("--d20tek-menu-offset", $"{Offset}px", Offset != Constants.DefaultOffset)
            .Build();

    protected override string? CalculateCssClasses() =>
        new CssBuilder(Constants.CssFlyoutMenu)
            .AddClass(Constants.CssPopoverMenu)
            .AddClass(MenuSizeMetadata.GetSizeCss(Size), Size != Size.None)
            .AddClassFromAttributes(RemainingAttributes)
            .Build();

    protected override string? CalculateCssStyles() => MenuCss.RootStyles(RemainingAttributes);

    private static RenderFragment RenderEntry(IMenuEntry entry) =>
        builder => MenuEntryRenderer.RenderStatic(builder, entry);
}
