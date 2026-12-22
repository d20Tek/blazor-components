using D20Tek.BlazorComponents;

namespace D20Tek.FullSample.Ssr.Components.Pages;

// Option lists and query parsing for the GET forms that replace the Wasm sample's interactive parameter panels.
internal static class SampleOptions
{
    public static readonly (Size Value, string Label)[] Sizes =
    [
        (Size.ExtraSmall, "Extra Small"),
        (Size.Small, "Small"),
        (Size.Medium, "Medium"),
        (Size.Large, "Large"),
        (Size.ExtraLarge, "Extra Large"),
    ];

    // [SupplyParameterFromQuery] doesn't bind enums, so pages take the raw string and parse it here.
    public static T ParseEnum<T>(string? value, T fallback) where T : struct, Enum =>
        Enum.TryParse<T>(value, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed) ? parsed : fallback;
}
