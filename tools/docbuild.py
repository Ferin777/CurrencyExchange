"""Сборка пояснительной записки в .docx по требованиям методички ПолесГУ.

Форматирование:
  * А4, поля: верх 2,5 / низ 2,0 / лево 3,0 / право 1,5 см;
  * Times New Roman 14 пт, полуторный интервал, по ширине, отступ 1,25 см;
  * заголовок 1: 16 пт, полужирный, ПРОПИСНЫЕ, по центру, с новой страницы;
  * заголовок 2/3: 14 пт, полужирный, отступ 1,25 см, по ширине;
  * номера страниц — снизу по центру, начиная с введения.
"""
import os
import re

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import (WD_ALIGN_PARAGRAPH, WD_TAB_ALIGNMENT, WD_TAB_LEADER,
                            WD_BREAK)
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

BASE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(BASE)
IMG = os.path.join(ROOT, "docs", "img")

M_NS = 'xmlns:m="http://schemas.openxmlformats.org/officeDocument/2006/math"'
W_NS = 'xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"'


# ======================================================================
#  Стили
# ======================================================================
def set_font(style_or_run, name="Times New Roman", size=14, bold=None, italic=None):
    f = style_or_run.font
    f.name = name
    f.size = Pt(size)
    if bold is not None:
        f.bold = bold
    if italic is not None:
        f.italic = italic
    rpr = style_or_run.element.get_or_add_rPr()
    rfonts = rpr.find(qn("w:rFonts"))
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts")
        rpr.append(rfonts)
    for attr in ("w:ascii", "w:hAnsi", "w:eastAsia", "w:cs"):
        rfonts.set(qn(attr), name)


def setup_styles(doc):
    # --- Обычный текст ---
    st = doc.styles["Normal"]
    set_font(st, size=14)
    pf = st.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    pf.first_line_indent = Cm(1.25)
    pf.line_spacing = 1.5
    pf.space_before = Pt(0)
    pf.space_after = Pt(0)
    pf.widow_control = True
    # запрет висячих строк + авто
    st.element.get_or_add_pPr()

    # --- Заголовок 1 ---
    h1 = doc.styles["Heading 1"]
    set_font(h1, size=16, bold=True, italic=False)
    h1.font.color.rgb = RGBColor(0, 0, 0)
    pf = h1.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pf.first_line_indent = Cm(0)
    pf.line_spacing = 1.0
    pf.space_before = Pt(6)
    pf.space_after = Pt(9)
    pf.page_break_before = True
    pf.keep_with_next = True
    _no_hyphenation(h1)

    # --- Заголовок 2 ---
    h2 = doc.styles["Heading 2"]
    set_font(h2, size=14, bold=True, italic=False)
    h2.font.color.rgb = RGBColor(0, 0, 0)
    pf = h2.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    pf.first_line_indent = Cm(1.25)
    pf.line_spacing = 1.5
    pf.space_before = Pt(9)
    pf.space_after = Pt(6)
    pf.keep_with_next = True
    _no_hyphenation(h2)

    # --- Заголовок 3 ---
    h3 = doc.styles["Heading 3"]
    set_font(h3, size=14, bold=True, italic=False)
    h3.font.color.rgb = RGBColor(0, 0, 0)
    pf = h3.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    pf.first_line_indent = Cm(1.25)
    pf.line_spacing = 1.5
    pf.space_before = Pt(9)
    pf.space_after = Pt(6)
    pf.keep_with_next = True
    _no_hyphenation(h3)

    # --- Стили оглавления ---
    for lvl, ind in ((1, 0.0), (2, 0.5)):
        name = f"toc {lvl}"
        try:
            s = doc.styles[name]
        except KeyError:
            s = doc.styles.add_style(name, 1)  # paragraph
        set_font(s, size=14)
        pf = s.paragraph_format
        pf.first_line_indent = Cm(0)
        pf.left_indent = Cm(ind)
        pf.line_spacing = 1.5
        pf.space_before = Pt(0)
        pf.space_after = Pt(0)
        pf.tab_stops.add_tab_stop(Cm(16.5 - ind), WD_TAB_ALIGNMENT.RIGHT)

    # --- Стили оглавления ---
    for lvl, (sz, bold, ind, before) in {1: (14, False, 0.0, 4), 2: (14, False, 0.75, 0)}.items():
        name = f"toc {lvl}"
        try:
            ts = doc.styles[name]
        except KeyError:
            ts = doc.styles.add_style(name, 1)
        set_font(ts, size=sz, bold=bold, italic=False)
        ts.font.color.rgb = RGBColor(0, 0, 0)
        tp = ts.paragraph_format
        tp.first_line_indent = Cm(0)
        tp.left_indent = Cm(ind)
        tp.line_spacing = 1.15
        tp.space_before = Pt(before)
        tp.space_after = Pt(0)
        tp.alignment = WD_ALIGN_PARAGRAPH.LEFT

    # --- Стиль для подписи рисунка ---
    try:
        cap = doc.styles["Caption"]
    except KeyError:
        cap = doc.styles.add_style("Caption", 1)
    set_font(cap, size=14, bold=False, italic=False)
    cap.font.color.rgb = RGBColor(0, 0, 0)
    cap.base_style = doc.styles["Normal"]
    pf = cap.paragraph_format
    pf.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pf.first_line_indent = Cm(0)
    pf.line_spacing = 1.0
    pf.space_before = Pt(6)
    pf.space_after = Pt(6)


