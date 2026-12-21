namespace D20Tek.BlazorComponents.UnitTests.Core;

internal static class RendererInfoExtensions
{
    public static BunitContext UseStaticRenderer(this BunitContext ctx)
    {
        ctx.SetRendererInfo(new RendererInfo("Static", false));
        return ctx;
    }

    public static BunitContext UseInteractiveRenderer(this BunitContext ctx)
    {
        ctx.SetRendererInfo(new RendererInfo("Server", true));
        return ctx;
    }
}
