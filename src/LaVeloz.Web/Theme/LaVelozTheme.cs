using MudBlazor;

namespace LaVeloz.Web.Theme;

/// <summary>
/// Tokens visuales de La Veloz tomados de docs/04. Se aplican al
/// MudThemeProvider y se complementan con clases de wwwroot/app.css.
/// </summary>
public static class LaVelozTheme
{
    public static readonly MudTheme Tema = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#F97316",
            Secondary = "#1F2937",
            Background = "#F3F4F6",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#111827",
            DrawerBackground = "#1F2937",
            DrawerText = "#E5E7EB",
            TextPrimary = "#111827",
            TextSecondary = "#6B7280",
            Error = "#DC2626",
            Success = "#059669",
            Warning = "#D97706",
            Info = "#2563EB",
            Divider = "#E5E7EB"
        }
    };
}
