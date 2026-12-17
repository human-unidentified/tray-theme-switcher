namespace ThemeSwitcher;

/// <summary>Draws the tray icon at run time, so it fits any DPI and the taskbar color.</summary>
internal static unsafe class TrayIconPainter
{
    private const int Samples = 4;

    public static nint Create(ThemeMode? mode, bool lightTaskbar, int size)
    {
        if (size <= 0)
        {
            return 0;
        }

        var pixels = new uint[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var alpha = (uint)Math.Round(Coverage(mode, x, y, size) * 255);
                var channel = lightTaskbar ? 0 : alpha; // premultiplied black or white
                pixels[y * size + x] = alpha << 24 | channel << 16 | channel << 8 | channel;
            }
        }

        var header = new Native.BITMAPINFOHEADER
        {
            biSize = (uint)sizeof(Native.BITMAPINFOHEADER),
            biWidth = size,
            biHeight = -size, // top-down rows
            biPlanes = 1,
            biBitCount = 32,
        };
        var color = Native.CreateDIBSection(0, in header, 0, out var bits, 0, 0);
        if (color == 0 || bits == 0)
        {
            DeleteObjectIfNotNull(color);
            return 0;
        }

        pixels.CopyTo(new Span<uint>((void*)bits, pixels.Length));
        var mask = Native.CreateBitmap(size, size, 1, 1, 0);
        if (mask == 0)
        {
            DeleteObjectIfNotNull(color);
            return 0;
        }

        var info = new Native.ICONINFO { fIcon = 1, hbmMask = mask, hbmColor = color };
        var icon = Native.CreateIconIndirect(in info);
        DeleteObjectIfNotNull(color);
        DeleteObjectIfNotNull(mask);
        return icon;
    }

    private static void DeleteObjectIfNotNull(nint handle)
    {
        if (handle != 0)
        {
            Native.DeleteObject(handle);
        }
    }

    private static float Coverage(ThemeMode? mode, int x, int y, int size)
    {
        var hits = 0;
        for (var sy = 0; sy < Samples; sy++)
        {
            for (var sx = 0; sx < Samples; sx++)
            {
                var u = (x + (sx + 0.5f) / Samples) / size;
                var v = (y + (sy + 0.5f) / Samples) / size;
                if (IsInside(mode, u, v))
                {
                    hits++;
                }
            }
        }

        return hits / (float)(Samples * Samples);
    }

    // u and v go from 0 to 1 across the icon.
    private static bool IsInside(ThemeMode? mode, float u, float v) => mode switch
    {
        ThemeMode.Dark => IsInCircle(u, v, 0.5f, 0.5f, 0.42f) && !IsInCircle(u, v, 0.72f, 0.32f, 0.36f),
        ThemeMode.Light => IsInSun(u - 0.5f, v - 0.5f),
        ThemeMode.Mixed => IsInHalfDisk(u, v),
        _ => IsInMirroredHalfDisk(u, v),
    };

    private static bool IsInCircle(float u, float v, float cu, float cv, float r) =>
        (u - cu) * (u - cu) + (v - cv) * (v - cv) <= r * r;

    private static bool IsInSun(float du, float dv)
    {
        var distance = MathF.Sqrt(du * du + dv * dv);
        if (distance <= 0.2f)
        {
            return true;
        }

        if (distance is < 0.3f or > 0.47f)
        {
            return false;
        }

        const float step = MathF.PI / 4;
        var angle = MathF.Atan2(dv, du);
        var rayAngle = MathF.Round(angle / step) * step;
        return distance * MathF.Abs(MathF.Sin(angle - rayAngle)) <= 0.045f;
    }

    // A ring with the left half filled: dark Windows, light apps.
    private static bool IsInHalfDisk(float u, float v)
    {
        var du = u - 0.5f;
        var dv = v - 0.5f;
        var distance = MathF.Sqrt(du * du + dv * dv);
        return distance <= 0.42f && (distance >= 0.34f || du <= 0);
    }

    // A ring with the right half filled: light Windows, dark apps, the "Custom" combination.
    private static bool IsInMirroredHalfDisk(float u, float v)
    {
        var du = u - 0.5f;
        var dv = v - 0.5f;
        var distance = MathF.Sqrt(du * du + dv * dv);
        return distance <= 0.42f && (distance >= 0.34f || du >= 0);
    }
}
