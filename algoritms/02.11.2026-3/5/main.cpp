#include <iostream>
using namespace std;

class Rectangle {
    double w, h;
public:
    // без параметров
    Rectangle() : w(1), h(1) {}
    // квадрат
    Rectangle(double a) : w(a), h(a) {}
    // прямоугольник
    Rectangle(double w, double h) : w(w), h(h) {}

    double area() { return w * h; }
    double perimeter() { return 2 * (w + h); }
};

int main() {
    Rectangle r1;
    Rectangle r2(4);
    Rectangle r3(3, 5);
    cout << "r1: " << r1.area() << " " << r1.perimeter() << endl;
    cout << "r2: " << r2.area() << " " << r2.perimeter() << endl;
    cout << "r3: " << r3.area() << " " << r3.perimeter() << endl;
    return 0;
}