def _no_hyphenation(style):
    ppr = style.element.get_or_add_pPr()
    el = OxmlElement("w:suppressAutoHyphens")
    el.set(qn("w:val"), "true")
    ppr.append(el)


def setup_page(doc):
    sec = doc.sections[0]
    sec.page_width = Cm(21)
    sec.page_height = Cm(29.7)
    sec.top_margin = Cm(2.5)
    sec.bottom_margin = Cm(2.0)
    sec.left_margin = Cm(3.0)
    sec.right_margin = Cm(1.5)
    sec.header_distance = Cm(1.25)
    sec.footer_distance = Cm(1.0)


# ======================================================================
#  Формулы Word (OMML)
# ======================================================================
def _m(tag, inner, attrs=""):
    return f"<m:{tag}>{inner}</m:{tag}>"


def R(text, italic=True, bold=False):
    """Простой математический run."""
    rpr = "<m:rPr><m:sty m:val='p'/></m:rPr>" if not italic else ""
    if not italic and not bold:
        pass
    wpr = ""
    if bold or not italic:
        b = "<w:b/>" if bold else ""
        i = "" if not italic else "<w:i/>"
        wpr = f"<w:rPr>{b}{i}<w:rFonts w:ascii='Times New Roman' w:hAnsi='Times New Roman'/></w:rPr>"
    return (f"<m:r>{rpr}{wpr}"
            f"<m:t xml:space='preserve'>{text}</m:t></m:r>")


def SUB(base, sub):
    return _m("sSub", f"<m:e>{base}</m:e><m:sub>{sub}</m:sub>")


def SUP(base, sup):
    return _m("sSup", f"<m:e>{base}</m:e><m:sup>{sup}</m:sup>")


def FRAC(num, den):
    return _m("f", f"<m:num>{num}</m:num><m:den>{den}</m:den>")


def NARY(chrv, sub, sup, body):
    return (f"<m:nary><m:naryPr><m:chr m:val='{chrv}'/>"
            f"<m:limLoc m:val='undOvr'/><m:grow m:val='1'/></m:naryPr>"
            f"<m:sub>{sub}</m:sub><m:sup>{sup}</m:sup><m:e>{body}</m:e></m:nary>")


def add_equation(doc, body_xml, number=None):
    """Формула по центру, номер — у правого края (3.1)."""
    p = doc.add_paragraph()
    pf = p.paragraph_format
    pf.first_line_indent = Cm(0)
    pf.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pf.space_before = Pt(6)
    pf.space_after = Pt(6)
    if number:
        pf.tab_stops.add_tab_stop(Cm(16.5), WD_TAB_ALIGNMENT.RIGHT)

    omath = f"<m:oMath {M_NS}>{body_xml}</m:oMath>"
    p._p.append(parse_xml(omath))
    if number:
        run = p.add_run(f"\t({number})")
        set_font(run, size=14)

    # пояснение «где ...» оформляется отдельным абзацем без отступа
    return p


