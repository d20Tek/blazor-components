using D20Tek.BlazorComponents.Utilities;
using Microsoft.AspNetCore.Components;

namespace D20Tek.BlazorComponents;

public partial class SwitchInput : BaseComponent
{
    private const string _cssSwitchInputContainer = "switch-input";
    private readonly string _generatedId = Guid.NewGuid().ToString("N");

    public SwitchInput() => Size = Size.None;

    [Parameter]
    [EditorRequired]
    public string Name { get; set; } = string.Empty;

    [Parameter]
    public bool Checked { get; set; }

    [Parameter]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public string Value { get; set; } = "true";

    [Parameter]
    public bool EmitHiddenFalse { get; set; } = true;

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public string ToggleColor { get; set; } = string.Empty;

    [Parameter]
    public string? Id { get; set; }

    [Parameter]
    public string? AriaDescribedBy { get; set; }

    private string InputId => string.IsNullOrWhiteSpace(Id) ? _generatedId : Id;

    protected override string? CalculateCssClasses() =>
        new CssBuilder(_cssSwitchInputContainer).AddClass(ToggleSizeMetadata.GetSizeCss(Size))
                                                .AddClassFromAttributes(RemainingAttributes)
                                                .Build();

    protected override string? CalculateCssStyles() =>
        new StyleBuilder().AddStyle("--switch-input-on-color", ToggleColor, !string.IsNullOrWhiteSpace(ToggleColor))
                          .AddStyleFromAttributes(RemainingAttributes)
                          .Build();
}
