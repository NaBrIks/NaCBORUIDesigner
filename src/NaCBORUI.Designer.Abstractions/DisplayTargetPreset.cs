// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Oleg Kozhevnikov
namespace NaCBORUI.Designer.Abstractions;

/// <summary>Pixel format used by the target display for offline contrast verification.</summary>
public enum DisplayColorFormat
{
    Rgb565,
    Rgb888
}

/// <summary>
/// Hardware-agnostic display preset for offline layout authoring.
/// Independent of product plugins (such as NaSDeck or NaDash).
/// </summary>
public sealed record DisplayTargetPreset(
    string Id,
    string Name,
    int Width,
    int Height,
    DisplayColorFormat ColorFormat = DisplayColorFormat.Rgb565,
    int MinTouchTargetPx = 44)
{
    public static IReadOnlyList<DisplayTargetPreset> BuiltInPresets { get; } =
    [
        new("s3-lcd7-800x480", "800×480 (7\" RGB565)", 800, 480, DisplayColorFormat.Rgb565, 44),
        new("480x320", "480×320 (3.5\" RGB565)", 480, 320, DisplayColorFormat.Rgb565, 40),
        new("t-display-s3", "320×170 (T-Display-S3)", 320, 170, DisplayColorFormat.Rgb565, 32),
        new("desktop-1024x600", "1024×600 (RGB888)", 1024, 600, DisplayColorFormat.Rgb888, 44)
    ];
}
