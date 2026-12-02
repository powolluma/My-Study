class Shape:
    def __init__(self, width, height):
        self.width = width
        self.height = height

    def scale(self, kx, ky=None, *, inplace=False):
        if ky is None:  # один коэффициент
            ky = kx
        w = self.width * kx
        h = self.height * ky
        if inplace:  # менять себя
            self.width = w
            self.height = h
            return self
        return Shape(w, h)  # новый объект

    def __str__(self):
        return f"Shape({self.width}x{self.height})"


s = Shape(2, 3)
print(s.scale(2))
print(s.scale(2, 3))
print(s)
s.scale(2, inplace=True)
print(s)
