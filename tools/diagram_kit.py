"""
Минимальный набор примитивов для отрисовки диаграмм UML/IDEF0/ER
в высоком разрешении (PNG, supersampling x3).
"""
from PIL import Image, ImageDraw, ImageFont

SS = 3  # supersampling

FONT_REG = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
FONT_BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"

INK = "#1a1a1a"
BLUE = "#0b3d6b"
BLUE_L = "#e6eef7"
GREEN = "#1f6b3a"
GREEN_L = "#e6f2ea"
GREY = "#8a8a8a"
GREY_L = "#f2f2f2"
YELLOW_L = "#fdf3d7"
ORANGE = "#a35a12"
RED = "#9b2226"


class Canvas:
    def __init__(self, w, h, bg="white"):
        self.w, self.h = w, h
        self.img = Image.new("RGB", (int(w * SS), int(h * SS)), bg)
        self.d = ImageDraw.Draw(self.img)
        self._cache = {}

    # ---------- шрифты и текст ----------
    def font(self, size, bold=False):
        key = (size, bold)
        if key not in self._cache:
            self._cache[key] = ImageFont.truetype(
                FONT_BOLD if bold else FONT_REG, int(round(size * SS))
            )
        return self._cache[key]

    def tw(self, text, size=14, bold=False):
        b = self.d.textbbox((0, 0), text, font=self.font(size, bold))
        return (b[2] - b[0]) / SS

    def text(self, x, y, s, size=14, bold=False, anchor="mm", fill=INK):
        self.d.text((x * SS, y * SS), s, font=self.font(size, bold), fill=fill, anchor=anchor)

    def wrap(self, s, maxw, size=14, bold=False):
        words = s.split()
        out, cur = [], ""
        for wd in words:
            t = (cur + " " + wd).strip()
            if self.tw(t, size, bold) <= maxw or not cur:
                cur = t
            else:
                out.append(cur)
                cur = wd
        if cur:
            out.append(cur)
        return out

    def textblock(self, cx, cy, lines, size=14, bold=False, lh=None, fill=INK, align="center"):
        """Рисует блок строк с центром в (cx, cy)."""
        if isinstance(lines, str):
            lines = [lines]
        lh = lh or size * 1.32
        total = len(lines) * lh
        y = cy - total / 2 + lh / 2
        for i, s in enumerate(lines):
            b = bold[i] if isinstance(bold, list) else bold
            f = fill[i] if isinstance(fill, list) else fill
            if align == "center":
                self.text(cx, y + i * lh, s, size, b, "mm", f)
            else:
                self.text(cx, y + i * lh, s, size, b, "lm", f)

    # ---------- фигуры ----------
    def rect(self, x1, y1, x2, y2, fill="white", outline=INK, width=2, rx=0, dash=None):
        box = [x1 * SS, y1 * SS, x2 * SS, y2 * SS]
        if dash:
            pts = [(x1, y1), (x2, y1), (x2, y2), (x1, y2), (x1, y1)]
            for a, b in zip(pts, pts[1:]):
                self.line(a, b, width, outline, dash)
            return
        if rx:
            self.d.rounded_rectangle(box, radius=rx * SS, fill=fill,
                                     outline=outline, width=max(1, int(width * SS)))
        else:
            self.d.rectangle(box, fill=fill, outline=outline,
                             width=max(1, int(width * SS)))

    def ellipse(self, cx, cy, w, h, fill="white", outline=INK, width=2):
        self.d.ellipse([(cx - w / 2) * SS, (cy - h / 2) * SS,
                        (cx + w / 2) * SS, (cy + h / 2) * SS],
                       fill=fill, outline=outline, width=max(1, int(width * SS)))

    def circle(self, cx, cy, r, fill="white", outline=INK, width=2):
        self.ellipse(cx, cy, 2 * r, 2 * r, fill, outline, width)

    def polygon(self, pts, fill="white", outline=INK, width=2):
        self.d.polygon([(x * SS, y * SS) for x, y in pts], fill=fill,
                       outline=outline, width=max(1, int(width * SS)))

    def line(self, p1, p2, width=2, fill=INK, dash=None):
        if dash is None:
            self.d.line([p1[0] * SS, p1[1] * SS, p2[0] * SS, p2[1] * SS],
                        fill=fill, width=max(1, int(width * SS)))
        else:
            on, off = dash
            x1, y1 = p1
            x2, y2 = p2
            dx, dy = x2 - x1, y2 - y1
            dist = (dx * dx + dy * dy) ** 0.5
            if dist == 0:
                return
            ux, uy = dx / dist, dy / dist
            t = 0.0
            while t < dist:
                t2 = min(t + on, dist)
                self.d.line([(x1 + ux * t) * SS, (y1 + uy * t) * SS,
                             (x1 + ux * t2) * SS, (y1 + uy * t2) * SS],
                            fill=fill, width=max(1, int(width * SS)))
                t = t2 + off

    def polyline(self, pts, width=2, fill=INK, dash=None):
        for a, b in zip(pts, pts[1:]):
            self.line(a, b, width, fill, dash)

    def arrow(self, p1, p2, width=2, fill=INK, head=10, dash=None):
        x1, y1 = p1
        x2, y2 = p2
        dx, dy = x2 - x1, y2 - y1
        dist = (dx * dx + dy * dy) ** 0.5
        if dist < 0.01:
            return
        ux, uy = dx / dist, dy / dist
        hx, hy = x2 - ux * head, y2 - uy * head
        self.line(p1, (hx, hy), width, fill, dash)
        px, py = -uy, ux
        self.polygon([(x2, y2),
                      (hx + px * head * 0.42, hy + py * head * 0.42),
                      (hx - px * head * 0.42, hy - py * head * 0.42)], fill=fill, outline=fill, width=1)

    def path_arrow(self, pts, width=2, fill=INK, head=10, dash=None):
        """Ломаная со стрелкой на последнем сегменте."""
        for a, b in zip(pts[:-2], pts[1:-1]):
            self.line(a, b, width, fill, dash)
        self.arrow(pts[-2], pts[-1], width, fill, head, dash)

    def diamond(self, cx, cy, w, h, label=None, size=12, fill=YELLOW_L, outline=ORANGE):
        self.polygon([(cx, cy - h / 2), (cx + w / 2, cy), (cx, cy + h / 2), (cx - w / 2, cy)],
                     fill=fill, outline=outline, width=2)
        if label:
            self.textblock(cx, cy, label.split("\n"), size=size, lh=size * 1.2, fill=INK)

    def card(self, cx, cy, w, h, rows, title=None, size=12, fill="white",
             outline=BLUE, head_fill=BLUE_L, lh=None, align="left"):
        """Прямоугольник с заголовком и строками (таблица/сущность)."""
        x1, y1 = cx - w / 2, cy - h / 2
        x2, y2 = cx + w / 2, cy + h / 2
        self.rect(x1, y1, x2, y2, fill=fill, outline=outline, width=2)
        lh = lh or size * 1.45
        y = y1 + 10
        if title:
            self.rect(x1, y1, x2, y1 + 26, fill=head_fill, outline=outline, width=2)
            self.text(cx, y1 + 13, title, size + 1, True, "mm")
            y = y1 + 26 + 8
        for r in rows:
            if isinstance(r, tuple):
                txt, bold = r
            else:
                txt, bold = r, False
            if align == "left":
                self.text(x1 + 8, y + lh / 2 - 2, txt, size, bold, "lm")
            else:
                self.text(cx, y + lh / 2 - 2, txt, size, bold, "mm")
            y += lh
        return (x1, y1, x2, y2)

    def save(self, path):
        self.img.save(path, "PNG", optimize=True)
        return path
