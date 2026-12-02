class Vector:
    def __init__(self, *coords):
        self.coords = list(coords)

    def add(self, other):
        # другой вектор
        if isinstance(other, Vector):
            if len(other.coords) != len(self.coords):
                raise TypeError("Разная размерность")
            return Vector(*[a + b for a, b in zip(self.coords, other.coords)])
        # число
        if isinstance(other, (int, float)):
            return Vector(*[a + other for a in self.coords])
        # список или кортеж
        if isinstance(other, (list, tuple)):
            if len(other) != len(self.coords):
                raise TypeError("Разная размерность")
            return Vector(*[a + b for a, b in zip(self.coords, other)])
        raise TypeError("Неподдерживаемый тип")

    def __str__(self):
        return "Vector" + str(tuple(self.coords))


v = Vector(1, 2, 3)
print(v.add(Vector(4, 5, 6)))
print(v.add(10))
print(v.add((1, 1, 1)))
print(v.add([0, 1, 2]))
try:
    v.add([1, 2])
except TypeError as e:
    print("Ошибка:", e)
try:
    v.add("abc")
except TypeError as e:
    print("Ошибка:", e)
