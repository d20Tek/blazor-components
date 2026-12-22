using Microsoft.AspNetCore.Components.Rendering;
using System.Diagnostics;

namespace D20Tek.BlazorComponents;

internal static class MenuEntryRenderer
{
    public static void Render(RenderTreeBuilder builder, IMenuEntry entry, FlyoutMenu owner)
    {
        switch (entry)
        {
            case MenuLinkItem link:
                MenuMarkup.RenderLink(
                    builder, link.Label, link.Icon, link.IconContent, link.IsDisabled,
                    link.IsDestructive, link.AriaLabel, link.Href, link.Target,
                    owner.WrapClose(link.CloseOnClick, EventCallback.Empty));
                break;
            case MenuActionItem action:
                MenuMarkup.RenderAction(
                    builder, action.Label, action.Icon, action.IconContent, action.IsDisabled,
                    action.IsDestructive, action.AriaLabel,
                    owner.WrapClose(action.CloseOnClick, action.OnClick));
                break;
            case MenuHeaderItem header:
                MenuMarkup.RenderHeader(builder, header.Label);
                break;
            case MenuSeparatorItem:
                MenuMarkup.RenderSeparator(builder);
                break;
            default:
                break;
        }
    }

    // PopoverMenu entries: links, headers and separators only. A default EventCallback (unlike EventCallback.Empty)
    // has no delegate, so Blazor emits no click handler.
    public static void RenderStatic(RenderTreeBuilder builder, IMenuEntry entry)
    {
        switch (entry)
        {
            case MenuLinkItem link:
                MenuMarkup.RenderLink(
                    builder, link.Label, link.Icon, link.IconContent, link.IsDisabled,
                    link.IsDestructive, link.AriaLabel, link.Href, link.Target,
                    default, rovingTabIndex: false);
                break;
            case MenuActionItem action:
                WarnActionSkipped(action.Label);
                break;
            case MenuHeaderItem header:
                MenuMarkup.RenderHeader(builder, header.Label);
                break;
            case MenuSeparatorItem:
                MenuMarkup.RenderSeparator(builder);
                break;
            default:
                break;
        }
    }

    public static void WarnActionSkipped(string label) =>
        Debug.WriteLine($"PopoverMenu supports link entries only; skipped the action item '{label}'.");
}
