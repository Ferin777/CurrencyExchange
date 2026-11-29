"""Сборка итогового документа «Пояснительная записка.docx»."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt

import ch1
import ch2
import ch3
import front
import back
from docbuild import (ROOT, add_page_number_field, enable_update_fields, set_font,
                      setup_page, setup_styles, add_bookmarks, collect_toc_entries,
                      add_toc_entries)


def add_footer_numbers(section):
    footer = section.footer
    footer.is_linked_to_previous = False
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    add_page_number_field(p)


def main():
    doc = Document()
    setup_styles(doc)
    setup_page(doc)

    # ---- раздел 1: титульный лист, задание, реферат, содержание (без номеров) ----
    sec1 = doc.sections[0]
    sec1.footer.is_linked_to_previous = False
    sec1.different_first_page_header_footer = False

    front.build_title(doc)
    doc.add_paragraph().add_run().add_break()
    front.build_task(doc)
    front.build_referat(doc)
    contents_anchor = front.build_contents(doc)

    # ---- раздел 2: основная часть, номера страниц снизу ----
    sec2 = doc.add_section(WD_SECTION.NEW_PAGE)
    setup_page(doc)
    sec2.footer.is_linked_to_previous = False
    add_footer_numbers(sec2)
    # нумерация продолжается с 1 (титул — 1, задание — 2, реферат — 3, содержание — 4)
    sectPr = sec2._sectPr
    pg = sectPr.find(qn("w:pgNumType"))
    if pg is None:
        pg = OxmlElement("w:pgNumType")
        sectPr.append(pg)
    pg.set(qn("w:start"), "1")

    front.build_intro(doc)
    ch1.build(doc)
    ch2.build(doc)
    ch3.build(doc)
    back.build_conclusion(doc)
    back.build_sources(doc)
    back.build_appendix(doc)

    # оглавление: закладки на заголовки + предварительные строки с номерами страниц
    add_bookmarks(doc)
    entries = collect_toc_entries(doc)
    add_toc_entries(doc, entries, after=contents_anchor)

    enable_update_fields(doc)
    out = os.path.join(ROOT, "Пояснительная записка.docx")
    doc.save(out)
    print("saved:", out, os.path.getsize(out) // 1024, "KB")


if __name__ == "__main__":
    main()
