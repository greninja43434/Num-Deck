#!/usr/bin/env python3
"""Generates the Num Deck app icon (PNG + Windows ICO).

Run from the repo root with Pillow installed:
    python tools/generate_icons.py
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
ASSETS = ROOT / "src" / "NumDeck" / "Assets"
ASSETS.mkdir(parents=True, exist_ok=True)

SIZE = 1024
START = (103, 118, 255)
END = (38, 211, 232)
AMBER = (255, 209, 102, 255)
WHITE = (255, 255, 255, 248)


def lerp(a, b, t):
    return int(round(a + (b - a) * t))


def make_base():
    gradient = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    px = gradient.load()
    for y in range(SIZE):
        for x in range(SIZE):
            t = (x * 0.58 + y * 0.42) / SIZE
            # Soft radial glow near the top-left corner.
            glow = max(0.0, 1.0 - ((x - 300) ** 2 + (y - 260) ** 2) ** 0.5 / 780.0) * 0.16
            r = lerp(START[0], END[0], t)
            g = lerp(START[1], END[1], t)
            b = lerp(START[2], END[2], t)
            r = min(255, int(r + (255 - r) * glow))
            g = min(255, int(g + (255 - g) * glow))
            b = min(255, int(b + (255 - b) * glow))
            px[x, y] = (r, g, b, 255)

    mask = Image.new("L", (SIZE, SIZE), 0)
    ImageDraw.Draw(mask).rounded_rectangle((40, 40, SIZE - 40, SIZE - 40), radius=228, fill=255)
    icon = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    icon.paste(gradient, (0, 0), mask)

    # Soft top highlight on the tile.
    highlight = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    ImageDraw.Draw(highlight).rounded_rectangle((40, 40, SIZE - 40, SIZE - 40), radius=228, outline=(255, 255, 255, 72), width=10)
    icon = Image.alpha_composite(icon, highlight)

    # 3x3 keypad keys with a soft shadow and one amber center key.
    key = 170
    gap = 44
    start = (SIZE - (3 * key + 2 * gap)) // 2
    shadow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    shadow_draw = ImageDraw.Draw(shadow)
    for row in range(3):
        for col in range(3):
            x = start + col * (key + gap)
            y = start + row * (key + gap)
            shadow_draw.rounded_rectangle((x, y + 16, x + key, y + key + 16), radius=44, fill=(8, 16, 40, 74))
    shadow = shadow.filter(ImageFilter.GaussianBlur(16))
    icon = Image.alpha_composite(icon, shadow)

    keys = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    draw = ImageDraw.Draw(keys)
    for row in range(3):
        for col in range(3):
            x = start + col * (key + gap)
            y = start + row * (key + gap)
            fill = AMBER if (row, col) == (1, 1) else WHITE
            draw.rounded_rectangle((x, y, x + key, y + key), radius=44, fill=fill)
            if fill is WHITE:
                draw.rounded_rectangle((x + 22, y + 22, x + key - 22, y + key - 22), radius=24, fill=(112, 126, 255, 26))
    icon = Image.alpha_composite(icon, keys)
    return icon


def main():
    base = make_base()
    png_256 = base.resize((256, 256), Image.Resampling.LANCZOS)
    png_path = ASSETS / "NumDeck-256.png"
    png_256.save(png_path, "PNG")

    ico_path = ASSETS / "NumDeck.ico"
    base.resize((256, 256), Image.Resampling.LANCZOS).save(
        ico_path,
        format="ICO",
        sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)],
    )

    # A BMP-only icon for the NSIS installer and uninstaller.
    installer_ico = ROOT / "installer" / "NumDeck.ico"
    base.resize((256, 256), Image.Resampling.LANCZOS).save(
        installer_ico,
        format="ICO",
        sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)],
        bitmap_format="bmp",
    )
    print("Wrote", png_path)
    print("Wrote", ico_path)
    print("Wrote", installer_ico)


if __name__ == "__main__":
    main()
