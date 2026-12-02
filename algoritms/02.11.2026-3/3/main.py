class Formatter:
    def format(self, a, b=None):
        # два аргумента
        if b is not None:
            return str(a) + " " + str(b)
        # строка
        if isinstance(a, str):
            return a.upper()
        # число
        if isinstance(a, (int, float)):
            return str(a)
        raise TypeError("Неверный тип")


f = Formatter()
print(f.format(42))
print(f.format("привет"))
print(f.format("Hello", "world"))
