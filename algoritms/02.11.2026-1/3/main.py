class ShapeCalculator:
    def area(self, *args):
        # один аргумент
        if len(args) == 1:
            a = args[0]
            if isinstance(a, int):
                return a * a  # квадрат
            elif isinstance(a, float):
                return 3.14159 * a * a  # круг
        # два аргумента
        elif len(args) == 2:
            return args[0] * args[1]  # прямоугольник
        raise TypeError("Неверные аргументы")


calc = ShapeCalculator()
print("Квадрат:", calc.area(5))
print("Прямоугольник:", calc.area(4, 6))
print("Круг:", calc.area(2.0))
