using System;
using System.Reflection;

namespace ExtrabbitCode.Inventor.MetaReader.App.Common;

/// <summary>Central app metadata for the title bar and the About dialog.</summary>
internal static class AppInfo
{
    public const string Name = "ExtrabbitCode MetaReader";
    public const string Tagline = "Read .ipt / .iam / .idw / .ipn / .stp metadata without Autodesk Inventor";
    public const string Description =
        "Inspect Autodesk Inventor and STEP metadata - iProperties, " +
        "references, thumbnails, per-model-state values and neutral CAD headers - straight from the file, " +
        "without Autodesk Inventor installed.";

    public const string ExtrabbitUrl = "https://extrabbitcode.com";
    public const string PrivacyUrl = "https://metareader.extrabbitcode.com/docs/privacy";
    public const string GitHubUrl = "https://github.com/TWiesendanger/ExtrabbitCode.Inventor.MetaReader";
    public const string DocsUrl   = "https://metareader.extrabbitcode.com/";

    public static string Version
    {
        get
        {
            Version? v = Assembly.GetExecutingAssembly().GetName().Version;
            return v is null ? "1.0.0.0" : $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
        }
    }

    /// <summary>Newest first.</summary>
    public static readonly (string Version, string[] Notes)[] History =
    [
        ("1.4.1.0", [
            "The app is now called ExtrabbitCode MetaReader. Nothing else changes - your settings, recent files and cached 3D views carry over.",
            "Generating a 3D view with Inventor now also works for a file opened from the command line with a relative path."
        ]),
        ("1.4.0.0", [
            "iLogic: see whether a document carries rules, each rule's options and code, and which events trigger them - in the sidebar, a new iLogic tab, and the CLI ('invmeta ilogic', plus iLogic in 'info' and 'json').",
            "Light and dark theme are now honoured consistently across every dialog and surface - the What's new panel, Settings, the engine chooser, the samples gallery and more - including when the app theme differs from the Windows system theme.",
            "A dedicated dark-mode accent colour, tuned for dark backgrounds instead of borrowing the Windows system highlight.",
            "Assorted visual polish, including rounded corners on the About dialog."
        ]),
        ("1.3.0.0", [
            "Damaged files are now diagnosed precisely: MetaReader tells apart a stale segment registry it can repair from destroyed segment data it cannot, and for the latter explains why no repair is possible and what to do instead (restore a backup).",
            "3D generation always runs in its own dedicated Inventor instance that is shut down afterwards, so it never disturbs an Inventor session you have open - and is more reliable.",
            "More thorough logging throughout the app to make problems easier to diagnose."
        ]),
        ("1.2.0.0", [
            "STEP file support (.stp/.step) - header metadata and the 3D model, in the app and the CLI.",
            "Redlining: draw on the 3D model - freehand, shapes, text and an eraser, organized in layers with per-layer camera poses, saved with the cached viewable.",
            "3D paint: strokes that stick to the model surface and stay put while you orbit.",
            "Built-in 3D engine: best-effort viewables for parts and assemblies without Inventor installed.",
            "Body coloring in the 3D viewer - a colour per body, one click (or key) to toggle.",
            "Rebindable keyboard shortcuts with a viewer shortcuts window.",
            "A richer sample gallery on the start page, including STEP samples."
        ]),
        ("1.1.0.0", [
            "Interactive reference graph with three layouts (Left-Right, Top-Bottom and an organic Network), node thumbnails, expand/collapse, fit and fullscreen.",
            "Home tab with a recent-files list, always one click away.",
            "Colour-coded document categories - Content Center, Piping, Frame Generator, Weldment, Sheet Metal, iPart/iAssembly and more.",
            "A bundled sample assembly to open straight from the welcome screen.",
            "3D generation now runs Inventor hidden and silent by default.",
            "In-app tips, close-other / close-all tabs, and a diagnostics log in Settings."
        ]),
        ("1.0.0.0", [
            "First release.",
            "Reads document type, all iProperties, custom properties, thumbnail, referenced files and version info from .ipt / .iam / .idw / .ipn.",
            "Per-model-state iProperties with a side-by-side comparison of what differs between states."
        ])
    ];
}
