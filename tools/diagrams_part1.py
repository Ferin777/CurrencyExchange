"""Диаграммы 1-6 пояснительной записки."""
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
# Рисунок 2.1 — Контекстная диаграмма IDEF0 (A-0)
# =====================================================================
def d01_context():
    c = Canvas(1440, 760)
    cx1, cy1, cx2, cy2 = 590, 300, 850, 470

    c.text(720, 28, "Правила НБРБ и законодательство РБ", 15, True, "mm", BLUE)
    c.text(720, 48, "(порядок проведения валютно-обменных операций)", 12, False, "mm", GREY)

    c.text(720, 700, "Механизмы (исполнители): кассир-операционист, менеджер обменного", 12, False, "mm", GREY)
    c.text(720, 720, "пункта, сервер приложений и СУБД SQL Server", 12, False, "mm", GREY)

    # управление
    c.arrow((600, 80), (600, cy1 - 2), 2, BLUE)
    c.text(586, 190, "Курсовая политика банка,", 12, False, "rm", BLUE)
    c.text(586, 208, "маржа покупки и продажи", 12, False, "rm", BLUE)
    c.arrow((660, 80), (660, cy1 - 2), 2, BLUE)

    # механизмы
    c.arrow((640, 620), (640, cy2 + 2), 2, BLUE)
    c.arrow((790, 620), (790, cy2 + 2), 2, BLUE)
    c.text(648, 600, "Кассир и менеджер", 12, False, "rm", BLUE)
    c.text(798, 600, "Сервер и СУБД", 12, False, "lm", BLUE)

    # входы
    inputs = [("Заявка клиента\nна обмен валюты", 340),
              ("Документы клиента\n(паспорт, данные)", 400),
              ("Сведения о валюте,\nсумме и типе операции", 445)]
    for txt, y in inputs:
        c.arrow((430, y), (cx1 - 2, y), 2, INK)
        c.textblock(200, y, txt.split("\n"), 12, False, 17)

    # выходы
    outputs = [("Выданная или принятая\nвалюта, сумма в BYN", 340),
               ("Кассовый чек\n(квитанция операции)", 400),
               ("Отчёты, сводки\nи экспорт в Excel", 445)]
    for txt, y in outputs:
        c.arrow((cx2 + 2, y), (1000, y), 2, INK)
        c.textblock(1130, y, txt.split("\n"), 12, False, 17)

    c.rect(cx1, cy1, cx2, cy2, fill="#eaf1f8", outline=BLUE, width=3)
    c.textblock(720, 365, ["Сетевая программная", "система управления", "валютно-обменными", "операциями банка"], 17, True, 23)
    c.text(720, 442, "A0", 12, False, "mm", GREY)

    c.text(200, 120, "Входы", 14, True, "mm", BLUE)
    c.text(1130, 120, "Выходы", 14, True, "mm", BLUE)
    c.text(320, 46, "Управление", 14, True, "mm", BLUE)
    c.text(1140, 660, "Механизмы", 14, True, "mm", BLUE)
    c.save(p("ris_2_1_kontekst.png"))


# =====================================================================
# Рисунок 2.2 — Диаграмма вариантов использования
# =====================================================================
def actor(c, x, y, label, size=12):
    c.circle(x, y - 26, 10, fill="white", outline=BLUE, width=2)
    c.line((x, y - 16), (x, y + 8), 2, BLUE)
    c.line((x - 16, y - 6), (x + 16, y - 6), 2, BLUE)
    c.line((x, y + 8), (x - 13, y + 30), 2, BLUE)
    c.line((x, y + 8), (x + 13, y + 30), 2, BLUE)
    for line in label.split("\n"):
        c.text(x, y + 42 + label.split("\n").index(line) * 15, line, size, True, "mm", BLUE)
    return (x, y)


