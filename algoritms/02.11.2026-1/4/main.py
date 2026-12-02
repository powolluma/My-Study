class StringConcat:
    # concat(a, b), concat(a, b, sep), concat(list)
    def concat(self, *args):
        if len(args) == 1 and isinstance(args[0], list):
            return "".join(args[0])  # список
        elif len(args) == 2:
            return args[0] + args[1]  # две строки
        elif len(args) == 3:
            return args[0] + args[2] + args[1]  # с разделителем
        raise TypeError("Неверные аргументы")


s = StringConcat()
print(s.concat("Привет", "Мир"))
print(s.concat("Привет", "Мир", ", "))
print(s.concat(["a", "b", "c"]))
