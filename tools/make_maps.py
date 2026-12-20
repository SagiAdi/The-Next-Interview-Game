"""Draws the four level maps from the rows in Assets/Editor/SetupWizard.cs into docs/maps/*.png.
Run: python3 tools/make_maps.py   (needs Pillow)"""
import re, os
from PIL import Image, ImageDraw, ImageFont

src = open("Assets/Editor/SetupWizard.cs", encoding="utf-8").read()
names = {"TutorialRows": ("map_0_tutorial", "0 Tutorial"), "EasyRows": ("map_1_easy", "1 Easy"),
         "MediumRows": ("map_2_medium", "2 Medium"), "HardRows": ("map_3_hard", "3 Hard")}
COL = {"#": (60, 63, 75), ".": (200, 205, 215), ",": (120, 170, 235), "i": (240, 200, 110), "P": (60, 200, 90),
       "J": (230, 130, 40), "c": (200, 205, 215), "d": (235, 120, 120)}
font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 14)
big = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 18)
os.makedirs("docs/maps", exist_ok=True)
for key, (fname, title) in names.items():
    m = re.search(r"string\[\] " + key + r"\s*=\s*\{(.*?)\};", src, re.S)
    rows = re.findall(r'"([^"]+)"', m.group(1))
    h, w = len(rows), len(rows[0])
    cell = 22 if w <= 20 else 16
    top, bottom = 34, 60
    img = Image.new("RGB", (w * cell + 20, h * cell + top + bottom), (250, 250, 250))
    d = ImageDraw.Draw(img)
    d.text((10, 6), f"Level {title}  ({w}x{h} squares)", fill=(20, 20, 20), font=big)
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            x0, y0 = 10 + x * cell, top + y * cell
            d.rectangle([x0, y0, x0 + cell - 1, y0 + cell - 1], fill=COL[ch])
            if ch == "c":
                d.ellipse([x0 + 3, y0 + 3, x0 + cell - 4, y0 + cell - 4], fill=(170, 60, 200))
            if ch == "P":
                d.text((x0 + cell // 4, y0), "P", fill="white", font=font)
            if ch == "J":
                d.rectangle([x0 + 2, y0 + 2, x0 + cell - 3, y0 + cell - 3], outline=(120, 60, 0))
            if ch == "d":
                d.ellipse([x0 + 4, y0 + 4, x0 + cell - 5, y0 + cell - 5], fill=(200, 30, 30))
    ly = h * cell + top + 12
    items = [("wall", COL["#"]), ("street", COL["."]), ("puzzle room", COL[","]), ("interview room", COL["i"]),
             ("start", COL["P"]), ("job board", COL["J"]), ("contact spot", (170, 60, 200)), ("distraction zone", (200, 30, 30))]
    x = 10
    for label, color in items:
        d.rectangle([x, ly, x + 14, ly + 14], fill=color)
        d.text((x + 19, ly - 1), label, fill=(20, 20, 20), font=font)
        x += 19 + d.textlength(label, font=font) + 16
    img.save(f"docs/maps/{fname}.png")
    print(fname, w, h, "contact spots:", sum(r.count("c") for r in rows), "distraction squares:", sum(r.count("d") for r in rows),
          "puzzle-room squares:", sum(r.count(",") for r in rows))