def d02_usecase():
    c = Canvas(1400, 780)
    c.rect(360, 40, 1360, 750, fill="#fbfcfe", outline=BLUE, width=2, rx=10)
    c.text(860, 64, "Система управления валютно-обменными операциями", 16, True, "mm", BLUE)

    left = [("Войти в систему", 130, 200),
            ("Просмотреть курсы валют", 196, 230),
            ("Рассчитать сумму обмена\n(калькулятор)", 268, 240),
            ("Найти или создать клиента", 348, 240),
            ("Оформить валютно-обменную\nоперацию", 432, 270),
            ("Напечатать кассовый чек", 520, 230),
            ("Просмотреть журнал\nопераций", 604, 230)]
    right = [("Изменить курс вручную", 208, 220),
             ("Пересчитать курсы из НБРБ", 285, 235),
             ("Аннулировать операцию", 362, 215),
             ("Сформировать и экспортировать\nотчёт", 448, 260),
             ("Управлять пользователями\nи лимитами", 540, 240)]

    boxes = {}
    for label, y, w in left:
        h = 34 if "\n" not in label else 46
        c.rect(600 - w / 2, y - h / 2, 600 + w / 2, y + h / 2, fill=BLUE_L, outline=BLUE, width=2, rx=12)
        c.textblock(600, y, label.split("\n"), 12, False, 15)
        boxes[label] = (600, y, w, h)
    for label, y, w in right:
        h = 34 if "\n" not in label else 46
        c.rect(1100 - w / 2, y - h / 2, 1100 + w / 2, y + h / 2, fill=BLUE_L, outline=BLUE, width=2, rx=12)
        c.textblock(1100, y, label.split("\n"), 12, False, 15)
        boxes[label] = (1100, y, w, h)

    actor(c, 120, 300, "Кассир-\nоперационист")
    actor(c, 120, 560, "Менеджер\nобменного пункта")

    for label, y, w in left:
        x, y2, w2, h2 = boxes[label]
        c.line((145, 300), (x - w2 / 2, y2), 1, "#c7ccd1")
    for label in ["Войти в систему", "Просмотреть курсы валют", "Изменить курс вручную",
                  "Пересчитать курсы из НБРБ", "Аннулировать операцию",
                  "Сформировать и экспортировать\nотчёт", "Управлять пользователями\nи лимитами"]:
        x, y2, w2, h2 = boxes[label]
        c.line((145, 560), (x - w2 / 2, y2), 1, "#c7ccd1")

    def include(src_label, dst_label, side_x, text_y, tx):
        x1, y1, w1, h1 = boxes[src_label]
        x2, y2, w2, h2 = boxes[dst_label]
        pts = [(x1 - w1 / 2, y1), (side_x, y1), (side_x, y2), (x2 - w2 / 2 - 2, y2)]
        for a, b in zip(pts[:-2], pts[1:-1]):
            c.line(a, b, 1, ORANGE, dash=(5, 4))
        c.arrow(pts[-2], pts[-1], 1, ORANGE, 8, dash=(5, 4))
        c.text(tx, text_y, "«include»", 9, False, "rm", ORANGE)

    include("Оформить валютно-обменную\nоперацию", "Найти или создать клиента", 440, 388, 434)
    include("Оформить валютно-обменную\nоперацию", "Просмотреть курсы валют", 480, 262, 474)
    include("Напечатать кассовый чек", "Оформить валютно-обменную\nоперацию", 790, 474, 784)

    c.save(p("ris_2_2_precedents.png"))

# ====================================================================
# Рисунок 2.3 — Диаграмма деятельности: оформление ВОО
# =====================================================================
def box(c, cx, cy, w, h, lines, size=12, fill=BLUE_L, outline=BLUE, bold=False):
    c.rect(cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2, fill=fill, outline=outline, width=2, rx=8)
    c.textblock(cx, cy, lines if isinstance(lines, list) else [lines], size, bold, size * 1.3)
    return (cx, cy, w, h)


