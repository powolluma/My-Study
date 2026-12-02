class Calculator:
    # через *args
    def add(self, *args):
        if len(args) == 2 or len(args) == 3:
            return sum(args)
        raise TypeError("Нужно 2 или 3 числа")


calc = Calculator()
print(calc.add(2, 3))
print(calc.add(2, 3, 4))
