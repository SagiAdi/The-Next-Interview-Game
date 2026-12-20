# Draws the character sheets of the game (Assets/Art/Characters/*.png), pixel by pixel.
# Run:  python3 tools/make_characters.py Assets/Art/Characters   (needs Pillow)
# Then run Tools > Next Interview > Create Everything in Unity to import the sheets.
# Layout of a sheet: 4 directions (down, left, right, up) x 4 walk frames, each 32x32, in a 128x128 image.
import sys
from PIL import Image

OUT = (22, 20, 34, 255)

def shade(c, k):
    return tuple(max(0, min(255, int(v * k))) for v in c[:3]) + (255,)

class Canvas:
    def __init__(self):
        self.im = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        self.p = self.im.load()
    def px(self, x, y, c):
        if 0 <= x < 32 and 0 <= y < 32:
            self.p[x, y] = c
    def rect(self, x0, y0, x1, y1, c):  # inclusive
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.px(x, y, c)

def finish(cv, shadow=True):
    im, p = cv.im, cv.p
    # outline
    solid = [[p[x, y][3] > 0 for x in range(32)] for y in range(32)]
    for y in range(32):
        for x in range(32):
            if not solid[y][x]:
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < 32 and 0 <= ny < 32 and solid[ny][nx]:
                        p[x, y] = OUT
                        break
    if shadow:
        for y in range(28, 32):
            for x in range(7, 25):
                dx = (x - 15.5) / 9.0
                dy = (y - 29.5) / 2.2
                if dx * dx + dy * dy <= 1 and p[x, y][3] == 0:
                    p[x, y] = (0, 0, 0, 80)
    return im