def d03_activity():
    c = Canvas(1160, 1160)
    x = 430
    c.ellipse(x, 45, 130, 40, fill=BLUE_L, outline=BLUE, width=2)
    c.text(x, 45, "Начало", 12, False)

    box(c, x, 120, 420, 46, ["Кассир выбирает клиента из реестра", "или создаёт нового"])
    c.arrow((x, 65), (x, 97), 2)

    box(c, x, 200, 420, 46, ["Выбор валюты (USD / EUR / RUB)", "и типа операции (покупка / продажа)"])
    c.arrow((x, 143), (x, 177), 2)

    box(c, x, 278, 420, 46, ["Ввод суммы в валюте"])
    c.arrow((x, 223), (x, 255), 2)

    box(c, x, 356, 420, 46, ["Расчёт: курс × сумма = сумма в BYN", "предварительный просмотр в форме"])
    c.arrow((x, 301), (x, 333), 2)

    c.diamond(x, 448, 300, 100, "Сумма > 0\nи клиент активен?")
    c.arrow((x, 379), (x, 398), 2)

    box(c, 950, 448, 300, 60, ["Отказ: сообщение", "«Сумма должна быть", "положительной»"], fill="#fbeaea", outline=RED)
    c.arrow((x + 150, 448), (800, 448), 2, RED)
    c.text(775, 432, "нет", 11, False, "mm", RED)
    c.arrow((950, 478), (950, 560), 2, RED)
    c.text(965, 520, "возврат\nк вводу", 10, False, "lm", RED)

    c.diamond(x, 560, 320, 104, "Сумма в BYN\nне превышает лимит\nкассира?")
    c.arrow((x, 498), (x, 508), 2)
    c.text(x + 12, 505, "да", 11, False, "lm", GREEN)

    box(c, 950, 560, 300, 72, ["Отказ: «Превышен лимит", "операции. Обратитесь", "к менеджеру»"], fill="#fbeaea", outline=RED)
    c.arrow((x + 160, 560), (800, 560), 2, RED)
    c.text(778, 544, "нет", 11, False, "mm", RED)

    box(c, x, 668, 420, 46, ["Фиксация курса и суммы,", "создание записи операции"])
    c.arrow((x, 612), (x, 645), 2)
    c.text(x + 12, 630, "да", 11, False, "lm", GREEN)

    box(c, x, 748, 420, 46, ["Сохранение в БД, номер ВО-ГГГГ-NNNNNN"])
    c.arrow((x, 691), (x, 725), 2)

    c.diamond(x, 840, 300, 100, "Печать\nкассового чека?")
    c.arrow((x, 771), (x, 790), 2)

    box(c, 950, 840, 300, 46, ["Формирование чека,", "предпросмотр и печать"], fill=GREEN_L, outline=GREEN)
    c.arrow((x + 150, 840), (800, 840), 2, GREEN)
    c.text(775, 824, "да", 11, False, "mm", GREEN)

    box(c, x, 940, 320, 46, ["Обновление журнала операций"])
    c.arrow((x, 890), (x, 917), 2)
    c.arrow((950, 863), (950, 900), 2, GREEN)
    c.line((950, 900), (x, 900), 2, GREEN)
    c.arrow((x, 900), (x, 917), 2, GREEN)
    c.text(760, 884, "нет", 11, False, "mm", INK)

    c.ellipse(x, 1050, 130, 40, fill=BLUE_L, outline=BLUE, width=2)
    c.text(x, 1050, "Конец", 12, False)
    c.arrow((x, 963), (x, 1030), 2)

    c.save(p("ris_2_3_deyatelnost.png"))


