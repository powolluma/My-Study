class Counter:
    def __init__(self, initial_value=0):
        self._value = initial_value
        self._subscribers = []  # обработчики

    @property
    def value(self):  # только чтение
        return self._value

    def subscribe(self, handler):  # подписка
        self._subscribers.append(handler)

    def unsubscribe(self, handler):  # отписка
        self._subscribers.remove(handler)

    def _emit_value_changed(self, old, new):  # событие
        for handler in self._subscribers:
            handler(old, new)

    def increment(self):
        old = self._value
        self._value += 1
        self._emit_value_changed(old, self._value)

    def reset(self):
        old = self._value
        self._value = 0
        self._emit_value_changed(old, self._value)


class LimitedCounter(Counter):
    def __init__(self, max_value, initial_value=0):
        super().__init__(initial_value)  # конструктор родителя
        self._max_value = max_value

    @property
    def max_value(self):
        return self._max_value

    def increment(self):  # переопределение
        if self._value < self._max_value:
            super().increment()


def on_changed(old, new):
    print(f"Значение изменилось: {old} -> {new}")


c = Counter()
c.subscribe(on_changed)
print("Обычный счетчик:")
c.increment()
c.increment()
c.reset()

print("Ограниченный счетчик (максимум 3):")
lc = LimitedCounter(3)
lc.subscribe(on_changed)
for i in range(5):
    lc.increment()
print("Итоговое значение:", lc.value)
