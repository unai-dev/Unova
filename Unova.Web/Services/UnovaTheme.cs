using System.Text;
using MudBlazor;

namespace Unova.Web.Services;

//Un tema de la biblioteca. Spine y Accent son la tela y el dorado del lomo con el que se elige en la barra superior
public sealed record UnovaPalette(
    string ID, string Name, bool Dark,
    string Primary, string OnPrimary, string Accent, string Spine,
    string Background, string Tint, string Surface,
    string Text, string Muted, string Lines,
    string Drawer, string DrawerText,
    string Success, string Warning, string Error)
{
    public MudTheme Theme { get; } = UnovaTheme.Build(Primary, OnPrimary, Background, Tint, Surface, Text, Muted, Lines, Drawer, DrawerText, Success, Warning, Error);
}

public static class UnovaTheme
{
    public const string DEFAULT_LIGHT = "bosque";
    public const string DEFAULT_DARK = "noche";

    private static readonly string[] Sans = ["Atkinson Hyperlegible Next", "Segoe UI Variable Text", "Segoe UI", "system-ui", "-apple-system", "Roboto", "sans-serif"];
    private static readonly string[] Serif = ["Literata", "Constantia", "Iowan Old Style", "Palatino Linotype", "Georgia", "serif"];

    public static readonly IReadOnlyList<UnovaPalette> All =
    [
        new("bosque", "Bosque", false,
            Primary: "#1f5a4c", OnPrimary: "#ffffff", Accent: "#d3a640", Spine: "#1f5a4c",
            Background: "#edf1ee", Tint: "#e1e8e4", Surface: "#ffffff",
            Text: "#15302a", Muted: "#4d645e", Lines: "#d3ddd9",
            Drawer: "#163a32", DrawerText: "#cfe0da",
            Success: "#1f7a4d", Warning: "#8a5a0b", Error: "#a1303b"),
        new("indigo", "Índigo", false,
            Primary: "#2e3f91", OnPrimary: "#ffffff", Accent: "#e0b04a", Spine: "#2e3f91",
            Background: "#eceff7", Tint: "#dfe3f0", Surface: "#ffffff",
            Text: "#171d3a", Muted: "#4c5373", Lines: "#d6daea",
            Drawer: "#1b2350", DrawerText: "#d3d8f0",
            Success: "#1f7a4d", Warning: "#8a5a0b", Error: "#a1303b"),
        new("burdeos", "Burdeos", false,
            Primary: "#7d2635", OnPrimary: "#ffffff", Accent: "#d8b26a", Spine: "#7d2635",
            Background: "#f2eeef", Tint: "#e9e1e3", Surface: "#ffffff",
            Text: "#2b1519", Muted: "#665055", Lines: "#e2d7d9",
            Drawer: "#3c121a", DrawerText: "#eed6da",
            Success: "#2f6f45", Warning: "#8a5a0b", Error: "#b0232f"),
        new("pizarra", "Pizarra", false,
            Primary: "#2c4a5e", OnPrimary: "#ffffff", Accent: "#a9d1c8", Spine: "#3d5566",
            Background: "#eceeef", Tint: "#e0e4e6", Surface: "#ffffff",
            Text: "#1b262d", Muted: "#505e68", Lines: "#d7dcdf",
            Drawer: "#232f38", DrawerText: "#d4dde2",
            Success: "#1f7a4d", Warning: "#8a5a0b", Error: "#a1303b"),
        new("noche", "Noche", true,
            Primary: "#e2b45c", OnPrimary: "#261a04", Accent: "#e2b45c", Spine: "#24425a",
            Background: "#0e1820", Tint: "#1c2b37", Surface: "#16232d",
            Text: "#e6edf1", Muted: "#9fb1bc", Lines: "#273846",
            Drawer: "#09121a", DrawerText: "#c5d3dc",
            Success: "#79c99a", Warning: "#e2b45c", Error: "#ef8f97"),
        new("ciruela", "Ciruela", true,
            Primary: "#d7a8e6", OnPrimary: "#2a1033", Accent: "#e6c98a", Spine: "#5a3466",
            Background: "#19131c", Tint: "#2b2230", Surface: "#231b27",
            Text: "#efe7f1", Muted: "#b3a3b8", Lines: "#3a2e40",
            Drawer: "#120c15", DrawerText: "#dccfe0",
            Success: "#7fcf9f", Warning: "#e6c98a", Error: "#f19aa2"),
    ];

    public static UnovaPalette Find(string? id) =>
        All.FirstOrDefault(x => x.ID == id) ?? All.First(x => x.ID == DEFAULT_LIGHT);

    //Ids validos para el script que aplica el tema antes de pintar (wwwroot/theme.js)
    public static string IDs => string.Join(' ', All.Select(x => x.ID));

    //Variables CSS por tema, para las paginas estaticas (login y registro) y los detalles que MudBlazor no cubre
    public static string Css { get; } = BuildCss();

    private static string BuildCss()
    {
        var css = new StringBuilder();
        foreach (var p in All)
        {
            css.Append($"[data-theme={p.ID}]{{color-scheme:{(p.Dark ? "dark" : "light")};")
               .Append($"--u-primary:{p.Primary};--u-on-primary:{p.OnPrimary};--u-accent:{p.Accent};--u-spine:{p.Spine};")
               .Append($"--u-bg:{p.Background};--u-tint:{p.Tint};--u-surface:{p.Surface};")
               .Append($"--u-text:{p.Text};--u-muted:{p.Muted};--u-lines:{p.Lines};")
               .Append($"--u-drawer:{p.Drawer};--u-drawer-text:{p.DrawerText};--u-error:{p.Error};}}");
        }
        return css.ToString();
    }

    internal static MudTheme Build(string primary, string onPrimary, string background, string tint, string surface,
        string text, string muted, string lines, string drawer, string drawerText, string success, string warning, string error)
    {
        T Fill<T>(T p) where T : Palette
        {
            p.Primary = primary;
            p.PrimaryContrastText = onPrimary;
            p.Secondary = warning;
            p.Tertiary = primary;
            p.Info = primary;
            p.InfoContrastText = onPrimary;
            p.Success = success;
            p.Warning = warning;
            p.Error = error;
            p.Background = background;
            p.BackgroundGray = tint;
            p.Surface = surface;
            p.AppbarBackground = surface;
            p.AppbarText = text;
            p.DrawerBackground = drawer;
            p.DrawerText = drawerText;
            p.DrawerIcon = drawerText;
            p.TextPrimary = text;
            p.TextSecondary = muted;
            p.ActionDefault = muted;
            p.LinesDefault = lines;
            p.LinesInputs = muted;
            p.TableLines = lines;
            p.TableHover = tint;
            p.Divider = lines;
            return p;
        }

        return new MudTheme
        {
            PaletteLight = Fill(new PaletteLight()),
            PaletteDark = Fill(new PaletteDark()),
            LayoutProperties = new LayoutProperties { DefaultBorderRadius = "6px", DrawerWidthLeft = "256px" },
            Typography = new Typography
            {
                Default = new DefaultTypography { FontFamily = Sans, FontSize = ".9375rem", LineHeight = "1.5", LetterSpacing = "normal" },
                H6 = new H6Typography { FontFamily = Serif, FontSize = "1.25rem", FontWeight = "600", LineHeight = "1.3", LetterSpacing = "-.005em" },
                Button = new ButtonTypography { FontFamily = Sans, FontSize = ".9rem", FontWeight = "700", LetterSpacing = ".01em", TextTransform = "none" },
            },
        };
    }
}
