class Button:
    def __init__(self):
        self._handlers = []  # обработчики

    def on_click(self, handler):  # подписка
        self._handlers.append(handler)

    def off_click(self, handler):  # отписка
        self._handlers.remove(handler)

    def click(self):  # нажатие
        for handler in self._handlers:
            handler()


def show_message():
    print("Сообщение: кнопка нажата")


def log_event():
    print("Лог: событие click")


btn = Button()
btn.on_click(show_message)
btn.on_click(log_event)

print("Два обработчика:")
btn.click()

btn.off_click(log_event)
print("Один обработчик:")
btn.click()
