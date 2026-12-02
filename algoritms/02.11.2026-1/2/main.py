class Describer:
    def describe(self, x):
        # проверка типа
        if isinstance(x, int):
            return f"Целое число: {x}"
        elif isinstance(x, str):
            return f"Строка: {x}"
        elif isinstance(x, list):
            return f"Список из {len(x)} элементов"
        else:
            return "Неизвестный тип"


d = Describer()
print(d.describe(42))
print(d.describe("привет"))
print(d.describe([1, 2, 3]))