# ======================================================================
#  Блоки содержимого
# ======================================================================
def add_par(doc, text, indent=True, align="justify", size=14, space_after=0, bold=False):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(1.25) if indent else Cm(0)
    p.paragraph_format.line_spacing = 1.5 if size >= 13 else 1.15
    p.paragraph_format.alignment = {
        "justify": WD_ALIGN_PARAGRAPH.JUSTIFY,
        "center": WD_ALIGN_PARAGRAPH.CENTER,
        "left": WD_ALIGN_PARAGRAPH.LEFT,
        "right": WD_ALIGN_PARAGRAPH.RIGHT,
    }[align]
    p.paragraph_format.space_after = Pt(space_after)
    _add_runs_with_italic(p, text, size=size, bold=bold)
    return p


ITALIC_RE = re.compile(r"\{i\}(.+?)\{/i\}")
SUB_RE = re.compile(r"\{i\}(.+?)\{/i\}((?:\{s\}.+?\{/s\})+)")
SUB_PART = re.compile(r"\{s\}(.+?)\{/s\}")


def _emit_plain(p, text, size, bold):
    """Разметка {i}курсив{/i} и {s}нижний индекс{/s}."""
    pos = 0
    pattern = re.compile(r"\{i\}(.+?)\{/i\}|\{s\}(.+?)\{/s\}")
    for m in pattern.finditer(text):
        if m.start() > pos:
            r = p.add_run(text[pos:m.start()])
            set_font(r, size=size, bold=bold)
        if m.group(1) is not None:
            r = p.add_run(m.group(1))
            set_font(r, size=size, bold=bold, italic=True)
        else:
            r = p.add_run(m.group(2))
            set_font(r, size=size, bold=bold)
            r.font.subscript = True
        pos = m.end()
    if pos < len(text):
        r = p.add_run(text[pos:])
        set_font(r, size=size, bold=bold)


def _add_runs_with_italic(p, text, size=14, bold=False):
    """Поддержка {i}латиница{/i} — курсив, {s}индекс{/s} — нижний индекс."""
    _emit_plain(p, text, size, bold)


def where_paragraph(doc, lines, with_lead=False):
    for i, line in enumerate(lines):
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        if i == 0:
            p.paragraph_format.space_before = Pt(6)
        text = ("где " + line) if (i == 0 and with_lead) else line
        _emit_plain(p, text, 14, False)


def add_bullets(doc, items, marker="–"):
    for it in items:
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(1.25)
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        _add_runs_with_italic(p, f"{marker} {it}")


def add_numbered(doc, items, style="1)"):
    for i, it in enumerate(items, 1):
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(1.25)
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        mark = f"{i})" if style == "1)" else f"{i}."
        _add_runs_with_italic(p, f"{mark} {it}")


def add_figure(doc, filename, caption, width_cm=16.0):
    path = os.path.join(IMG, filename)
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.keep_with_next = True
    p.add_run().add_picture(path, width=Cm(width_cm))

    cap = doc.add_paragraph(style="Caption")
    cap.paragraph_format.keep_with_next = False
    r = cap.add_run(caption)
    set_font(r, size=14, bold=False, italic=False)


def _cell_borders(cell, top=True, bottom=True):
    tcPr = cell._tc.get_or_add_tcPr()
    borders = OxmlElement("w:tcBorders")
    for edge in ("top", "left", "bottom", "right"):
        el = OxmlElement(f"w:{edge}")
        if edge == "top" and top or edge == "bottom" and bottom:
            el.set(qn("w:val"), "single")
            el.set(qn("w:sz"), "6")
        else:
            el.set(qn("w:val"), "nil")
        borders.append(el)
    tcPr.append(borders)


def add_table(doc, caption, headers, rows, widths=None, font_size=12,
              header_size=12, align_center_cols=None, caption_indent=1.25):
    # заголовок таблицы
    cap = doc.add_paragraph()
    cap.paragraph_format.first_line_indent = Cm(caption_indent)
    cap.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    cap.paragraph_format.space_before = Pt(6)
    cap.paragraph_format.space_after = Pt(3)
    cap.paragraph_format.keep_with_next = True
    r = cap.add_run(caption)
    set_font(r, size=14)

    table = doc.add_table(rows=1, cols=len(headers))
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False

    align_center_cols = align_center_cols or []

    def fill(cell, text, bold=False, center=False, size=font_size):
        cell.text = ""
        p = cell.paragraphs[0]
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.line_spacing = 1.0
        p.paragraph_format.space_before = Pt(2)
        p.paragraph_format.space_after = Pt(2)
        p.paragraph_format.alignment = (WD_ALIGN_PARAGRAPH.CENTER if center
                                        else WD_ALIGN_PARAGRAPH.LEFT)
        rr = p.add_run(text)
        set_font(rr, size=size, bold=bold)

    hdr = table.rows[0]
    for i, h in enumerate(headers):
        fill(hdr.cells[i], h, bold=True, center=True, size=header_size)
        # повтор шапки на новой странице
    trPr = hdr._tr.get_or_add_trPr()
    tblHeader = OxmlElement("w:tblHeader")
    tblHeader.set(qn("w:val"), "true")
    trPr.append(tblHeader)

    for row in rows:
        cells = table.add_row().cells
        for i, val in enumerate(row):
            fill(cells[i], str(val), center=(i in align_center_cols))

    if widths:
        _apply_col_widths(table, widths)

    # пустой абзац после таблицы
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.0
    r = p.add_run("")
    set_font(r, size=6)


