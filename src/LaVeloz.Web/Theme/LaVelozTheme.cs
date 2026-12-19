using MudBlazor;

namespace LaVeloz.Web.Theme;

/// <summary>
/// Tokens visuales centralizados de La Veloz. El pulido UI/UX define una
/// paleta sobria (teal como primario) manteniendo el naranja de marca como
/// acento. Las clases de wwwroot/app.css consumen los mismos valores.
/// </summary>
public static class LaVelozTheme
{
    public const string Primario = "#0F766E";
    public const string PrimarioOscuro = "#115E59";
    public const string AcentoMarca = "#EA580C";
    public const string Fondo = "#F4F6F8";
    public const string Superficie = "#FFFFFF";
    public const string Borde = "#E2E8F0";
    public const string TextoPrincipal = "#0F172A";
    public const string TextoSecundario = "#64748B";
    public const string Sidebar = "#0F172A";

    public static readonly MudTheme Tema = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = Primario,
            PrimaryDarken = PrimarioOscuro,
            PrimaryLighten = "#14B8A6",
            PrimaryContrastText = "#FFFFFF",
            Secondary = "#334155",
            SecondaryDarken = "#1E293B",
            SecondaryLighten = "#475569",
            SecondaryContrastText = "#FFFFFF",
            Tertiary = AcentoMarca,
            TertiaryDarken = "#C2410C",
            TertiaryLighten = "#F97316",
            TertiaryContrastText = "#FFFFFF",
            Background = Fondo,
            BackgroundGray = "#EEF1F5",
            Surface = Superficie,
            AppbarBackground = Superficie,
            AppbarText = TextoPrincipal,
            DrawerBackground = Sidebar,
            DrawerText = "#CBD5E1",
            DrawerIcon = "#94A3B8",
            TextPrimary = TextoPrincipal,
            TextSecondary = TextoSecundario,
            TextDisabled = "#94A3B8",
            ActionDefault = "#475569",
            LinesDefault = Borde,
            LinesInputs = "#CBD5E1",
            Divider = Borde,
            DividerLight = "#EEF2F6",
            TableLines = Borde,
            TableStriped = "#F8FAFC",
            TableHover = "#F1F5F9",
            Error = "#B91C1C",
            ErrorContrastText = "#FFFFFF",
            ErrorDarken = "#991B1B",
            ErrorLighten = "#EF4444",
            Success = "#15803D",
            SuccessContrastText = "#FFFFFF",
            SuccessDarken = "#166534",
            SuccessLighten = "#22C55E",
            Warning = "#B45309",
            WarningContrastText = "#FFFFFF",
            WarningDarken = "#92400E",
            WarningLighten = "#F59E0B",
            Info = "#1D4ED8",
            InfoContrastText = "#FFFFFF",
            InfoDarken = "#1E40AF",
            InfoLighten = "#3B82F6"
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["Inter", "Segoe UI", "system-ui", "-apple-system", "sans-serif"],
                FontSize = "0.875rem"
            },
            H4 = new H4Typography { FontWeight = "700", FontSize = "1.75rem" },
            H5 = new H5Typography { FontWeight = "700", FontSize = "1.5rem", LineHeight = "1.2" },
            H6 = new H6Typography { FontWeight = "600", FontSize = "1rem", LineHeight = "1.35" },
            Subtitle1 = new Subtitle1Typography { FontWeight = "600", FontSize = "0.9375rem" },
            Subtitle2 = new Subtitle2Typography { FontWeight = "600", FontSize = "0.875rem" },
            Body1 = new Body1Typography { FontSize = "0.875rem", LineHeight = "1.5" },
            Body2 = new Body2Typography { FontSize = "0.8125rem", LineHeight = "1.45" },
            Caption = new CaptionTypography { FontSize = "0.75rem", LineHeight = "1.4" },
            Overline = new OverlineTypography
            {
                FontSize = "0.6875rem",
                FontWeight = "700",
                LetterSpacing = "0.08em"
            },
            Button = new ButtonTypography
            {
                FontWeight = "600",
                FontSize = "0.8125rem",
                TextTransform = "none"
            }
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "10px",
            AppbarHeight = "64px",
            DrawerWidthLeft = "260px"
        }
    };
}
