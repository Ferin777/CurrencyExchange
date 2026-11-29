"""Блок-схемы алгоритмов (рис. 3.1-3.3) и окно реестра клиентов (рис. 3.5)."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from diagram_kit import Canvas, INK, BLUE, BLUE_L, GREEN, GREEN_L, GREY, GREY_L, YELLOW_L, ORANGE, RED
from diagrams_part4 import main_frame, toolbar, grid

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "docs", "img")


def p(name):
    return os.path.join(OUT, name)


class Flow:
    def __init__(self, c, x=430, top=60):
        self.c = c
        self.x = x
        self.y = top

    def start(self, text="Начало"):
        c = self.c
        c.ellipse(self.x, self.y, 150, 44, fill=BLUE_L, outline=BLUE, width=2)
        c.text(self.x, self.y, text, 12, False)
        self.y += 22
        return self

    def end(self, text="Конец", gap=44):
        self.y += gap
        c = self.c
        c.ellipse(self.x, self.y, 150, 44, fill=BLUE_L, outline=BLUE, width=2)
        c.text(self.x, self.y, text, 12, False)
        self.y += 22

    def link(self, gap=38):
        self.c.arrow((self.x, self.y), (self.x, self.y + gap), 2, INK)
        self.y += gap

    def proc(self, lines, w=400, gap=38, fill=BLUE_L, outline=BLUE, bold=False):
        c = self.c
        if isinstance(lines, str):
            lines = [lines]
        h = 26 * len(lines) + 28
        self.y += gap + h / 2
        c.rect(self.x - w / 2, self.y - h / 2, self.x + w / 2, self.y + h / 2,
               fill=fill, outline=outline, width=2, rx=6)
        c.textblock(self.x, self.y, lines, 11, bold, 15)
        self.y += h / 2
        return self

    def dec(self, lines, w=330, h=110, gap=38):
        c = self.c
        self.y += gap + h / 2
        c.diamond(self.x, self.y, w, h, "\n".join(lines) if isinstance(lines, list) else lines, size=11)
        self.last_dec_y = self.y
        self.last_dec_h = h
        self.y += h / 2
        return self


def dec_yes(c, f, text="да", px=12, py=12):
    c.text(f.x + px, f.last_dec_y + f.last_dec_h / 2 + py, text, 11, False, "lm", GREEN)


def d17_auth():
    c = Canvas(1500, 1240)
    f = Flow(c, x=440, top=60)
    f.start("Ввод логина и пароля")
    f.link()
    f.proc("Установка TCP-соединения\nс сервером приложений")
    f.link()
    f.proc("Отправка команды Login\n(логин, пароль)")
    f.link()
    f.proc("Поиск учётной записи по логину\nв таблице Users")
    f.link()
    f.dec("Учётная запись\nнайдена и активна?")
    dec_yes(f.c, f)
    f.link()
    f.proc("Вычисление ключа PBKDF2:\nпароль + соль, 100 000 итераций")
    f.link()
    f.dec("Ключ совпал\nс сохранённым?")
    dec_yes(f.c, f)
    f.link()
    f.proc("Создание сеанса:\nтокен (32 случайных байта), срок 8 часов")
    f.link()
    f.proc("Возврат клиенту: токен, роль,\nлимит операций")
    f.end(gap=44)

    # ветвь «нет»
    cx = f.x + 165
    c.line((cx, 440), (700, 440), 2, RED)
    c.text(cx + 10, 428, "нет", 11, False, "lm", RED)
    c.rect(700, 380, 1010, 500, fill="#fbeaea", outline=RED, width=2, rx=6)
    c.textblock(855, 440, ["Возврат ошибки", "AUTH_INVALID:", "«Неверный логин", "или пароль»"], 10, False, 17)

    c.line((cx, 750), (700, 750), 2, RED)
    c.text(cx + 10, 738, "нет", 11, False, "lm", RED)
    c.rect(700, 690, 1010, 810, fill="#fbeaea", outline=RED, width=2, rx=6)
    c.textblock(855, 750, ["Возврат ошибки", "AUTH_INVALID,", "попытка не создаёт", "сеанс"], 10, False, 17)

    # пояснения справа
    c.rect(1080, 620, 1460, 1010, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(1100, 644, "Проверки при каждом запросе", 11, True, "lm", BLUE)
    notes = ["Каждая команда, кроме Ping,", "Login и GetPublicRates, содержит", "токен сеанса.",
             "", "Сервер находит сеанс по токену", "и сравнивает роль с требуемой.", "",
             "Изменение курса, отчёт и", "управление пользователями", "требуют роли Admin."]
    for i, n in enumerate(notes):
        c.text(1100, 672 + i * 20, n, 10, False, "lm", INK if n else GREY)

    c.save(p("ris_3_1_auth.png"))


def d18_operation():
    c = Canvas(1560, 1560)
    f = Flow(c, x=430, top=50)
    f.start("Начало")
    f.link()
    f.proc("Выбор клиента (необязательно),\nвалюты, типа операции и суммы")
    f.link()
    f.dec("Сумма > 0?")
    dec_yes(c, f)
    y1 = f.last_dec_y
    f.link()
    f.dec("Клиент выбран и\nне в архиве?")
    dec_yes(c, f)
    y2 = f.last_dec_y
    f.link()
    f.dec("Курс для валюты\nзадан?", h=100)
    dec_yes(c, f)
    y3 = f.last_dec_y
    f.link()
    f.proc("appliedRate = BuyRate (покупка)\nили SellRate (продажа)")
    f.link()
    f.proc("amountByn = round(amount × appliedRate, 2)")
    f.link()
    f.dec("amountByn ≤ лимита\nкассира?", h=110)
    dec_yes(c, f)
    y4 = f.last_dec_y
    f.link()
    f.proc("INSERT в Operations: клиент, валюта,\nтип, сумма, курс, сумма BYN, автор")
    f.link()
    f.proc("Перечитывание записи\nи возврат OperationDto с номером")
    f.link()
    f.proc("Предложение напечатать\nкассовый чек")
    f.end(gap=40)

    errors = [
        (y1, "«Сумма должна быть\nположительной»"),
        (y2, "«Клиент не найден\nили находится в архиве»"),
        (y3, "«Курс для выбранной\nвалюты не задан»"),
        (y4, "«Превышен лимит операции»"),
    ]
    for yy, txt in errors:
        c.line((f.x + 166, yy), (660, yy), 2, RED)
        c.text(f.x + 178, yy - 14, "нет", 11, False, "lm", RED)
        c.rect(660, yy - 40, 1010, yy + 40, fill="#fbeaea", outline=RED, width=2, rx=6)
        c.textblock(835, yy, txt.split("\n"), 10, False, 16)

    c.rect(1060, 300, 1520, 720, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(1080, 326, "Свойства операции", 11, True, "lm", BLUE)
    notes = ["• Все проверки выполняются на", "  сервере, до записи в базу данных.",
             "• Курс и сумма в BYN сохраняются", "  в записи операции и не меняются",
             "  при последующем изменении курса.", "• Запись выполняется одной",
             "  транзакцией: при сбое база", "  остаётся в прежнем состоянии.",
             "• Номер операции формируется", "  при чтении: ВО-ГГГГ-NNNNNN."]
    for i, n in enumerate(notes):
        c.text(1080, 354 + i * 22, n, 10, False, "lm", INK)

    c.save(p("ris_3_2_operation.png"))


def d19_nbrb():
    c = Canvas(1520, 1420)
    f = Flow(c, x=420, top=50)
    f.start("Старт сервера")
    f.link()
    f.proc("Ожидание 5 секунд\n(миграции и заполнение базы)")
    f.link()
    f.proc("GET api.nbrb.by/exrates/rates?periodicity=0,\nтаймаут 15 секунд")
    f.link()
    f.dec("Ответ получен\nи не пуст?")
    dec_yes(c, f)
    ey = f.last_dec_y
    f.link()
    f.proc("Отбор активных валют справочника,\nкроме белорусского рубля")
    f.link()
    f.proc("perUnit = Cur_OfficialRate / Cur_Scale")
    f.link()
    f.proc("BuyRate = round(perUnit × (1 − m / 100), 4)\nSellRate = round(perUnit × (1 + m / 100), 4)")
    f.link()
    f.proc("Сохранение курса, официального курса и даты;\nUpdatedByUserId = null (автообновление)")
    f.link()
    f.proc("Запись в журнал числа обновлённых валют")
    f.link()
    f.dec("Ожидание 6 часов\nзавершено?", h=104)
    dec_yes(c, f)
    ly = f.last_dec_y
    f.end("Следующий цикл", gap=40)

    # ветвь ошибки
    c.line((f.x + 166, ey), (660, ey), 2, RED)
    c.text(f.x + 178, ey - 14, "нет", 11, False, "lm", RED)
    c.rect(660, ey - 44, 1080, ey + 44, fill="#fbeaea", outline=RED, width=2, rx=6)
    c.textblock(870, ey, ["Ошибка в журнал; действующие курсы", "не изменяются"], 10, False, 16)

    # контур цикла: из «Ожидание 6 часов» -> да -> к запросу
    c.line((f.x + 166, ly), (240, ly), 2, INK)
    c.line((240, ly), (240, 300), 2, INK)
    c.line((240, 300), (f.x - 200, 300), 2, INK)
    c.text(f.x + 178, ly - 14, "да", 11, False, "lm", GREEN)
    c.text(252, ly - 20, "повтор запроса", 9, False, "lm", GREY)

    c.rect(1100, 480, 1490, 900, fill="#f7f9fb", outline="#c9d4df", width=1)
    c.text(1120, 506, "Особенности алгоритма", 11, True, "lm", BLUE)
    notes = ["• Служба работает в фоне и не", "  блокирует обслуживание клиентов.",
             "• Если НБРБ недоступен, обменный", "  пункт продолжает работу с прежними",
             "  курсами; повтор через 6 часов.", "• Официальные курсы публикуются",
             "  раз в сутки, поэтому шестичасовой", "  период достаточен.",
             "• Менеджер может запустить", "  пересчёт вручную в любой момент."]
    for i, n in enumerate(notes):
        c.text(1120, 534 + i * 22, n, 10, False, "lm", INK)

    c.save(p("ris_3_3_nbrb.png"))


def d20_clients():
    c = Canvas(1520, 820)
    main_frame(c, "ОбменПро — Главное окно — ОАО «ПКБ»",
               ["Курсы валют", "Клиенты", "Операции", "Отчёты", "Пользователи"], 1, h=790)
    toolbar(c, [("Поиск по ФИО / паспорту / телефону", "combo"),
                ("Показать архивные", "label"), ("Найти", "button"),
                ("Добавить клиента", "primary"), ("Архивировать клиента", "button")], y=190)

    widths = [60, 320, 160, 190, 260, 130, 100]
    headers = ["ID", "ФИО", "Паспорт", "Телефон", "E-mail", "Создан", "Активен"]
    rows = [("1", "Иванов Иван Иванович", "MP4521873", "+375 (29) 412-38-55", "client01@mail.by", "12.01.2026", "☑"),
            ("2", "Петрова Мария Сергеевна", "MP3381902", "+375 (33) 208-71-14", "client02@mail.by", "03.02.2026", "☑"),
            ("3", "Сидоров Алексей Петрович", "MP7712043", "+375 (44) 530-19-27", "—", "21.02.2026", "☑"),
            ("4", "Кузнецов Дмитрий Андреевич", "—", "+375 (25) 118-64-03", "—", "05.03.2026", "☑"),
            ("5", "Смирнова Елена Владимировна", "MP2094771", "+375 (29) 903-52-18", "client05@mail.by", "17.03.2026", "☑"),
            ("6", "Попов Андрей Николаевич", "MP5518923", "+375 (33) 771-40-95", "—", "02.04.2026", "☑"),
            ("7", "Соколова Ольга Викторовна", "MP8821374", "+375 (44) 226-88-31", "client07@mail.by", "14.04.2026", "☑")]
    grid(c, 34, 246, widths, headers, rows, row_h=34)

    c.text(50, 570, "Клиенты, переведённые в архив, показаны серым курсивом и не участвуют", 10, False, "lm", GREY)
    c.text(50, 592, "в новых операциях, но остаются в журнале прошлых операций.", 10, False, "lm", GREY)
    c.save(p("ris_3_11_clients.png"))


if __name__ == "__main__":
    d17_auth()
    d18_operation()
    d19_nbrb()
    d20_clients()
    print("part5 ok")
