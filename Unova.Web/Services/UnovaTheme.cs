using MudBlazor;

namespace Unova.Web.Services;

public static class UnovaTheme
{
    private static readonly string[] Sans = ["Segoe UI Variable Text", "Segoe UI", "system-ui", "-apple-system", "Roboto", "sans-serif"];

    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#14524a",
            Secondary = "#8a5a0b",
            Tertiary = "#3d5a80",
            Success = "#1f7a4d",
            Warning = "#8a5a0b",
            Error = "#a1303b",
            Info = "#3d5a80",
            Background = "#eef2f1",
            BackgroundGray = "#e4eae8",
            Surface = "#ffffff",
            AppbarBackground = "#ffffff",
            AppbarText = "#17302c",
            DrawerBackground = "#12312d",
            DrawerText = "#c9d8d4",
            DrawerIcon = "#8fb0a8",
            TextPrimary = "#17302c",
            TextSecondary = "#526762",
            LinesDefault = "#d5dedb",
            LinesInputs = "#8a9c97",
            TableLines = "#e1e8e6",
            TableHover = "#f4f7f6",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#6fc2b0",
            PrimaryContrastText = "#0c2420",
            Secondary = "#dca84e",
            SecondaryContrastText = "#2b1d03",
            Tertiary = "#9db7d8",
            Success = "#6fc795",
            SuccessContrastText = "#0c2416",
            Warning = "#dca84e",
            WarningContrastText = "#2b1d03",
            Error = "#ec8a92",
            ErrorContrastText = "#3a0c11",
            Info = "#9db7d8",
            InfoContrastText = "#0f1d2e",
            Background = "#10201d",
            BackgroundGray = "#16302b",
            Surface = "#182c28",
            AppbarBackground = "#182c28",
            AppbarText = "#e4eeeb",
            DrawerBackground = "#0c1917",
            DrawerText = "#c9d8d4",
            DrawerIcon = "#8fb0a8",
            TextPrimary = "#e4eeeb",
            TextSecondary = "#a3b8b2",
            ActionDefault = "#a3b8b2",
            LinesDefault = "#2c4640",
            LinesInputs = "#64807a",
            TableLines = "#26403a",
            TableHover = "#1e3631",
        },
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "6px", DrawerWidthLeft = "248px" },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = Sans, FontSize = ".9375rem", LineHeight = "1.5", LetterSpacing = "normal" },
            H6 = new H6Typography { FontFamily = Sans, FontSize = "1.1875rem", FontWeight = "650", LineHeight = "1.3", LetterSpacing = "-.005em" },
            Button = new ButtonTypography { FontFamily = Sans, FontSize = ".9rem", FontWeight = "600", LetterSpacing = "normal", TextTransform = "none" },
        },
    };
}
