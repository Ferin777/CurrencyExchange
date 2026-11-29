"""Рисунки 2.7-2.9: ER-диаграмма (нотация Чена), логическая схема БД, макет главного окна."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from diagram_kit import (Canvas, INK, BLUE, BLUE_L, GREEN, GREEN_L, GREY,
                         GREY_L, YELLOW_L, ORANGE, RED)

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "docs", "img")
os.makedirs(OUT, exist_ok=True)


def p(name):
    return os.path.join(OUT, name)


# =====================================================================
# Рисунок 2.7 — ER-диаграмма в нотации П. Чена (концептуальный уровень)
# =====================================================================
def d07_er_chen():
    c = Canvas(1500, 1030)

    def entity(cx, cy, label, w=200, h=64):
        c.rect(cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2, fill=BLUE_L, outline=BLUE, width=2)
        c.textblock(cx, cy, label.split("\n"), 13, True, 16)
        return (cx, cy, w, h)

    def attr(cx, cy, label, key=False, w=None):
        t = label.split("\n")
        tw = max(c.tw(s, 11) for s in t) + 30
        w = w or tw
        h = 34 if len(t) == 1 else 46
        c.ellipse(cx, cy, w, h, fill=YELLOW_L if not key else "#f6e3b4", outline=ORANGE, width=2)
        c.textblock(cx, cy, t, 11, False, 13)
        if key:
            for s in t:
                x1 = cx - c.tw(s, 11) / 2
                c.line((x1, cy + 7 if len(t) == 1 else cy + 19), (x1 + c.tw(s, 11), cy + 7 if len(t) == 1 else cy + 19), 1, ORANGE)

    def rel(cx, cy, label, w=150, h=70):
        c.polygon([(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2),
                   (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)],
                  fill=GREEN_L, outline=GREEN, width=2)
        c.textblock(cx, cy, label.split("\n"), 11, True, 14)

    def link(p1, p2, label=None, lpos=0.5, dash=False, color=INK, lx=0, ly=0):
        c.line(p1, p2, 1, color, dash=(5, 4) if dash else None)
        if label:
            x = p1[0] + (p2[0] - p1[0]) * lpos + lx
            y = p1[1] + (p2[1] - p1[1]) * lpos + ly
            c.text(x, y, label, 10, True, "mm", GREEN)

    # --- Роль и пользователь ---
    entity(180, 200, "РОЛЬ")
    attr(90, 90, "Код роли", key=True, w=120)
    attr(250, 90, "Наименование", w=150)
    rel(180, 316, "НАЗНАЧАЕТСЯ")
    entity(180, 440, "ПОЛЬЗОВАТЕЛЬ")
    attr(40, 360, "Логин", key=True, w=90)
    attr(60, 520, "Пароль\n(хеш и соль)", w=140)
    attr(105, 610, "ФИО", w=80)
    attr(230, 560, "Лимит\nоперации", w=110)
    attr(300, 470, "Признак\nактивности", w=130)
    link((180, 232), (180, 281), "1", 0.5, lx=14)
    link((180, 281), (180, 408), "N", 0.75, lx=14)
    for a in [(90, 107), (250, 107)]:
        c.line((90, 107), (135, 170), 1, ORANGE)
    c.line((250, 107), (225, 170), 1, ORANGE)
    c.line((48, 360), (128, 420), 1, ORANGE)
    c.line((75, 505), (120, 470), 1, ORANGE)
    c.line((110, 587), (140, 470), 1, ORANGE)
    c.line((225, 540), (210, 470), 1, ORANGE)
    c.line((292, 452), (250, 430), 1, ORANGE)

    # --- Валюта и курс ---
    entity(760, 170, "ВАЛЮТА")
    attr(660, 70, "Код валюты", key=True, w=120)
    attr(830, 70, "Наименование", w=150)
    attr(640, 160, "Символ", w=90)
    attr(880, 160, "Кратность\n(RatePer)", w=110)
    attr(905, 250, "Маржа\nпокупки/продажи", w=160)
    rel(760, 300, "ИМЕЕТ")
    entity(760, 430, "КУРС")
    attr(640, 330, "Курс НБРБ", w=110)
    attr(650, 480, "Курс\nпокупки", w=110)
    attr(880, 480, "Курс\nпродажи", w=110)
    attr(880, 350, "Дата и время\nобновления", w=150)
    link((760, 202), (760, 265), "1", 0.4, lx=14)
    link((760, 265), (760, 398), "1", 0.8, lx=14)
    for a in [(660, 87), (830, 87)]:
        c.line(a, (760, 138), 1, ORANGE)
    c.line((650, 160), (700, 155), 1, ORANGE)
    c.line((872, 160), (820, 155), 1, ORANGE)
    c.line((897, 250), (820, 222), 1, ORANGE)
    c.line((643, 330), (700, 200), 1, ORANGE)
    c.line((655, 462), (700, 448), 1, ORANGE)
    c.line((873, 462), (820, 448), 1, ORANGE)
    c.line((874, 350), (860, 300), 1, ORANGE)

    # --- Клиент ---
    entity(1320, 170, "КЛИЕНТ")
    attr(1230, 80, "Код клиента", key=True, w=130)
    attr(1400, 90, "ФИО", w=80)
    attr(1200, 250, "Паспорт", w=90)
    attr(1420, 250, "Телефон", w=90)
    attr(1300, 320, "E-mail", w=90)
    attr(1450, 330, "Признак\nактивности", w=120)
    for a in [(1230, 97), (1400, 107)]:
        c.line(a, (1320, 138), 1, ORANGE)
    c.line((1208, 250), (1280, 202), 1, ORANGE)
    c.line((1412, 250), (1360, 202), 1, ORANGE)
    c.line((1308, 308), (1315, 202), 1, ORANGE)
    c.line((1442, 316), (1345, 195), 1, ORANGE)

    # --- Операция (центр) ---
    entity(760, 690, "ВАЛЮТНО-ОБМЕННАЯ\nОПЕРАЦИЯ", w=250, h=80)
    rel(500, 620, "ОБСЛУЖИВАЕТ", w=170)
    rel(1030, 620, "ПРОВОДИТСЯ ПО", w=170)
    rel(1030, 810, "ОТНОСИТСЯ К", w=150)
    rel(500, 850, "ПРИНАДЛЕЖИТ", w=170)

    c.save(p("_tmp.png"))  # промежуточно, ниже перерисуем аккуратно


def d07_er_chen_full():
    """ER-диаграмма: 6 сущностей, 5 связей, ключевые атрибуты подчёркнуты."""
    c = Canvas(1560, 1160)

    def entity(cx, cy, label, w=210, h=70):
        c.rect(cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2, fill=BLUE_L, outline=BLUE, width=2)
        c.textblock(cx, cy, label.split("\n"), 13, True, 17)

    def attr(cx, cy, label, key=False):
        t = label.split("\n")
        tw = max(c.tw(s, 11) for s in t) + 34
        h = 34 if len(t) == 1 else 46
        c.ellipse(cx, cy, tw, h, fill="#f6e3b4" if key else YELLOW_L, outline=ORANGE, width=2)
        c.textblock(cx, cy, t, 11, False, 13)
        if key:
            for i, s in enumerate(t):
                w = c.tw(s, 11)
                yy = cy if len(t) == 1 else cy - 7 + i * 15
                c.line((cx - w / 2, yy + 8), (cx + w / 2, yy + 8), 1, ORANGE)
        return (cx, cy)

    def rel(cx, cy, label, w=170, h=62):
        c.polygon([(cx - w / 2, cy), (cx, cy - h / 2), (cx + w / 2, cy), (cx, cy + h / 2)],
                  fill=GREEN_L, outline=GREEN, width=2)
        c.textblock(cx, cy, label.split("\n"), 10, True, 13)

    def lk(x1, y1, x2, y2):
        c.line((x1, y1), (x2, y2), 1, "#c98a3c")

    def card(x, y, s):
        c.text(x, y, s, 11, True, "mm", GREEN)

    # ---------------- РОЛЬ ----------------
    entity(170, 120, "РОЛЬ")
    a1 = attr(95, 45, "Код роли", key=True)
    a2 = attr(280, 45, "Наименование")
    lk(110, 58, 140, 88); lk(268, 56, 226, 90)

    rel(170, 250, "НАЗНАЧАЕТСЯ", 170, 56)
    c.line((170, 155), (170, 222), 2, INK); card(190, 188, "1")
    c.line((170, 278), (170, 352), 2, INK); card(190, 332, "N")

    # ---------------- ПОЛЬЗОВАТЕЛЬ ----------------
    entity(170, 390, "ПОЛЬЗОВАТЕЛЬ")
    a3 = attr(55, 300, "Логин", key=True)
    a4 = attr(60, 470, "Пароль\n(хеш, соль)")
    a5 = attr(165, 520, "ФИО")
    a6 = attr(320, 470, "Лимит\nоперации")
    a7 = attr(300, 300, "Активен")
    lk(66, 316, 122, 358); lk(66, 452, 118, 415); lk(165, 497, 168, 425)
    lk(313, 452, 232, 405); lk(292, 312, 236, 356)

    # ---------------- ВАЛЮТА ----------------
    entity(660, 150, "ВАЛЮТА")
    b1 = attr(500, 60, "Код валюты", key=True)
    b2 = attr(700, 45, "Наименование")
    b3 = attr(850, 130, "Символ")
    b4 = attr(860, 225, "Кратность")
    b5 = attr(480, 165, "Маржа\nпокупки/продажи")
    lk(510, 76, 596, 118); lk(700, 62, 690, 116); lk(836, 138, 766, 140)
    lk(845, 218, 760, 180); lk(497, 168, 555, 158)

    rel(660, 280, "ИМЕЕТ", 150, 54)
    c.line((660, 185), (660, 253), 2, INK); card(680, 218, "1")
    c.line((660, 307), (660, 360), 2, INK); card(680, 340, "1")

    # ---------------- КУРС ----------------
    entity(660, 400, "КУРС")
    b6 = attr(500, 330, "Курс НБРБ")
    b7 = attr(505, 470, "Курс\nпокупки")
    b8 = attr(820, 470, "Курс\nпродажи")
    b9 = attr(830, 340, "Дата\nобновления")
    lk(512, 342, 592, 375); lk(516, 452, 600, 425); lk(806, 452, 720, 425)
    lk(816, 350, 760, 385)

    rel(660, 620, "ПО КУРСУ", 160, 58)
    c.line((660, 435), (660, 591), 2, INK); card(680, 560, "1")
    c.line((660, 649), (660, 808), 2, INK); card(680, 752, "N")

    # ---------------- КЛИЕНТ ----------------
    entity(1250, 170, "КЛИЕНТ")
    d1 = attr(1110, 70, "Код клиента", key=True)
    d2 = attr(1310, 50, "ФИО")
    d3 = attr(1450, 150, "Телефон")
    d4 = attr(1455, 250, "Паспорт")
    d5 = attr(1460, 350, "E-mail")
    d6 = attr(1430, 440, "Активен")
    lk(1120, 87, 1180, 138); lk(1310, 68, 1268, 134); lk(1436, 150, 1352, 152)
    lk(1441, 250, 1338, 196); lk(1446, 340, 1330, 200); lk(1416, 424, 1310, 205)

    # ---------------- ОПЕРАЦИЯ ----------------
    entity(690, 880, "ВАЛЮТНО-ОБМЕННАЯ\nОПЕРАЦИЯ", 270, 84)
    e1 = attr(400, 790, "Номер\nоперации", key=True)
    e2 = attr(390, 930, "Тип\n(покупка / продажа)")
    e3 = attr(470, 1050, "Сумма в\nвалюте")
    e4 = attr(660, 1075, "Курс")
    e5 = attr(850, 1050, "Сумма\nв BYN")
    e6 = attr(990, 930, "Дата и время")
    e7 = attr(1000, 800, "Признак\nаннулирования")
    e8 = attr(840, 740, "Комментарий")
    lk(455, 796, 560, 850); lk(440, 912, 570, 890); lk(490, 1030, 580, 915)
    lk(660, 1052, 665, 923); lk(830, 1030, 770, 918); lk(980, 920, 790, 905)
    lk(992, 810, 822, 868); lk(845, 762, 780, 842)

    # ---------------- связи ----------------
    rel(360, 650, "ВЫПОЛНЯЕТ", 170, 58)
    c.line((190, 437), (300, 622), 2, INK); card(228, 500, "1")
    c.line((420, 676), (545, 838), 2, INK); card(455, 762, "N")

    rel(1050, 640, "ОФОРМЛЯЕТ", 170, 58)
    c.line((1240, 205), (1075, 612), 2, INK); card(1182, 340, "1")
    c.line((1028, 668), (825, 838), 2, INK); card(900, 764, "N")

    # легенда
    c.line((40, 1105), (85, 1105), 1, "#c98a3c")
    c.ellipse(105, 1105, 26, 22, fill=YELLOW_L, outline=ORANGE, width=1)
    c.text(126, 1105, "— атрибут", 10, False, "lm")
    c.rect(230, 1092, 290, 1118, fill=BLUE_L, outline=BLUE, width=1)
    c.text(302, 1105, "— сущность", 10, False, "lm")
    c.polygon([(400, 1105), (430, 1092), (460, 1105), (430, 1118)], fill=GREEN_L, outline=GREEN, width=1)
    c.text(472, 1105, "— связь", 10, False, "lm")
    c.ellipse(560, 1105, 40, 22, fill="#f6e3b4", outline=ORANGE, width=1)
    c.line((548, 1116), (572, 1116), 1, ORANGE)
    c.text(592, 1105, "— первичный ключ (атрибут подчёркнут)", 10, False, "lm")
    c.text(940, 1105, "1 : N — вид связи (один ко многим)", 10, False, "lm", GREEN)

    c.save(p("ris_2_7_er_chen.png"))

# =====================================================================
# Рисунок 2.8 — Логическая схема БД (таблицы с типами)
# =====================================================================
def d08_logical_schema():
    c = Canvas(1560, 900)

    def table(x, y, w, name, rows, row_h=21):
        hh = 30
        total_h = hh + len(rows) * row_h + 8
        c.rect(x, y, x + w, y + total_h, fill="white", outline=BLUE, width=2)
        c.rect(x, y, x + w, y + hh, fill=BLUE, outline=BLUE, width=2)
        c.text(x + 12, y + hh / 2, name, 12, True, "lm", "white")
        for i, (col, typ, mark) in enumerate(rows):
            cy = y + hh + 6 + i * row_h + row_h / 2
            bold = "PK" in mark
            c.text(x + 14, cy, ("* " if bold else "• ") + col, 10, bold, "lm", INK)
            c.text(x + w - 12, cy, typ + (f"  {mark}" if mark else ""), 9, False, "rm",
                   GREEN if "PK" in mark else (BLUE if "FK" in mark else GREY))
            if i < len(rows) - 1:
                c.line((x + 6, y + hh + 6 + (i + 1) * row_h), (x + w - 6, y + hh + 6 + (i + 1) * row_h),
                       1, "#e8e8e8")
        return (x, y, x + w, y + total_h)

    ws = 380
    table(40, 60, ws, "Roles — роли", [
        ("Id", "int", "PK"), ("Name", "nvarchar(50)", "UQ"),
        ("DisplayName", "nvarchar(100)", ""), ("Description", "nvarchar(200)", "")])

    table(40, 290, ws, "Users — пользователи", [
        ("Id", "int", "PK"), ("Login", "nvarchar(50)", "UQ"),
        ("PasswordHash", "nvarchar(256)", ""), ("PasswordSalt", "nvarchar(256)", ""),
        ("FullName", "nvarchar(150)", ""), ("RoleId", "int", "FK"),
        ("IsActive", "bit", ""), ("CreatedAt", "datetime2", ""),
        ("OperationLimitByn", "decimal(18,2)", "")])

    table(560, 60, ws, "Currencies — валюты", [
        ("Id", "int", "PK"), ("Code", "nvarchar(3)", "UQ"),
        ("Name", "nvarchar(100)", ""), ("Symbol", "nvarchar(8)", ""),
        ("IsActive", "bit", ""), ("RatePer", "int", ""),
        ("BuyMarginPercent", "decimal(8,4)", ""), ("SellMarginPercent", "decimal(8,4)", "")])

    table(560, 360, ws, "ExchangeRates — курсы", [
        ("Id", "int", "PK"), ("CurrencyId", "int", "FK, UQ"),
        ("NbrbRate", "decimal(18,6)", ""), ("NbrbRateDate", "datetime2", ""),
        ("BuyRate", "decimal(18,4)", ""), ("SellRate", "decimal(18,4)", ""),
        ("BuyMargin", "decimal(5,4)", ""), ("SellMargin", "decimal(5,4)", ""),
        ("UpdatedAt", "datetime2", ""), ("UpdatedByUserId", "int", "FK")])

    table(1080, 60, ws, "Clients — клиенты", [
        ("Id", "int", "PK"), ("FullName", "nvarchar(200)", "IDX"),
        ("Passport", "nvarchar(30)", ""), ("Phone", "nvarchar(30)", ""),
        ("Email", "nvarchar(100)", ""), ("CreatedAt", "datetime2", ""),
        ("IsActive", "bit", "")])

    ops = table(1080, 340, ws, "Operations — валютно-обменные операции", [
        ("Id", "int", "PK"), ("ClientId", "int", "FK"),
        ("CurrencyId", "int", "FK"), ("Type", "int", ""),
        ("Amount", "decimal(18,4)", ""), ("Rate", "decimal(18,4)", ""),
        ("AmountByn", "decimal(18,4)", ""), ("UserId", "int", "FK"),
        ("CreatedAt", "datetime2", "IDX"), ("Comment", "nvarchar(500)", ""),
        ("IsVoided", "bit", "IDX"), ("VoidedAt", "datetime2", ""),
        ("VoidedByUserId", "int", "FK"), ("VoidReason", "nvarchar(500)", "")],
        row_h=20)

    # связи
    def arrow(x1, y1, x2, y2):
        c.arrow((x1, y1), (x2, y2), 2, BLUE, 9)
        c.text((x1 + x2) / 2 + 12, (y1 + y2) / 2, "", 9, False, "mm", GREEN)

    # Users.RoleId -> Roles
    c.line((230, 288), (230, 184), 2, BLUE)
    c.text(242, 232, "RoleId", 9, False, "lm", GREEN)

    # ExchangeRates.CurrencyId -> Currencies
    c.line((660, 358), (660, 268), 2, BLUE)
    c.text(672, 310, "CurrencyId", 9, False, "lm", GREEN)

    # Operations.ClientId -> Clients
    c.line((1270, 338), (1270, 268), 2, BLUE)
    c.text(1282, 300, "ClientId", 9, False, "lm", GREEN)

    # Operations.CurrencyId -> Currencies (обход справа сверху)
    c.line((1078, 406), (1010, 406), 2, BLUE)
    c.line((1010, 406), (1010, 300), 2, BLUE)
    c.line((1010, 300), (880, 300), 2, BLUE)
    c.arrow((880, 300), (880, 268), 2, BLUE)
    c.text(893, 290, "CurrencyId", 9, False, "lm", GREEN)

    # Operations.UserId -> Users (обход снизу)
    c.line((1078, 553), (1010, 553), 2, BLUE)
    c.line((1010, 553), (1010, 640), 2, BLUE)
    c.line((1010, 640), (300, 640), 2, BLUE)
    c.line((300, 640), (300, 519), 2, BLUE)
    c.arrow((300, 530), (300, 519), 2, BLUE)
    c.text(620, 652, "UserId", 9, False, "mm", GREEN)

    c.text(40, 700, "Всего: 6 таблиц, 52 столбца, 14 индексов (включая 3 уникальных ограничения).", 11, True, "lm", BLUE)
    c.text(40, 732, "Стрелка направлена от внешнего ключа к первичному ключу (связь 1 : N).", 11, False, "lm", GREY)
    c.text(40, 760, "PK — первичный ключ; UQ — уникальный индекс; FK — внешний ключ; IDX — неуникальный индекс.", 11, False, "lm", GREY)
    c.text(40, 736, "Поля UpdatedByUserId и VoidedByUserId также ссылаются на Users (ON DELETE SET NULL).", 10, False, "lm", GREY)
    c.text(40, 796, "Денормализация: в Operations сохранены снимки Rate и AmountByn — они не меняются", 11, False, "lm", RED)
    c.text(40, 818, "при последующем изменении курса, поэтому история операций остаётся достоверной.", 11, False, "lm", RED)

    c.save(p("ris_2_8_log_schema.png"))

# =====================================================================
# Рисунок 2.13 — Макет главного окна (выполнен по коду MainForm)
# =====================================================================
def d09_main_window():
    c = Canvas(1500, 900)
    # окно
    c.rect(20, 20, 1480, 880, fill="#f4f6f9", outline="#8ea3b8", width=2)
    c.rect(20, 20, 1480, 56, fill="#e8edf3", outline="#8ea3b8", width=1)
    c.text(40, 38, "ОбменПро — Главное окно — ОАО «ПКБ»", 11, False, "lm", GREY)
    c.text(1440, 38, "—  □  ✕", 12, False, "rm", GREY)

    # шапка банка (Color 0,63,110)
    c.rect(20, 56, 1480, 112, fill="#003f6e", outline="#003f6e", width=1)
    c.text(40, 84, "ОАО «Полесский коммерческий банк»  ·  ОбменПро — автоматизированная система валютно-обменных операций",
           10, True, "lm", "white")
    c.text(1440, 84, "v1.0.0", 9, False, "rm", "#bcd3e8")

    # меню
    c.rect(20, 112, 1480, 140, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(44, 126, "Файл", 10, False, "lm")
    c.text(104, 126, "Справка", 10, False, "lm")

    # вкладки
    tabs = ["Курсы валют", "Клиенты", "Операции", "Отчёты", "Пользователи"]
    x = 34
    for i, t in enumerate(tabs):
        w = c.tw(t, 10) + 34
        active = i == 0
        c.rect(x, 148, x + w, 178, fill="white" if active else "#e4e9ef", outline="#c9d4df", width=1)
        c.text(x + w / 2, 163, t, 10, active, "mm", INK if active else GREY)
        x += w + 2

    # панель инструментов вкладки
    c.rect(34, 190, 1466, 232, fill="white", outline="#dde3ea", width=1)
    for i, (t, w) in enumerate([("Обновить", 100), ("Изменить курс", 130), ("Пересчитать из НБРБ", 170)]):
        bx = 44 + sum(ww + 10 for _, ww in [("", 100), ("", 130)][:i])
        c.rect(bx, 198, bx + w, 224, fill="#eef2f6", outline="#b9c6d3", width=1, rx=3)
        c.text(bx + w / 2, 211, t, 9, False, "mm")

    # таблица курсов
    cols = [("Код", 70), ("Валюта", 260), ("Покупка", 130), ("Продажа", 130),
            ("НБРБ (за 1)", 130), ("За", 60), ("Дата НБРБ", 120), ("Обновлён", 160), ("Авто", 60), ("Кем", 120)]
    x = 44
    c.rect(44, 300, 1456, 330, fill="#dde5ee", outline="#b9c6d3", width=1)
    for (t, w) in cols:
        c.text(x + 8, 315, t, 9, True, "lm", BLUE)
        x += w
    rows = [("USD", "Доллар США", "3,2195", "3,3175", "3,268500", "1", "29.11.2026", "29.11.2026 13:00", "☑", "—"),
            ("EUR", "Евро", "3,7250", "3,8370", "3,781000", "1", "29.11.2026", "29.11.2026 13:00", "☑", "—"),
            ("RUB", "Российский рубль", "3,5400", "3,6600", "3,600000", "100", "29.11.2026", "28.11.2026 09:14", "☐", "admin")]
    for r, row in enumerate(rows):
        yy = 330 + r * 34
        c.rect(44, yy, 1456, yy + 34, fill="white" if r % 2 == 0 else "#f7f9fb", outline="#e3e9ef", width=1)
        x = 44
        for (t, w), val in zip(cols, row):
            c.text(x + 8, yy + 17, val, 9, r == 0 and False, "lm", INK if val != "☑" else GREEN)
            x += w

    # статус-бар
    c.rect(20, 830, 1480, 880, fill="#eaf0f5", outline="#c9d4df", width=1)
    c.text(40, 855, "ОАО «ПКБ»", 9, True, "lm", BLUE)
    c.text(110, 855, "|", 9, False, "lm", GREY)
    c.text(124, 855, "Ромашко Виктор Петрович (Менеджер обменного пункта)", 9, False, "lm")
    c.text(1430, 855, "Выйти", 9, False, "rm", BLUE)

    c.text(60, 250, "Панель действий", 9, False, "lm", GREY)
    c.text(60, 288, "Таблица курсов: покупка и продажа показаны за 1 единицу (для RUB — за 100)", 8, False, "lm", GREY)
    c.text(40, 400, "", 1, False)
    c.save(p("ris_2_13_main_window.png"))


if __name__ == "__main__":
    d07_er_chen_full()
    d08_logical_schema()
    d09_main_window()
    print("part2 ok")
