using System;

namespace ShortcutLib.Utils;

/// <summary>
/// General utilities for <see cref="ShortcutLib"/>.
/// </summary>
public static class GenUtil
{
    /// <summary>
    /// Parses a hex (HtmlString) code, then converts it to a usable <see cref="Color"/>.
    /// </summary>
    /// <param name="hex">A parsable hex. It does not need to start with #.</param>
    /// <returns><see cref="Color"/></returns>
    public static Color HexToColor(string hex)
    {
        var h = !hex.StartsWith("#") ? "#" + hex : hex;
        bool parsed = ColorUtility.TryParseHtmlString(h, out var color);
        return parsed ? color : default;
    }
}