"""Макеты экранов: журнал операций, отчёт, пользователи, калькулятор."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from diagram_kit import Canvas, INK, BLUE, BLUE_L, GREEN, GREEN_L, GREY, GREY_L, ORANGE, RED

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "docs", "img")


def p(name):
    return os.path.join(OUT, name)


def main_frame(c, title, tabs, active_idx, w=1500, h=900):
    c.rect(20, 20, 20 + w, 20 + h, fill="#f4f6f9", outline="#8ea3b8", width=2)
    c.rect(20, 20, 20 + w, 800 - 744 + 56, fill="#e8edf3", outline="#8ea3b8", width=1)
    c.text(40, 38, title, 11, False, "lm", GREY)
    c.text(20 + w - 40, 38, "—  □  ✕", 12, False, "rm", GREY)

    c.rect(20, 56, 20 + w, 112, fill="#003f6e", outline="#003f6e", width=1)
    c.text(40, 84, "ОАО «Полесский коммерческий банк»  ·  ОбменПро", 10, True, "lm", "white")
    c.text(20 + w - 40, 84, "v1.0.0", 9, False, "rm", "#bcd3e8")

    c.rect(20, 112, 20 + w, 140, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(44, 126, "Файл", 10, False, "lm")
    c.text(104, 126, "Справка", 10, False, "lm")

    x = 34
    for i, t in enumerate(tabs):
        tw = c.tw(t, 10) + 34
        active = i == active_idx
        c.rect(x, 148, x + tw, 178, fill="white" if active else "#e4e9ef", outline="#c9d4df", width=1)
        c.text(x + tw / 2, 163, t, 10, active, "mm", INK if active else GREY)
        x += tw + 2

    c.rect(20, 20 + h - 50, 20 + w, 20 + h, fill="#eaf0f5", outline="#c9d4df", width=1)
    c.text(40, 20 + h - 25, "ОАО «ПКБ»", 9, True, "lm", BLUE)
    c.text(110, 20 + h - 25, "|", 9, False, "lm", GREY)
    c.text(124, 20 + h - 25, "Ковалёва Елена Сергеевна (Кассир-операционист)", 9, False, "lm")
    c.text(20 + w - 40, 20 + h - 25, "Выйти", 9, False, "rm", BLUE)


def toolbar(c, items, y=190, x0=34):
    c.rect(34, y, 1466, y + 44, fill="white", outline="#dde3ea", width=1)
    x = x0 + 10
    for label, kind in items:
        if kind == "label":
            c.text(x, y + 22, label, 9, False, "lm", GREY)
            x += c.tw(label, 9) + 8
        elif kind == "combo":
            c.rect(x, y + 10, x + 120, y + 34, fill="white", outline="#aab7c4", width=1)
            c.text(x + 8, y + 22, label, 9, False, "lm", INK)
            c.text(x + 112, y + 22, "▾", 8, False, "rm", GREY)
            x += 130
        elif kind == "date":
            c.rect(x, y + 10, x + 110, y + 34, fill="white", outline="#aab7c4", width=1)
            c.text(x + 8, y + 22, label, 9, False, "lm", INK)
            x += 118
        else:
            bw = c.tw(label, 9) + 26
            primary = kind == "primary"
            c.rect(x, y + 10, x + bw, y + 34,
                   fill="#2f6f9f" if primary else "#eef2f6",
                   outline="#2f6f9f" if primary else "#b9c6d3", width=1, rx=3)
            c.text(x + bw / 2, y + 22, label, 9, primary, "mm", "white" if primary else INK)
            x += bw + 8
    return y + 44


def grid(c, x, y, widths, headers, rows, row_h=32, max_rows=None, cell_fmt=None):
    total = sum(widths)
    c.rect(x, y, x + total, y + 30, fill="#dde5ee", outline="#b9c6d3", width=1)
    cx = x
    for h, w in zip(headers, widths):
        c.text(cx + w / 2, y + 15, h, 9, True, "mm", BLUE)
        cx += w
    yy = y + 30
    for r, row in enumerate(rows if max_rows is None else rows[:max_rows]):
        c.rect(x, yy, x + total, yy + row_h, fill="white" if r % 2 == 0 else "#f7f9fb",
               outline="#e3e9ef", width=1)
        cx = x
        for i, (w, val) in enumerate(zip(widths, row)):
            color = INK
            if isinstance(val, tuple):
                val, color = val
            align = "lm" if i < 2 else "rm"
            cx_t = cx + 8 if align == "lm" else cx + w - 8
            c.text(cx_t, yy + row_h / 2, str(val), 9, False, align, color)
            cx += w
        yy += row_h
    return yy


# ------------------------------------------------------------------ журнал операций
def d13_operations():
    c = Canvas(1520, 930)
    main_frame(c, "ОбменПро — Главное окно — ОАО «ПКБ»",
               ["Курсы валют", "Клиенты", "Операции", "Отчёты", "Пользователи"], 2)
    toolbar(c, [("С:", "label"), ("01.11.2026", "date"), ("по:", "label"), ("29.11.2026", "date"),
                ("Все валюты", "combo"), ("Все типы", "combo"), ("Поиск по клиенту", "combo"),
                ("Показать аннулированные", "label"), ("Загрузить", "button"),
                ("Новая операция", "primary"), ("Аннулировать", "button"), ("Печать чека", "button")])

    widths = [140, 120, 190, 90, 70, 100, 90, 110, 110, 70, 150]
    headers = ["Номер", "Дата/время", "Клиент", "Тип", "Валюта", "Сумма", "Курс",
               "Сумма BYN", "Оператор", "Аннул.", "Комментарий"]
    rows = [
        ("ВО-2026-000142", "29.11.2026 14:32", "Иванов Иван Иванович", "Покупка", "USD", "1 200,00", "3,2195", "3 863,40", "operator1", "☐", "Плановый обмен"),
        ("ВО-2026-000141", "29.11.2026 14:18", "Петрова Мария Сергеевна", "Продажа", "EUR", "850,00", "3,7250", "3 166,25", "operator2", "☐", ""),
        ("ВО-2026-000140", "29.11.2026 13:55", "—", "Покупка", "RUB", "150 000,00", "0,0354", "5 310,00", "operator1", "☐", ""),
        ("ВО-2026-000139", "29.11.2026 13:41", "Сидоров Алексей Петрович", "Покупка", "USD", "500,00", "3,2195", "1 609,75", "operator3", "☐", ""),
        ("ВО-2026-000138", "29.11.2026 12:07", "Кузнецов Дмитрий Андреевич", "Продажа", "USD", "2 000,00", "3,3175", "6 635,00", "operator2", "☐", "Оплата обучения"),
        ("ВО-2026-000137", "29.11.2026 11:52", "Смирнова Елена Владимировна", "Покупка", "EUR", "300,00", "3,7250", "1 117,50", "operator1", ("☑", RED), ("Ошибка ввода суммы", RED)),
        ("ВО-2026-000136", "29.11.2026 10:35", "Попов Андрей Николаевич", "Продажа", "RUB", "300 000,00", "0,0366", "10 980,00", "operator3", "☐", ""),
        ("ВО-2026-000135", "28.11.2026 17:20", "—", "Покупка", "USD", "100,00", "3,2195", "321,95", "operator2", "☐", ""),
    ]
    grid(c, 34, 246, widths, headers, rows, row_h=34)
    c.save(p("ris_3_7_journal.png"))


# ------------------------------------------------------------------ отчёт
def d14_report():
    c = Canvas(1520, 930)
    main_frame(c, "ОбменПро — Главное окно — ОАО «ПКБ»",
               ["Курсы валют", "Клиенты", "Операции", "Отчёты", "Пользователи"], 3)
    toolbar(c, [("С:", "label"), ("01.11.2026", "date"), ("по:", "label"), ("29.11.2026", "date"),
                ("Все валюты", "combo"), ("Построить", "primary"),
                ("Экспорт в TXT", "button"), ("Экспорт в Excel", "button")])

    widths = [120, 260, 260, 200]
    headers = ["Валюта", "Сумма в валюте", "Сумма в BYN", "Количество операций"]
    rows = [("USD", "18 450,00", "59 328,15", "24"),
            ("EUR", "9 120,00", "33 972,00", "16"),
            ("RUB", "1 250 000,00", "44 250,00", "21")]
    yy = grid(c, 34, 246, widths, headers, rows, row_h=36)

    c.text(50, yy + 30, "Всего операций за период: 61", 12, True, "lm")

    # сводная панель
    c.rect(34, yy + 60, 700, yy + 200, fill="white", outline="#c9d4df", width=1)
    c.text(50, yy + 82, "Показатели периода", 11, True, "lm", BLUE)
    metrics = [("Объём операций, BYN", "137 550,15"),
               ("Покупка банком, BYN", "76 480,40"),
               ("Продажа банком, BYN", "61 069,75"),
               ("Доход от маржи (оценка), BYN", "2 063,25")]
    for i, (k, v) in enumerate(metrics):
        y2 = yy + 110 + i * 22
        c.text(50, y2, k, 9, False, "lm", GREY)
        c.text(714, y2, v, 9, i == 3, "rm", INK)

    c.rect(734, yy + 60, 1466, yy + 200, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(750, yy + 82, "Состав отчёта", 11, True, "lm", BLUE)
    notes = ["Отчёт формируется в разделе «Отчёты» и доступен только менеджеру.",
             "Аннулированные операции в расчёт не включаются.",
             "Экспорт в TXT и XLSX сохраняет шапку банка, период и подпись пользователя.",
             "Суммы группируются по коду валюты; валюта выбирается в фильтре."]
    for i, n in enumerate(notes):
        c.text(750, yy + 110 + i * 22, "– " + n, 9, False, "lm", INK)

    c.save(p("ris_3_8_report.png"))


# ------------------------------------------------------------------ пользователи
def d15_users():
    c = Canvas(1520, 800)
    main_frame(c, "ОбменПро — Главное окно — ОАО «ПКБ»",
               ["Курсы валют", "Клиенты", "Операции", "Отчёты", "Пользователи"], 4, h=770)
    toolbar(c, [("Обновить", "button"), ("Создать пользователя", "primary"),
                ("Активировать / деактивировать", "button")], y=190)

    widths = [60, 150, 380, 260, 140, 100]
    headers = ["ID", "Логин", "ФИО", "Роль", "Лимит BYN", "Активен"]
    rows = [("1", "admin", "Ромашко Виктор Петрович", "Менеджер обменного пункта", "—", "☑"),
            ("2", "operator1", "Ковалёва Елена Сергеевна", "Кассир-операционист", "10 000,00", "☑"),
            ("3", "operator2", "Петров Дмитрий Алексеевич", "Кассир-операционист", "5 000,00", "☑"),
            ("4", "operator3", "Сидорова Анна Николаевна", "Кассир-операционист", "50 000,00", "☑"),
            ("5", "operator4", "Мельник Игорь Васильевич", "Кассир-операционист", "15 000,00", ("☐", GREY))]
    grid(c, 34, 246, widths, headers, rows, row_h=36)
    c.save(p("ris_3_9_users.png"))


# ------------------------------------------------------------------ калькулятор
def d16_calculator():
    c = Canvas(1000, 700)
    c.rect(60, 40, 940, 660, fill="#f5f7fa", outline="#9aa9b8", width=2)
    c.rect(60, 40, 940, 74, fill="#e7edf3", outline="#9aa9b8", width=1)
    c.text(78, 57, "Калькулятор обмена валют", 10, False, "lm", "#3d4a57")
    c.text(918, 57, "—  □  ✕", 9, False, "rm", "#7b8894")

    c.rect(90, 96, 910, 250, fill="white", outline="#c9d4df", width=1)
    c.text(110, 122, "Курсы обменного пункта (обновляются автоматически)", 11, True, "lm", BLUE)
    widths = [90, 240, 140, 140, 130]
    headers = ["Код", "Валюта", "Покупка", "Продажа", "За"]
    rows = [("USD", "Доллар США", "3,2195", "3,3175", "1"),
            ("EUR", "Евро", "3,7250", "3,8370", "1"),
            ("RUB", "Российский рубль", "0,0354", "0,0366", "1")]
    grid(c, 110, 140, widths, headers, rows, row_h=30)

    c.text(110, 290, "Сумма:", 11, False, "lm")
    c.rect(190, 276, 420, 306, fill="white", outline="#aab7c4", width=1)
    c.text(200, 291, "1000", 11, False, "lm")
    c.rect(440, 276, 560, 306, fill="white", outline="#aab7c4", width=1)
    c.text(450, 291, "USD ▾", 11, False, "lm")
    c.rect(580, 276, 700, 306, fill="white", outline="#aab7c4", width=1)
    c.text(590, 291, "BYN ▾", 11, False, "lm")

    c.rect(110, 340, 890, 470, fill=BLUE_L, outline="#b9c6d3", width=1)
    c.text(130, 366, "Вы отдаёте:", 11, False, "lm", GREY)
    c.text(130, 400, "1 000,00 USD", 20, True, "lm", INK)
    c.text(130, 432, "Получаете (банк покупает валюту):", 10, False, "lm", GREY)
    c.text(130, 448, "3 219,50 BYN", 20, True, "lm", GREEN)

    c.text(110, 510, "Калькулятор доступен без авторизации и запрашивает публичные курсы", 10, False, "lm", GREY)
    c.text(110, 532, "по команде GetPublicRates, поэтому его можно использовать на табло", 10, False, "lm", GREY)
    c.text(110, 554, "обменного пункта, не открывая доступ к операциям.", 10, False, "lm", GREY)
    c.save(p("ris_3_10_calculator.png"))


if __name__ == "__main__":
    d13_operations()
    d14_report()
    d15_users()
    d16_calculator()
    print("part4 ok")