def draw_front(cv, ch, f, back):
    skin, hair, jacket, pants = ch["skin"], ch["hair"], ch["jacket"], ch["pants"]
    shirt, tie = ch.get("shirt", (240, 240, 245, 255)), ch.get("tie")
    lift = {1: "L", 3: "R"}.get(f)
    by = -1 if lift else 0
    # legs
    for side, x0 in (("L", 11), ("R", 17)):
        up = 1 if lift == side else 0
        top = 22 + by
        bot = 27 - up
        cv.rect(x0, top, x0 + 3, bot, pants)
        cv.rect(x0 + 3, top, x0 + 3, bot, shade(pants, 0.78))
        cv.rect(x0 - 1, bot, x0 + 3, bot + 1, ch.get("shoes", (40, 34, 52, 255)))
    # arms (swing in opposite phase)
    swing = {1: (1, -1), 3: (-1, 1)}.get(f, (0, 0))
    for x0, s in ((7, swing[0]), (22, swing[1])):
        cv.rect(x0, 15 + by + s, x0 + 2, 21 + by + s, jacket)
        cv.rect(x0 + (2 if x0 == 22 else 0), 15 + by + s, x0 + (2 if x0 == 22 else 0), 21 + by + s, shade(jacket, 0.8))
        cv.rect(x0, 22 + by + s, x0 + 2, 23 + by + s, skin)
    # torso
    cv.rect(10, 14 + by, 21, 23 + by, jacket)
    cv.rect(20, 14 + by, 21, 23 + by, shade(jacket, 0.8))
    cv.rect(10, 23 + by, 21, 23 + by, shade(jacket, 0.7))
    if not back:
        if ch["style"] == "suit":
            cv.rect(14, 14 + by, 17, 19 + by, shirt)
            for i in range(4):
                cv.px(13 + i // 2 * 0 + (0 if i < 2 else 0), 14 + by + i, shade(jacket, 0.65))
            cv.px(13, 14 + by, shade(jacket, 0.65)); cv.px(14, 15 + by, shade(jacket, 0.65)); cv.px(15, 16 + by, shade(jacket, 0.65))
            cv.px(18, 14 + by, shade(jacket, 0.65)); cv.px(17, 15 + by, shade(jacket, 0.65)); cv.px(16, 16 + by, shade(jacket, 0.65))
            if tie:
                cv.rect(15, 15 + by, 16, 21 + by, tie)
                cv.rect(16, 15 + by, 16, 21 + by, shade(tie, 0.8))
            cv.px(10 + 1, 18 + by, shade(jacket, 1.25))  # button-ish highlight
        elif ch["style"] == "hoodie":
            cv.rect(13, 14 + by, 18, 15 + by, shade(jacket, 0.7))   # hood opening
            cv.rect(14, 16 + by, 14, 19 + by, (235, 235, 235, 255))  # strings
            cv.rect(17, 16 + by, 17, 19 + by, (235, 235, 235, 255))
            cv.rect(12, 21 + by, 19, 22 + by, shade(jacket, 0.85))   # pocket
        else:
            cv.rect(14, 14 + by, 17, 15 + by, skin)  # tee neckline
    else:
        if ch["style"] == "suit":
            cv.rect(15, 18 + by, 15, 23 + by, shade(jacket, 0.65))  # back vent
        if ch["style"] == "hoodie":
            cv.rect(12, 14 + by, 19, 17 + by, shade(jacket, 0.85))  # hood
    if ch.get("bag") and not back:
        for i in range(10):
            cv.px(11 + i, 14 + by + i * 8 // 10 + 0, ch["bag"])
        cv.rect(8, 21 + by, 10, 24 + by, ch["bag"])
        cv.rect(8, 24 + by, 10, 24 + by, shade(ch["bag"], 0.7))
    # neck + head
    cv.rect(14, 13 + by, 17, 14 + by, shade(skin, 0.85))
    head_top = 3 + by
    cv.rect(11, head_top + 1, 20, 13 + by, skin)
    cv.rect(12, head_top, 19, head_top, skin)
    cv.rect(20, head_top + 4, 20, 13 + by, shade(skin, 0.88))
    if back:
        cv.rect(11, head_top + 1, 20, 12 + by, hair)
        cv.rect(12, head_top, 19, head_top, hair)
        cv.rect(19, head_top + 3, 20, 12 + by, shade(hair, 0.75))
        if ch["hairstyle"] == "long":
            cv.rect(11, 13 + by, 20, 17 + by, hair)
            cv.rect(19, 13 + by, 20, 17 + by, shade(hair, 0.75))
    else:
        # hair cap and fringe
        cv.rect(11, head_top, 20, head_top + 2, hair)
        cv.rect(12, head_top - 1, 19, head_top - 1, hair)
        cv.rect(11, head_top + 3, 11, head_top + 4, hair)
        cv.rect(20, head_top + 3, 20, head_top + 4, hair)
        cv.rect(14, head_top + 3, 17, head_top + 3, hair) if ch["hairstyle"] != "short" else None
        cv.px(13, head_top, shade(hair, 1.5)); cv.px(14, head_top - 1, shade(hair, 1.5))
        if ch["hairstyle"] == "long":
            cv.rect(10, head_top + 3, 11, 17 + by, hair)
            cv.rect(20, head_top + 3, 21, 17 + by, hair)
            cv.rect(21, head_top + 3, 21, 17 + by, shade(hair, 0.75))
        # eyes, brows, mouth, blush
        eye = (28, 24, 40, 255)
        cv.rect(13, 9 + by, 13, 10 + by, eye); cv.rect(18, 9 + by, 18, 10 + by, eye)
        cv.px(13, 9 + by, (255, 255, 255, 255)) if False else None
        cv.px(14, 8 + by, shade(hair, 0.9)); cv.px(13, 8 + by, shade(hair, 0.9))
        cv.px(17, 8 + by, shade(hair, 0.9)); cv.px(18, 8 + by, shade(hair, 0.9))
        cv.px(15, 12 + by, shade(skin, 0.6)); cv.px(16, 12 + by, shade(skin, 0.6))
        cv.px(12, 11 + by, shade(skin, 1.0) if False else (232, 140, 130, 255)); cv.px(19, 11 + by, (232, 140, 130, 255))
        if ch.get("glasses"):
            gl = (30, 30, 46, 255)
            cv.rect(12, 8 + by, 14, 8 + by, gl); cv.rect(17, 8 + by, 19, 8 + by, gl)
            cv.rect(12, 11 + by, 14, 11 + by, gl); cv.rect(17, 11 + by, 19, 11 + by, gl)
            cv.px(12, 9 + by, gl); cv.px(12, 10 + by, gl); cv.px(14, 9 + by, gl); cv.px(14, 10 + by, gl)
            cv.px(17, 9 + by, gl); cv.px(17, 10 + by, gl); cv.px(19, 9 + by, gl); cv.px(19, 10 + by, gl)
            cv.px(15, 9 + by, gl); cv.px(16, 9 + by, gl)
        if ch.get("beard"):
            cv.rect(12, 12 + by, 19, 13 + by, shade(hair, 0.9)); cv.rect(14, 12 + by, 17, 12 + by, shade(skin, 0.6))

def draw_side(cv, ch, f):
    # facing LEFT; the right-facing sheet row is a mirror
    skin, hair, jacket, pants = ch["skin"], ch["hair"], ch["jacket"], ch["pants"]
    lift = {1: "A", 3: "B"}.get(f)
    by = -1 if lift else 0
    off = {0: 0, 1: 3, 2: 0, 3: -3}[f]  # leg scissor
    shoes = ch.get("shoes", (40, 34, 52, 255))
    # back leg
    bx = 14 - off // 1 if False else 14 - off
    for x0, col, ln in ((14 + off, pants, 0), (14 - off, shade(pants, 0.78), 0)):
        top = 22 + by
        cv.rect(x0, top, x0 + 3, 27, col)
        cv.rect(x0 - 1, 27, x0 + 3, 28, shoes)
    # back arm (behind torso)
    arm_off = {0: 0, 1: -3, 2: 0, 3: 3}[f]
    cv.rect(14 - arm_off // 1 + 0, 15 + by, 16 - arm_off, 21 + by, shade(jacket, 0.75))
    # torso
    cv.rect(12, 14 + by, 20, 23 + by, jacket)
    cv.rect(19, 14 + by, 20, 23 + by, shade(jacket, 0.8))
    cv.rect(12, 23 + by, 20, 23 + by, shade(jacket, 0.7))
    if ch["style"] == "suit":
        cv.rect(12, 14 + by, 12, 19 + by, shirt_c(ch))
        if ch.get("tie"):
            cv.rect(12, 16 + by, 13, 21 + by, ch["tie"])
    if ch["style"] == "hoodie":
        cv.rect(17, 14 + by, 20, 16 + by, shade(jacket, 0.8))
    # bag
    if ch.get("bag"):
        cv.rect(18, 20 + by, 21, 25 + by, ch["bag"])
        cv.rect(18, 25 + by, 21, 25 + by, shade(ch["bag"], 0.7))
    # front arm
    ax = 14 + arm_off
    cv.rect(ax, 15 + by, ax + 2, 21 + by, jacket)
    cv.rect(ax + 2, 15 + by, ax + 2, 21 + by, shade(jacket, 0.8))
    cv.rect(ax, 22 + by, ax + 2, 23 + by, skin)
    # neck, head
    cv.rect(13, 13 + by, 16, 14 + by, shade(skin, 0.85))
    ht = 3 + by
    cv.rect(11, ht + 1, 20, 13 + by, skin)
    cv.rect(12, ht, 19, ht, skin)
    cv.px(10, 10 + by, skin); cv.px(10, 11 + by, skin)         # nose
    # hair
    cv.rect(11, ht, 20, ht + 2, hair); cv.rect(12, ht - 1, 19, ht - 1, hair)
    cv.rect(15, ht + 3, 20, ht + 7, hair)                     # back of the head
    cv.rect(19, ht + 3, 20, ht + 7, shade(hair, 0.75))
    cv.rect(11, ht + 3, 12, ht + 3, hair)
    cv.px(13, ht, shade(hair, 1.5)); cv.px(14, ht - 1, shade(hair, 1.5))
    if ch["hairstyle"] == "long":
        cv.rect(15, ht + 3, 21, 17 + by, hair)
        cv.rect(20, ht + 3, 21, 17 + by, shade(hair, 0.75))
    # eye, mouth, ear
    cv.rect(12, 9 + by, 12, 10 + by, (28, 24, 40, 255))
    cv.px(11, 8 + by, shade(hair, 0.9)); cv.px(12, 8 + by, shade(hair, 0.9))
    cv.px(11, 12 + by, shade(skin, 0.6))
    cv.px(16, 10 + by, shade(skin, 0.8)); cv.px(16, 11 + by, shade(skin, 0.8))
    if ch.get("glasses"):
        gl = (30, 30, 46, 255)
        cv.rect(11, 8 + by, 14, 8 + by, gl); cv.rect(11, 11 + by, 14, 11 + by, gl)
        cv.px(14, 9 + by, gl); cv.px(14, 10 + by, gl); cv.px(11, 9 + by, gl); cv.px(11, 10 + by, gl)
        cv.rect(15, 9 + by, 17, 9 + by, gl)
    if ch.get("beard"):
        cv.rect(11, 12 + by, 15, 13 + by, shade(hair, 0.9))

def shirt_c(ch):
    return ch.get("shirt", (240, 240, 245, 255))

def make_sheet(ch):
    sheet = Image.new("RGBA", (128, 128), (0, 0, 0, 0))
    for f in range(4):
        cv = Canvas(); draw_front(cv, ch, f, False); sheet.paste(finish(cv), (f * 32, 0))
        cv = Canvas(); draw_side(cv, ch, f); left = finish(cv)
        sheet.paste(left, (f * 32, 32))
        sheet.paste(left.transpose(Image.FLIP_LEFT_RIGHT), (f * 32, 64))
        cv = Canvas(); draw_front(cv, ch, f, True); sheet.paste(finish(cv), (f * 32, 96))
    return sheet

SKIN = [(244, 196, 160, 255), (222, 168, 128, 255), (170, 118, 84, 255), (120, 80, 58, 255)]
CHARS = {
    "player": dict(skin=SKIN[0], hair=(70, 44, 30, 255), jacket=(46, 98, 190, 255), pants=(44, 48, 72, 255), style="suit",
                   tie=(235, 190, 60, 255), hairstyle="short", bag=(150, 92, 52, 255)),
    "npc_a": dict(skin=SKIN[1], hair=(120, 40, 36, 255), jacket=(30, 140, 130, 255), pants=(52, 56, 66, 255), style="suit",
                  tie=None, hairstyle="long", shirt=(250, 235, 215, 255)),
    "npc_b": dict(skin=SKIN[0], hair=(170, 172, 180, 255), jacket=(96, 98, 110, 255), pants=(50, 50, 60, 255), style="suit",
                  tie=(190, 50, 56, 255), hairstyle="short", glasses=True),
    "npc_c": dict(skin=SKIN[3], hair=(22, 20, 24, 255), jacket=(236, 150, 50, 255), pants=(48, 62, 90, 255), style="hoodie",
                  hairstyle="short"),
    "npc_d": dict(skin=SKIN[2], hair=(30, 26, 30, 255), jacket=(120, 70, 160, 255), pants=(40, 40, 52, 255), style="suit",
                  tie=(240, 240, 245, 255), hairstyle="long", glasses=True),
    "npc_e": dict(skin=SKIN[1], hair=(52, 36, 28, 255), jacket=(70, 70, 82, 255), pants=(36, 36, 46, 255), style="suit",
                  tie=(40, 110, 200, 255), hairstyle="short", beard=True),
}

if __name__ == "__main__":
    out = sys.argv[1]
    for name, ch in CHARS.items():
        make_sheet(ch).save(f"{out}/{name}.png")
    # preview
    names = list(CHARS)
    prev = Image.new("RGBA", (128 * len(names) + 8 * (len(names) - 1), 128), (60, 64, 80, 255))
    for i, n in enumerate(names):
        prev.alpha_composite(Image.open(f"{out}/{n}.png"), (i * 136, 0))
    prev.resize((prev.width * 3, prev.height * 3), Image.NEAREST).save(f"{out}/preview.png")