# =====================================================================
# Рисунок 2.4 — Диаграмма последовательности
# =====================================================================
def d04_sequence():
    c = Canvas(1620, 1240)
    parts = [("Кассир", 80, "actor"),
             ("CreateOperation\nForm", 250, "obj"),
             ("ApiClient", 450, "obj"),
             ("TcpServer /\nClientSession", 660, "obj"),
             ("Command\nDispatcher", 870, "obj"),
             ("Operation\nService", 1060, "obj"),
             ("Session\nManager", 1240, "obj"),
             ("SQL Server", 1480, "db")]
    top = 120
    bottom = 1180
    for label, x, kind in parts:
        if kind == "actor":
            c.circle(x, top - 38, 10, fill="white", outline=BLUE, width=2)
            c.line((x, top - 28), (x, top - 4), 2, BLUE)
            c.line((x - 16, top - 18), (x + 16, top - 18), 2, BLUE)
            c.line((x, top - 4), (x - 13, top + 16), 2, BLUE)
            c.line((x, top - 4), (x + 13, top + 16), 2, BLUE)
            c.line((x, top + 22), (x, bottom), 1, GREY, dash=(6, 5))
        else:
            c.rect(x - 78, top - 46, x + 78, top, fill=BLUE_L if kind == "obj" else GREY_L,
                   outline=BLUE, width=2, rx=4)
            c.textblock(x, top - 23, label.split("\n"), 11, True, 14)
            c.line((x, top), (x, bottom), 1, GREY, dash=(6, 5))

    def msg(y, x1, x2, text, dash=False, color=INK, size=10):
        if text:
            c.arrow((x1, y), (x2, y), 2, color, 9, dash=(5, 4) if dash else None)
            c.text((x1 + x2) / 2, y - 12, text, size, False, "mm", color)
        return y

    y = 190
    msg(y, 80, 250, "валюту, тип и сумму"); y += 40
    c.rect(250, y - 10, 258, y + 8, fill="#f4f7fa", outline=GREY, width=1)
    c.text(266, y - 2, "UpdatePreview(): курс × сумма", 9, False, "lm", GREY)
    c.arrow((256, y + 8), (256, y + 26), 1, GREY, 7)
    y += 46
    msg(y, 250, 80, "курс и сумма BYN", dash=True, color=GREEN); y += 38
    msg(y, 80, 250, "«Выполнить»"); y += 38
    msg(y, 250, 450, "SendAsync(CreateOperation)"); y += 38
    msg(y, 450, 660, "RequestEnvelope{token, payload}"); y += 42

    frame_top = y - 30
    msg(y, 660, 1240, "Get(token)"); y += 38
    msg(y, 1240, 660, "Session(роль, лимит)", dash=True, color=GREEN); y += 40
    msg(y, 660, 870, "DispatchAsync(request, session)"); y += 40
    msg(y, 870, 1060, "CreateAsync(request, user)"); y += 38
    msg(y, 1060, 1480, "SELECT ExchangeRates", dash=True); y += 38
    msg(y, 1480, 1060, "курс покупки / продажи", dash=True, color=GREEN); y += 38
    c.text(1060, y, "appliedRate = BuyRate | SellRate", 10, False, "mm", BLUE); y += 24
    c.text(1060, y, "amountByn = round(amount × rate, 2)", 10, False, "mm", BLUE); y += 24
    c.text(1060, y, "проверка лимита OperationLimitByn", 10, False, "mm", BLUE); y += 34
    msg(y, 1060, 1480, "INSERT Operations", color=RED); y += 38
    msg(y, 1480, 1060, "Id операции", dash=True, color=GREEN); y += 38
    msg(y, 1060, 870, "OperationDto ВО-2026-000042", dash=True, color=GREEN, size=9); y += 36
    msg(y, 870, 660, "ResponseEnvelope{success: true}", dash=True, color=GREEN, size=9); y += 36
    msg(y, 660, 450, "JSON по TCP", dash=True, color=GREEN); y += 36
    msg(y, 450, 250, "CreateOperationResponse", dash=True, color=GREEN); y += 38
    msg(y, 250, 80, "предложение печати чека", dash=True, color=GREEN); y += 34

    c.line((600, y + 4), (1560, y + 4), 1, ORANGE, dash=(6, 4))
    c.text(612, y + 20, "[иначе: лимит превышен, сессия истекла или нет прав]", 10, False, "lm", RED)
    y += 50
    msg(y, 1060, 870, "DomainException(LIMIT_EXCEEDED)", dash=True, color=RED, size=9); y += 36
    msg(y, 870, 660, "ResponseEnvelope{success: false}", dash=True, color=RED, size=9); y += 36
    msg(y, 660, 450, "JSON по TCP", dash=True, color=RED); y += 36
    msg(y, 450, 250, "throw ApiException", dash=True, color=RED); y += 36
    msg(y, 250, 80, "сообщение об ошибке", dash=True, color=RED); y += 30

    c.rect(600, frame_top, 1560, y + 12, fill=None, outline=ORANGE, width=2, rx=4)
    c.polygon([(600, frame_top), (686, frame_top), (674, frame_top + 24), (600, frame_top + 24)],
              fill=YELLOW_L, outline=ORANGE, width=1)
    c.text(636, frame_top + 12, "alt", 11, True, "mm", ORANGE)

    c.save(p("ris_2_4_posledovatelnost.png"))

# ====================================================================
# Рисунок 2.5 — Диаграмма компонентов
# =====================================================================
def component(c, cx, cy, w, h, title, lines=None, fill=BLUE_L):
    c.rect(cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2, fill=fill, outline=BLUE, width=2, rx=4)
    c.rect(cx - w / 2 + 10, cy - h / 2 - 8, cx - w / 2 + 34, cy - h / 2 + 6, fill="white", outline=BLUE, width=1)
    c.text(cx, cy - 4 if lines else cy, title, 12, True, "mm")
    if lines:
        c.textblock(cx, cy + 14, lines, 9, False, 12, GREY)


