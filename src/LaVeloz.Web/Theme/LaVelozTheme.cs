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

    // Paleta oscura "slate": capas diferenciadas (fondo < sidebar < superficies)
    // para que las tarjetas se despeguen del fondo y los campos se distingan.
    public const string OscuroFondo = "#263548";
    public const string OscuroFondoSecundario = "#1F2D3E";
    public const string OscuroSuperficie = "#364A63";
    public const string OscuroBarras = "#0F172A";
    public const string OscuroBorde = "#556C8E";
    public const string OscuroTexto = "#F8FAFC";
    public const string OscuroTextoSecundario = "#94A3B8";
    public const string OscuroPrimario = "#0D9488";
    public const string OscuroPrimarioHover = "#14B8A6";
    public const string OscuroContraste = "#0B1120";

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
        // MudThemeProvider aplica PaletteDark automaticamente cuando el sistema
        // operativo esta en modo oscuro (ObserveSystemDarkModeChange = true).
        PaletteDark = new PaletteDark
        {
            Primary = OscuroPrimario,
            PrimaryDarken = "#0F766E",
            PrimaryLighten = OscuroPrimarioHover,
            PrimaryContrastText = OscuroContraste,
            Secondary = "#CBD5E1",
            SecondaryDarken = "#94A3B8",
            SecondaryLighten = "#E2E8F0",
            SecondaryContrastText = OscuroContraste,
            Tertiary = AcentoMarca,
            TertiaryDarken = "#C2410C",
            TertiaryLighten = "#FB923C",
            TertiaryContrastText = OscuroContraste,
            Background = OscuroFondo,
            BackgroundGray = OscuroFondoSecundario,
            Surface = OscuroSuperficie,
            AppbarBackground = OscuroBarras,
            AppbarText = OscuroTexto,
            DrawerBackground = OscuroBarras,
            DrawerText = "#CBD5E1",
            DrawerIcon = "#94A3B8",
            TextPrimary = OscuroTexto,
            TextSecondary = OscuroTextoSecundario,
            TextDisabled = "#64748B",
            ActionDefault = "#CBD5E1",
            ActionDisabled = "#475569",
            ActionDisabledBackground = OscuroSuperficie,
            LinesDefault = OscuroBorde,
            LinesInputs = OscuroBorde,
            Divider = OscuroBorde,
            DividerLight = "#405572",
            TableLines = OscuroBorde,
            TableStriped = "#2F415A",
            TableHover = "#405772",
            Error = "#EF4444",
            ErrorContrastText = OscuroContraste,
            ErrorDarken = "#DC2626",
            ErrorLighten = "#F87171",
            Success = "#22C55E",
            SuccessContrastText = OscuroContraste,
            SuccessDarken = "#16A34A",
            SuccessLighten = "#4ADE80",
            Warning = "#F59E0B",
            WarningContrastText = OscuroContraste,
            WarningDarken = "#D97706",
            WarningLighten = "#FBBF24",
            Info = "#38BDF8",
            InfoContrastText = OscuroContraste,
            InfoDarken = "#0EA5E9",
            InfoLighten = "#7DD3FC"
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
