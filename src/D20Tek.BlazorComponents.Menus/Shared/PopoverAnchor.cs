namespace D20Tek.BlazorComponents;

// Shared CSS anchor positioning helpers for the Popover API components (PopoverPanel, PopoverMenu).
internal static class PopoverAnchor
{
    private const string _anchorPrefix = "--";
    private static readonly Dictionary<MenuPlacement, string> _placementSuffix = new()
    {
        { MenuPlacement.BottomStart, "bottom-start" },
        { MenuPlacement.BottomEnd, "bottom-end" },
        { MenuPlacement.TopStart, "top-start" },
        { MenuPlacement.TopEnd, "top-end" },
        { MenuPlacement.LeftStart, "left-start" },
        { MenuPlacement.LeftEnd, "left-end" },
        { MenuPlacement.RightStart, "right-start" },
        { MenuPlacement.RightEnd, "right-end" },
    };

    // The placement modifier class for a popup block, e.g. "d20tek-popover-menu__popup--bottom-end".
    public static string PlacementClass(string block, MenuPlacement placement) =>
        $"{block}--{_placementSuffix[placement]}";

    // CSS anchor names are dashed idents: prefix "--" when missing and replace characters an ident can't hold.
    public static string ToDashedIdent(string name)
    {
        var trimmed = name.Trim();
        var body = trimmed.StartsWith(_anchorPrefix, StringComparison.Ordinal) ? trimmed[2..] : trimmed;
        var safe = string.Concat(body.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '-'));
        return _anchorPrefix + safe;
    }
}