def _apply_col_widths(table, widths_cm):
    """Жёстко фиксирует ширины колонок: tblW, tblLayout, tblGrid и ширину каждой ячейки."""
    tbl = table._tbl
    tblPr = tbl.tblPr
    total = sum(widths_cm)

    tblW = tblPr.find(qn("w:tblW"))
    if tblW is None:
        tblW = OxmlElement("w:tblW")
        tblPr.append(tblW)
    tblW.set(qn("w:type"), "dxa")
    tblW.set(qn("w:w"), str(int(total * 567)))

    layout = tblPr.find(qn("w:tblLayout"))
    if layout is None:
        layout = OxmlElement("w:tblLayout")
        tblPr.append(layout)
    layout.set(qn("w:type"), "fixed")

    grid = tbl.find(qn("w:tblGrid"))
    if grid is not None:
        for gc in list(grid):
            grid.remove(gc)
    else:
        grid = OxmlElement("w:tblGrid")
        tbl.insert(list(tbl).index(tblPr) + 1, grid)
    for w in widths_cm:
        gc = OxmlElement("w:gridCol")
        gc.set(qn("w:w"), str(int(w * 567)))
        grid.append(gc)

    for row in table.rows:
        for i, w in enumerate(widths_cm):
            if i >= len(row.cells):
                continue
            cell = row.cells[i]
            tcPr = cell._tc.get_or_add_tcPr()
            tcW = tcPr.find(qn("w:tcW"))
            if tcW is None:
                tcW = OxmlElement("w:tcW")
                tcPr.append(tcW)
            tcW.set(qn("w:type"), "dxa")
            tcW.set(qn("w:w"), str(int(w * 567)))


def add_listing(doc, code, title=None):
    LIMIT = 84

    if title:
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.space_before = Pt(6)
        r = p.add_run(title)
        set_font(r, size=12, bold=True)

    for raw in code.splitlines():
        line = raw.rstrip()
        pieces = []
        while len(line) > LIMIT:
            cut = line.rfind(" ", 0, LIMIT)
            if cut < 40:
                cut = LIMIT
            pieces.append(line[:cut])
            line = "      " + line[cut:].lstrip()
        pieces.append(line)

        for piece in pieces:
            p = doc.add_paragraph()
            p.paragraph_format.first_line_indent = Cm(0)
            p.paragraph_format.left_indent = Cm(0.4)
            p.paragraph_format.line_spacing = 1.0
            p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.space_after = Pt(0)
            p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
            r = p.add_run(piece if piece.strip() else " ")
            set_font(r, name="Courier New", size=8)


# ======================================================================
#  Служебные элементы
# ======================================================================
def add_page_number_field(paragraph):
    run = paragraph.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = "PAGE"
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    txt = OxmlElement("w:t")
    txt.text = "1"
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_sep)
    run._r.append(txt)
    run._r.append(fld_end)
    set_font(run, size=12)


def add_toc_field(doc, entries=None):
    """Поле TOC. Если передан entries [(level, text, bookmark)], подставляется
    предварительное содержимое с полями PAGEREF — оно видно сразу, а по F9
    Word перестраивает оглавление с точными номерами страниц."""
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    run = p.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = 'TOC \\o "1-2" \\h \\z \\u'
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_sep)
    run._r.append(fld_end)


