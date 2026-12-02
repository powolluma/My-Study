#include <iostream>
#include <string>
using namespace std;

class Shape {
protected:
    string name;  // название
public:
    Shape(string n) : name(n) {}
    virtual double area() { return 0; }
    void printInfo() {
        cout << name << ", площадь: " << area() << endl;
    }
    virtual ~Shape() {}
};

class Rectangle : public Shape {
    double width, height;
public:
    Rectangle(double w, double h) : Shape("Прямоугольник"), width(w), height(h) {}
    double area() override { return width * height; }
};

class Circle : public Shape {
    double radius;
public:
    Circle(double r) : Shape("Круг"), radius(r) {}
    double area() override { return 3.14159 * radius * radius; }
};

int main() {
    // массив указателей
    Shape* shapes[3] = { new Rectangle(3, 4), new Circle(2), new Rectangle(5, 5) };
    for (int i = 0; i < 3; i++) {
        shapes[i]->printInfo();  // полиморфизм
    }
    for (int i = 0; i < 3; i++) {
        delete shapes[i];
    }
    return 0;
}
