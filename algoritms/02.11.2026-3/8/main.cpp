#include <iostream>
using namespace std;

class Vector2 {
public:
    double x, y;
    Vector2(double x, double y) : x(x), y(y) {}
};

class Matrix {
    double m[2][2];
public:
    Matrix(double a, double b, double c, double d) {
        m[0][0] = a; m[0][1] = b;
        m[1][0] = c; m[1][1] = d;
    }

    // на матрицу
    Matrix multiply(const Matrix& o) const {
        return Matrix(
            m[0][0] * o.m[0][0] + m[0][1] * o.m[1][0],
            m[0][0] * o.m[0][1] + m[0][1] * o.m[1][1],
            m[1][0] * o.m[0][0] + m[1][1] * o.m[1][0],
            m[1][0] * o.m[0][1] + m[1][1] * o.m[1][1]);
    }
    // на скаляр
    Matrix multiply(double s) const {
        return Matrix(m[0][0] * s, m[0][1] * s, m[1][0] * s, m[1][1] * s);
    }
    // на вектор
    Vector2 multiply(const Vector2& v) const {
        return Vector2(m[0][0] * v.x + m[0][1] * v.y,
                       m[1][0] * v.x + m[1][1] * v.y);
    }

    friend ostream& operator<<(ostream& os, const Matrix& a) {
        os << "[" << a.m[0][0] << " " << a.m[0][1] << "]\n"
           << "[" << a.m[1][0] << " " << a.m[1][1] << "]";
        return os;
    }
};

ostream& operator<<(ostream& os, const Vector2& v) {
    os << "(" << v.x << ", " << v.y << ")";
    return os;
}

int main() {
    Matrix a(1, 2, 3, 4);
    Matrix b(0, 1, 1, 0);
    cout << "A * B:\n" << a.multiply(b) << endl;
    cout << "A * 2:\n" << a.multiply(2.0) << endl;
    cout << "A * v: " << a.multiply(Vector2(1, 1)) << endl;
    return 0;
}