def d05_components():
    c = Canvas(1500, 1230)

    def band(y1, y2, title):
        c.rect(24, y1, 1476, y2, fill="#fbfcfe", outline=GREY, width=2, rx=8)
        c.text(40, y1 + 20, title, 13, True, "lm", GREY)

    band(24, 230, "Клиентское приложение (CurrencyExchange.Client, WinForms, .NET 8)")
    band(252, 464, "Общий модуль (CurrencyExchange.Shared, .NET 8)")
    band(486, 930, "Сервер приложений (CurrencyExchange.Server, .NET 8)")
    band(952, 1206, "Слой данных (CurrencyExchange.Data) и хранилище")
    c.rect(24, 24, 1476, 1206, fill=None, outline=BLUE, width=1, rx=10)

    yA, yB, yC, yC2, yD = 138, 366, 588, 790, 1105
    xs = [130, 330, 530, 730, 930, 1130, 1350]

    component(c, xs[0], yA, 175, 58, "LoginForm", ["вход, адрес сервера"])
    component(c, xs[1], yA, 175, 58, "MainForm", ["вкладки по роли"])
    component(c, xs[2], yA, 175, 58, "RatesTab", ["курсы и НБРБ"])
    component(c, xs[3], yA, 175, 58, "ClientsTab", ["реестр клиентов"])
    component(c, xs[4], yA, 175, 58, "OperationsTab", ["журнал и чеки"])
    component(c, xs[5], yA, 175, 58, "ReportsTab / UsersTab", ["отчёты, пользователи"])
    component(c, xs[6], yA, 190, 66, "ApiClient", ["TCP-сокет, токен сеанса,", "SemaphoreSlim"], fill=GREEN_L)

    component(c, 250, yB, 240, 66, "DTO / Requests / Responses", ["контракты 21 команды"])
    component(c, 520, yB, 200, 66, "CommandNames", ["имена команд"])
    component(c, 790, yB, 220, 66, "FrameProtocol", ["4-байтовый префикс, JSON"])
    component(c, 1060, yB, 220, 66, "JsonDefaults", ["camelCase, enum строками"])
    component(c, 1330, yB, 220, 66, "PasswordHasher", ["PBKDF2, SHA-256, 100 000"])

    component(c, 160, yC, 210, 66, "TcpServer", ["TcpListener 0.0.0.0:5555"])
    component(c, 400, yC, 210, 66, "ClientSession", ["Task на соединение"])
    component(c, 880, yC, 230, 66, "CommandDispatcher", ["маршрутизация команд"])
    component(c, 1160, yC, 250, 76, "Сервисы предметной области", ["Auth, Rate, Client, Operation,", "User, Report"], fill=GREEN_L)
    component(c, 400, yC2, 210, 62, "SessionManager", ["сеансы, TTL 8 часов"])
    component(c, 1050, yC2, 230, 62, "RateUpdateBackgroundService", ["таймер 6 часов"], fill=YELLOW_L)
    component(c, 1330, yC2, 230, 62, "NbrbRateService", ["api.nbrb.by, HTTPS"], fill=YELLOW_L)

    component(c, 150, yD, 210, 70, "DbSeeder", ["роли, валюты, клиенты"])
    component(c, 430, yD, 210, 70, "AppDbContext", ["EF Core 8, миграции"])
    component(c, 720, yD, 250, 90, "Сущности (6 таблиц)", ["Role, User, Currency,", "ExchangeRate, Client, Operation"])
    component(c, 1010, yD, 190, 80, "СУБД", ["SQL Server Express"], fill=GREY_L)
    component(c, 1290, yD, 250, 96, "База данных CurrencyExchangeDb", ["6 таблиц, 14 индексов,", "3 уникальных ограничения"], fill=GREY_L)

    # клиент -> общий модуль
    c.arrow((1350, yA + 33), (1350, 296), 2, BLUE)
    c.text(1362, 266, "JSON", 9, False, "lm", GREY)
    c.line((1350, 296), (250, 296), 2, BLUE)
    c.arrow((250, 296), (250, yB - 33), 2, BLUE)
    c.line((1350, 296), (1330, 296), 2, BLUE)
    c.arrow((1330, 296), (1330, yB - 33), 2, BLUE)

    # общий модуль -> сервер
    c.arrow((790, yB + 33), (790, 484), 2, BLUE)
    c.line((790, 484), (880, 484), 2, BLUE)
    c.arrow((880, 484), (880, yC - 33), 2, BLUE)
    c.text(800, 476, "конверты и кадры", 9, False, "lm", BLUE)
    c.arrow((1330, yB + 33), (1330, 500), 2, BLUE)
    c.line((1330, 500), (1160, 500), 2, BLUE)
    c.arrow((1160, 500), (1160, yC - 38), 2, BLUE)

    # внутри сервера
    c.arrow((265, yC), (295, yC), 2, BLUE)
    c.arrow((400, yC + 33), (400, yC2 - 31), 2, BLUE)
    c.arrow((505, yC), (765, yC), 2, BLUE)
    c.arrow((995, yC), (1035, yC), 2, BLUE)
    c.arrow((1120, yC + 38), (1080, 690), 2, ORANGE)
    c.line((1080, 690), (1050, 690), 2, ORANGE)
    c.arrow((1050, 690), (1050, yC2 - 31), 2, ORANGE)
    c.arrow((1230, yC + 38), (1290, 690), 2, ORANGE)
    c.line((1290, 690), (1330, 690), 2, ORANGE)
    c.arrow((1330, 690), (1330, yC2 - 31), 2, ORANGE)
    c.arrow((1165, yC2), (1215, yC2), 2, ORANGE)

    # слой данных
    c.arrow((255, yD), (325, yD), 2, BLUE)
    c.arrow((535, yD), (595, yD), 2, BLUE)
    c.arrow((845, yD), (915, yD), 2, GREEN)
    c.text(880, yD - 14, "TDS :1433", 9, False, "mm", GREEN)
    c.arrow((1105, yD), (1165, yD), 2, GREEN)
    c.arrow((430, 1038), (430, 970), 2, BLUE)
    c.text(442, 1006, "EF Core", 10, False, "lm", BLUE)

    c.save(p("ris_2_5_komponenty.png"))

