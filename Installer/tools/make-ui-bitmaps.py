"""Draws the WiX setup wizard bitmaps from the ABS logo.

  WixUIDialog.bmp  493 x 312: green side panel (164 px, the width WixUI leaves for it: text starts at
                   130-135 dialog units) with the logo card, cream content area with the triangle motif.
  WixUIBanner.bmp  493 x 58: banner of the inner pages (progress etc.), triangle at the right.

Usage (from MachineConfiguration-main):  python Installer\\tools\\make-ui-bitmaps.py
Writes to "Install files". The colours are the ones of the Advanced Installer bitmaps (InstallDialog.jpg).
"""
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
OUT = os.path.join(ROOT, 'Install files')
LOGO = os.path.join(ROOT, 'VisionPro.VMS.ServerSetup', 'VisionLogo.ico')
FONTS = os.path.join(os.environ.get('WINDIR', r'C:\Windows'), 'Fonts')

GREEN_TOP, GREEN_BOTTOM = (75, 180, 95), (14, 104, 40)
CREAM, TRIANGLE = (250, 248, 236), (227, 236, 217)
BANNER_BG = (240, 240, 240)
PANEL_W = 164


def font(name, size):
    return ImageFont.truetype(os.path.join(FONTS, name), size)


def gradient(w, h, top, bottom):
    im = Image.new('RGB', (w, h))
    d = ImageDraw.Draw(im)
    for y in range(h):
        t = y / (h - 1)
        d.line([(0, y), (w, y)], fill=tuple(round(a + (b - a) * t) for a, b in zip(top, bottom)))
    return im


def logo(max_w, max_h):
    ico = Image.open(LOGO)
    ico.size = (256, 256)
    im = ico.convert('RGBA')
    im = im.crop(im.getbbox())
    im.thumbnail((max_w, max_h), Image.LANCZOS)
    return im


def dialog():
    im = Image.new('RGB', (493, 312), CREAM)
    d = ImageDraw.Draw(im)
    d.polygon([(320, 288), (468, 288), (394, 160)], fill=TRIANGLE)          # motif of the old bitmap

    panel = gradient(PANEL_W, 312, GREEN_TOP, GREEN_BOTTOM)
    shade = Image.new('RGBA', panel.size, (0, 0, 0, 0))
    ImageDraw.Draw(shade).polygon([(18, 312), (146, 312), (82, 200)], fill=(255, 255, 255, 28))
    panel = Image.alpha_composite(panel.convert('RGBA'), shade).convert('RGB')
    im.paste(panel, (0, 0))

    card = (18, 26, PANEL_W - 18, 90)
    d.rounded_rectangle(card, radius=8, fill=(255, 255, 255))
    lg = logo(card[2] - card[0] - 20, card[3] - card[1] - 16)
    im.paste(lg, ((card[0] + card[2] - lg.width) // 2, (card[1] + card[3] - lg.height) // 2), lg)

    cx = PANEL_W // 2
    d.text((cx, 112), 'VisionPro', font=font('seguisb.ttf', 22), fill=(255, 255, 255), anchor='mt')
    d.text((cx, 142), 'Video Management System', font=font('segoeui.ttf', 11), fill=(222, 240, 226), anchor='mt')
    d.line([(PANEL_W, 0), (PANEL_W, 312)], fill=(10, 90, 34))
    return im


def banner():
    im = Image.new('RGB', (493, 58), BANNER_BG)
    d = ImageDraw.Draw(im)
    tri = gradient(56, 40, (60, 170, 85), (14, 104, 40)).convert('RGBA')
    mask = Image.new('L', tri.size, 0)
    ImageDraw.Draw(mask).polygon([(0, 39), (55, 39), (44, 0)], fill=255)
    im.paste(tri, (420, 13), mask)
    d.rectangle([(0, 55), (493, 57)], fill=(43, 129, 66))
    return im


if __name__ == '__main__':
    dialog().save(os.path.join(OUT, 'WixUIDialog.bmp'))
    banner().save(os.path.join(OUT, 'WixUIBanner.bmp'))
    print('written to', OUT)