EST_PAGES = {
    "ВВЕДЕНИЕ": 5,
    "ГЛАВА 1. ОПИСАНИЕ И АНАЛИЗ ПРЕДМЕТНОЙ ОБЛАСТИ": 8,
    "1.1. Описание предметной области и бизнес-процессов банка": 8,
    "1.2. Сведения из теории валютно-обменных операций": 12,
    "1.3. Анализ проблем и обзор существующих программных средств": 17,
    "1.4. Постановка задачи и требования к программе": 22,
    "ГЛАВА 2. МОДЕЛИРОВАНИЕ И ПРОЕКТИРОВАНИЕ ПРОГРАММНОГО СРЕДСТВА": 26,
    "2.1. Проектирование системы": 26,
    "2.2. Проектирование базы данных": 38,
    "2.3. Проектирование пользовательских интерфейсов": 45,
    "ГЛАВА 3. РАЗРАБОТКА И ОТЛАДКА ПРОГРАММНОГО СРЕДСТВА": 54,
    "3.1. Обоснование инструментов разработки": 54,
    "3.2. Разработка и настройка базы данных": 57,
    "3.3. Разработка алгоритмов и программная реализация": 59,
    "3.4. Тестирование": 66,
    "3.5. Руководство пользователя": 71,
    "ЗАКЛЮЧЕНИЕ": 77,
    "СПИСОК ИСПОЛЬЗОВАННЫХ ИСТОЧНИКОВ": 81,
    "ПРИЛОЖЕНИЕ 1": 83,
    "ПРИЛОЖЕНИЕ 2": 92,
}



def collect_toc_entries(doc):
    entries = []
    i = 0
    for p in doc.paragraphs:
        t = p.text.strip()
        if p.style.name in ("Heading 1", "Heading 2") and t:
            if t in ("РЕФЕРАТ", "СОДЕРЖАНИЕ"):
                continue
            i += 1
            level = 1 if p.style.name == "Heading 1" else 2
            entries.append((level, t, f"_Toc{i:04d}", EST_PAGES.get(t, "")))
    return entries


def add_bookmarks(doc):
    """Расставляет закладки _Toc0001.. перед заголовками 1–2 уровня."""
    i = 0
    for p in doc.paragraphs:
        t = p.text.strip()
        if p.style.name in ("Heading 1", "Heading 2") and t:
            i += 1
            name = f"_Toc{i:04d}"
            start = OxmlElement("w:bookmarkStart")
            start.set(qn("w:id"), str(100 + i))
            start.set(qn("w:name"), name)
            end = OxmlElement("w:bookmarkEnd")
            end.set(qn("w:id"), str(100 + i))
            p._p.insert(0, start)
            p._p.append(end)
            p._toc_name = name



def add_toc_entries(doc, entries, after=None):
    """Предварительное содержимое оглавления: стили toc 1 / toc 2 + PAGEREF."""
    anchor = after._p.getnext() if after is not None else None
    made = []
    for level, text, bookmark, page in entries:
        p = doc.add_paragraph()
        made.append(p)
        style_name = "toc 1" if level == 1 else "toc 2"
        try:
            p.style = doc.styles[style_name]
        except KeyError:
            pass
        pf = p.paragraph_format
        pf.first_line_indent = Cm(0)
        pf.tab_stops.add_tab_stop(Cm(15.9), WD_TAB_ALIGNMENT.RIGHT, WD_TAB_LEADER.DOTS)

        r = p.add_run(text)
        set_font(r, size=14)
        r2 = p.add_run("\t")
        set_font(r2, size=14)
        # PAGEREF-поле
        fb = OxmlElement("w:fldChar"); fb.set(qn("w:fldCharType"), "begin")
        it = OxmlElement("w:instrText"); it.set(qn("xml:space"), "preserve")
        it.text = f" PAGEREF {bookmark} \\h "
        fs = OxmlElement("w:fldChar"); fs.set(qn("w:fldCharType"), "separate")
        num = OxmlElement("w:t"); num.text = str(page)
        fe = OxmlElement("w:fldChar"); fe.set(qn("w:fldCharType"), "end")
        r3 = p.add_run()
        set_font(r3, size=14)
        r3._r.append(fb); r3._r.append(it); r3._r.append(fs)
        r3._r.append(num); r3._r.append(fe)

    if anchor is not None:
        for p in made:
            anchor.addprevious(p._p)


def enable_update_fields(doc):
    settings = doc.settings.element
    el = OxmlElement("w:updateFields")
    el.set(qn("w:val"), "true")
    settings.append(el)