# =====================================================================
# Рисунок 2.6 — Диаграмма развёртывания
# =====================================================================
def node3d(c, x1, y1, x2, y2, title, sub=None):
    c.polygon([(x1, y1), (x1 + 22, y1 - 18), (x2 + 22, y1 - 18), (x2, y1), (x1, y1)],
              fill=BLUE_L, outline=BLUE, width=2)
    c.polygon([(x2, y1), (x2 + 22, y1 - 18), (x2 + 22, y2 - 18), (x2, y2)],
              fill="#d6e3f0", outline=BLUE, width=2)
    c.rect(x1, y1, x2, y2, fill="#eef4fa", outline=BLUE, width=2)
    c.text(x1 + 12, y1 + 16, title, 13, True, "lm")
    if sub:
        c.textblock(x1 + 12, y1 + 40, sub, 9, False, 12, GREY, align="left")


def d06_deployment():
    c = Canvas(1560, 880)

    node3d(c, 40, 120, 470, 320, "Рабочая станция кассира",
           ["ОС Windows 10/11", "CurrencyExchange.Client.exe", ".NET 8 Desktop Runtime", "без строки подключения к БД"])
    node3d(c, 40, 470, 470, 700, "Рабочая станция менеджера",
           ["ОС Windows 10/11", "CurrencyExchange.Client.exe", ".NET 8 Desktop Runtime", "роль Administrator"])
    node3d(c, 640, 200, 1080, 470, "Сервер приложений",
           ["Windows Server 2019 / Windows 10+", "CurrencyExchange.Server.exe", ".NET 8 Runtime", "TCP 5555 (0.0.0.0)"])
    node3d(c, 1150, 620, 1500, 800, "Сервер БД",
           ["SQL Server Express", "CurrencyExchangeDb", "TCP 1433"])
    node3d(c, 1150, 150, 1500, 330, "Внешний сервис",
           ["api.nbrb.by", "HTTPS 443", "официальные курсы"])

    c.arrow((470, 220), (640, 280), 2, BLUE)
    c.text(560, 232, "TCP :5555", 11, True, "mm", BLUE)
    c.text(560, 268, "JSON, 4-байтовый префикс", 9, False, "mm", GREY)
    c.arrow((470, 585), (640, 400), 2, BLUE)
    c.text(548, 510, "TCP :5555", 11, True, "mm", BLUE)

    c.arrow((1080, 335), (1150, 240), 2, ORANGE)
    c.text(1118, 270, "HTTPS", 10, False, "mm", ORANGE)
    c.arrow((1080, 420), (1150, 700), 2, GREEN)
    c.text(1130, 580, "TDS :1433", 11, True, "mm", GREEN)

    c.text(780, 760, "Сервер приложений — единственная точка доступа к данным.", 11, False, "mm", GREY)
    c.text(780, 782, "Клиентские рабочие места не содержат СУБД и не знают пароль базы.", 11, False, "mm", GREY)
    c.save(p("ris_2_6_razvertyvanie.png"))


if __name__ == "__main__":
    d01_context()
    d02_usecase()
    d03_activity()
    d04_sequence()
    d05_components()
    d06_deployment()
    print("part1 ok")
