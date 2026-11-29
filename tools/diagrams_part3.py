"""Рисунки 2.9-2.11: физическая схема, окна приложения, кассовый чек."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from diagram_kit import (Canvas, INK, BLUE, BLUE_L, GREEN, GREEN_L, GREY,
                         GREY_L, YELLOW_L, ORANGE, RED)

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "docs", "img")
os.makedirs(OUT, exist_ok=True)
MENLO = "/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf"


def p(name):
    return os.path.join(OUT, name)


# ---------------------------------------------------------------- физическая схема
def d09_physical():
    c = Canvas(1560, 940)

    def tbl(x, y, w, title, rows, row_h=20):
        hh = 28
        h = hh + 6 + len(rows) * row_h
        c.rect(x, y, x + w, y + h, fill="white", outline=BLUE, width=2)
        c.rect(x, y, x + w, y + hh, fill="#003f6e", outline="#003f6e", width=1)
        c.text(x + 10, y + hh / 2, title, 11, True, "lm", "white")
        for i, (col, typ) in enumerate(rows):
            yy = y + hh + 4 + i * row_h + row_h / 2
            c.text(x + 12, yy, col, 9, False, "lm", INK)
            c.text(x + w - 10, yy, typ, 8, False, "rm", BLUE if "IDENTITY" in typ or "PK" in typ else GREY)
        return h

    w = 340
    tbl(40, 60, w, "dbo.Roles", [("Id", "int IDENTITY PK"), ("Name", "nvarchar(50) NOT NULL"),
                                 ("DisplayName", "nvarchar(100) NOT NULL"), ("Description", "nvarchar(200) NULL")])
    tbl(40, 240, w, "dbo.Users", [("Id", "int IDENTITY PK"), ("Login", "nvarchar(50) NOT NULL"),
                                  ("PasswordHash", "nvarchar(256) NOT NULL"), ("PasswordSalt", "nvarchar(256) NOT NULL"),
                                  ("FullName", "nvarchar(150) NOT NULL"), ("RoleId", "int FK → Roles"),
                                  ("IsActive", "bit NOT NULL"), ("CreatedAt", "datetime2 NOT NULL"),
                                  ("OperationLimitByn", "decimal(18,2) NULL")])
    tbl(540, 60, w + 20, "dbo.Currencies", [("Id", "int IDENTITY PK"), ("Code", "nvarchar(3) NOT NULL"),
                                            ("Name", "nvarchar(100) NOT NULL"), ("Symbol", "nvarchar(8) NULL"),
                                            ("IsActive", "bit NOT NULL"), ("RatePer", "int NOT NULL DEFAULT 1"),
                                            ("BuyMarginPercent", "decimal(8,4) NOT NULL"),
                                            ("SellMarginPercent", "decimal(8,4) NOT NULL")])
    tbl(540, 320, w + 20, "dbo.ExchangeRates", [("Id", "int IDENTITY PK"), ("CurrencyId", "int FK UQ"),
                                                ("NbrbRate", "decimal(18,6) NOT NULL"), ("NbrbRateDate", "datetime2 NULL"),
                                                ("BuyRate", "decimal(18,4) NOT NULL"), ("SellRate", "decimal(18,4) NOT NULL"),
                                                ("BuyMargin", "decimal(5,4) NOT NULL"), ("SellMargin", "decimal(5,4) NOT NULL"),
                                                ("UpdatedAt", "datetime2 NOT NULL"), ("UpdatedByUserId", "int FK NULL")])
    tbl(1080, 60, w, "dbo.Clients", [("Id", "int IDENTITY PK"), ("FullName", "nvarchar(200) NOT NULL"),
                                     ("Passport", "nvarchar(30) NULL"), ("Phone", "nvarchar(30) NULL"),
                                     ("Email", "nvarchar(100) NULL"), ("CreatedAt", "datetime2 NOT NULL"),
                                     ("IsActive", "bit NOT NULL DEFAULT 1")])
    tbl(1080, 320, w, "dbo.Operations", [("Id", "int IDENTITY PK"), ("ClientId", "int FK NULL"),
                                         ("CurrencyId", "int FK NOT NULL"), ("Type", "int NOT NULL"),
                                         ("Amount", "decimal(18,4) NOT NULL"), ("Rate", "decimal(18,4) NOT NULL"),
                                         ("AmountByn", "decimal(18,4) NOT NULL"), ("UserId", "int FK NOT NULL"),
                                         ("CreatedAt", "datetime2 NOT NULL"), ("Comment", "nvarchar(500) NULL"),
                                         ("IsVoided", "bit NOT NULL"), ("VoidedAt", "datetime2 NULL"),
                                         ("VoidedByUserId", "int FK NULL"), ("VoidReason", "nvarchar(500) NULL")],
        row_h=19)

    def ar(x1, y1, x2, y2, lab, lx=0, ly=0):
        c.arrow((x1, y1), (x2, y2), 2, BLUE, 9)
        c.text((x1 + x2) / 2 + lx, (y1 + y2) / 2 + ly, lab, 9, False, "mm", GREEN)

    c.line((210, 238), (210, 164), 2, BLUE)
    c.text(196, 200, "FK_Users_Roles", 8, False, "rm", GREEN)
    c.line((660, 318), (660, 232), 2, BLUE)
    c.text(646, 275, "FK_ExchangeRates_Currencies", 8, False, "rm", GREEN)
    c.line((1250, 318), (1250, 200), 2, BLUE)
    c.text(1236, 255, "FK_Operations_Clients", 8, False, "rm", GREEN)
    c.line((1078, 400), (960, 400), 2, BLUE)
    c.line((960, 400), (960, 210), 2, BLUE)
    c.line((960, 210), (840, 210), 2, BLUE)
    c.arrow((840, 210), (800, 210), 2, BLUE)
    c.text(970, 300, "FK_Operations_Currencies", 8, False, "lm", GREEN)
    c.line((1078, 470), (1000, 470), 2, BLUE)
    c.line((1000, 470), (1000, 560), 2, BLUE)
    c.line((1000, 560), (390, 560), 2, BLUE)
    c.line((390, 560), (390, 400), 2, BLUE)
    c.arrow((390, 400), (380, 384), 2, BLUE)
    c.text(700, 572, "FK_Operations_Users", 8, False, "mm", GREEN)

    c.text(40, 640, "Физическая модель получена миграциями Entity Framework Core (5 миграций), тип СУБД — Microsoft SQL Server.", 11, True, "lm", BLUE)
    c.text(40, 668, "Столбцы денежного типа — decimal с фиксированной точностью: денежные суммы хранятся без ошибок округления.", 10, False, "lm", GREY)
    c.text(40, 692, "Имена ограничений соответствуют соглашениям EF Core: PK_ — первичный ключ, FK_ — внешний ключ, UQ_ — уникальность.", 10, False, "lm", GREY)
    c.text(40, 730, "Значения по умолчанию, уникальные ограничения и индексы:", 10, True, "lm", INK)
    c.text(60, 754, "DF_Clients_IsActive: DEFAULT 1   ·   DF_Currencies_RatePer: DEFAULT 1   ·   UX_Currencies_Code: UNIQUE (Code)", 9, False, "lm", GREY)
    c.text(60, 776, "UX_Users_Login: UNIQUE (Login)   ·   UX_Roles_Name: UNIQUE (Name)   ·   UX_ExchangeRates_Currency: UNIQUE (CurrencyId)", 9, False, "lm", GREY)
    c.text(60, 798, "IX_Operations_CreatedAt   ·   IX_Operations_CurrencyId_CreatedAt   ·   IX_Operations_IsVoided   ·   IX_Clients_FullName", 9, False, "lm", GREY)
    c.save(p("ris_2_9_phys_schema.png"))


# ---------------------------------------------------------------- макросы окон
def window_frame(c, x, y, w, h, title):
    c.rect(x + 6, y + 8, x + w + 10, y + h + 12, fill="#dfe4ea", outline="#dfe4ea", width=1)
    c.rect(x, y, x + w, y + h, fill="#f5f7fa", outline="#9aa9b8", width=2)
    c.rect(x, y, x + w, y + 30, fill="#e7edf3", outline="#9aa9b8", width=1)
    c.text(x + 12, y + 15, title, 10, False, "lm", "#3d4a57")
    c.text(x + w - 14, y + 15, "—   □   ✕", 9, False, "rm", "#7b8894")


def field(c, x, y, w, label, value="", h=26, label_w=120, indent=0):
    c.text(x + indent, y + h / 2, label, 10, False, "lm")
    fx = x + label_w
    c.rect(fx, y, fx + w, y + h, fill="white", outline="#aab7c4", width=1)
    if value:
        c.text(fx + 8, y + h / 2, value, 10, False, "lm", INK)


def button(c, x, y, w, h, label, primary=False):
    c.rect(x, y, x + w, y + h, fill="#2f6f9f" if primary else "#e3e9ef",
           outline="#2f6f9f" if primary else "#aab7c4", width=1, rx=3)
    c.text(x + w / 2, y + h / 2, label, 10, primary, "mm", "white" if primary else INK)


# ---------------------------------------------------------------- окно входа
def d10_login():
    c = Canvas(940, 700)
    window_frame(c, 130, 60, 680, 560, "Вход — Валютно-обменные операции")

    c.rect(130, 90, 810, 170, fill="#003f6e", outline="#003f6e", width=1)
    c.text(470, 120, "ОАО «Полесский коммерческий банк»", 13, True, "mm", "white")
    c.text(470, 148, "ОбменПро  ·  автоматизированная система валютно-обменных операций", 9, False, "mm", "#c6d8e8")

    x, y, w = 180, 210, 560
    field(c, x, y, w, "Сервер:", "192.168.10.15", indent=0); y += 48
    field(c, x, y, 120, "Порт:", "5555"); y += 48
    field(c, x, y, w, "Логин:", "operator1"); y += 48
    field(c, x, y, w, "Пароль:", "••••••••••"); y += 56
    button(c, x + 120, y, 250, 36, "Войти", primary=True)
    button(c, x + 120, y + 48, 250, 34, "Калькулятор обмена")
    c.text(x + 120, y + 106, "Неверный логин или пароль", 10, False, "lm", RED)

    c.text(180, 590, "Подключение к серверу приложений по протоколу TCP;", 9, False, "lm", GREY)
    c.text(180, 608, "адрес и порт кассир получает у администратора обменного пункта.", 9, False, "lm", GREY)
    c.save(p("ris_3_2_login.png"))


# ---------------------------------------------------------------- окно операции
def d11_create_operation():
    c = Canvas(1100, 720)
    window_frame(c, 90, 40, 920, 600, "Новая валютно-обменная операция")

    x, y, w = 130, 110, 640
    field(c, x, y, w, "Клиент:", "Иванов Иван Иванович (ID 1)"); y += 48
    field(c, x, y, w, "Валюта:", "USD — Доллар США"); y += 48
    field(c, x, y, w, "Тип операции:", "Покупка валюты банком"); y += 48
    field(c, x, y, w, "Сумма в валюте:", "1 200,00"); y += 48
    c.text(x, y + 13, "Курс:", 10, False, "lm")
    c.text(x + 160, y + 13, "3,2195", 13, True, "lm", BLUE); y += 48
    c.text(x, y + 13, "Сумма к оплате:", 10, False, "lm")
    c.text(x + 160, y + 13, "3 863,40 BYN", 14, True, "lm", GREEN); y += 52
    field(c, x, y, w, "Комментарий:", "Плановый обмен")
    button(c, x + 160, y + 52, 300, 38, "Выполнить операцию", primary=True)

    c.rect(720, 110, 980, 470, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(738, 132, "Расчёт операции", 10, True, "lm", BLUE)
    lines = [("Валюта", "USD"), ("Тип", "покупка банком"), ("Курс банка", "3,2195"),
             ("Сумма", "1 200,00 USD"), ("Сумма в BYN", "3 863,40 BYN"),
             ("Лимит кассира", "10 000,00 BYN"), ("Остаток лимита", "6 136,60 BYN")]
    for i, (k, v) in enumerate(lines):
        yy = 160 + i * 30
        c.text(738, yy, k, 9, False, "lm", GREY)
        c.text(962, yy, v, 9, i in (4,), "rm", INK)
    c.text(738, 380, "Комиссия за операцию не взимается:", 9, False, "lm", GREY)
    c.text(738, 400, "доход банка формируется за счёт", 9, False, "lm", GREY)
    c.text(738, 420, "разницы курсов покупки и продажи.", 9, False, "lm", GREY)
    c.text(738, 448, "Маржа: 1,5 % от курса НБРБ", 9, True, "lm", BLUE)

    c.text(130, 596, "Сумма в BYN рассчитывается на сервере по курсу из базы данных в момент сохранения", 9, False, "lm", GREY)
    c.text(130, 614, "операции, поэтому курс, показанный в форме, и курс проводки не могут расходиться.", 9, False, "lm", GREY)
    c.save(p("ris_3_3_create_operation.png"))


# ---------------------------------------------------------------- кассовый чек
def d12_receipt():
    c = Canvas(900, 820)
    c.rect(0, 0, 900, 820, fill="#dfe4ea", outline="#dfe4ea", width=1)
    c.rect(180, 40, 720, 760, fill="white", outline="#b9c6d3", width=2)

    from PIL import ImageFont
    font = ImageFont.truetype(MENLO, 12 * 3)

    lines = [
        ("      КАССОВЫЙ ЧЕК", True),
        (" О ВАЛЮТНО-ОБМЕННОЙ ОПЕРАЦИИ", True),
        ("", False),
        ("ОАО «Полесский коммерческий банк»", False),
        ("225710, г. Пинск,", False),
        ("ул. Днепровской флотилии, 23", False),
        ("УНП 200123456", False),
        ("Лицензия НБ РБ № 47 от 15.03.2019", False),
        ("──────────────────────────────────────────────", False),
        ("ОПЕРАЦИЯ № ВО-2026-000142", False),
        ("ДАТА:      29.11.2026", False),
        ("ВРЕМЯ:     14:32:08", False),
        ("──────────────────────────────────────────────", False),
        ("ВИД:       ПОКУПКА ВАЛЮТЫ", False),
        ("КЛИЕНТ:    Иванов Иван Иванович", False),
        ("──────────────────────────────────────────────", False),
        ("СУММА:     1 200,00 USD", False),
        ("КУРС:      3,2195 BYN за 1 USD", False),
        ("К ОПЛАТЕ:  3 863,40 BYN", True),
        ("──────────────────────────────────────────────", False),
        ("КАССИР:    operator1", False),
        ("КОММЕНТ.:  Плановый обмен", False),
        ("", False),
        ("Сформирован автоматически системой", False),
        ("«ОбменПро» v1.0.0", False),
        ("© 2026 ОАО «ПКБ»", False),
        ("", False),
        ("Подпись клиента: _____________________", False),
        ("", False),
        ("С правилами проведения валютно-обменных", False),
        ("операций ознакомлен(а).", False),
    ]
    y = 70
    for text, bold in lines:
        c.d.text((210 * 3, y * 3), text, font=font, fill=INK)
        y += 22
    c.save(p("ris_3_6_receipt.png"))


if __name__ == "__main__":
    d09_physical()
    d10_login()
    d11_create_operation()
    d12_receipt()
    print("part3 ok")
