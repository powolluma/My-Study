#include <iostream>
#include <string>
using namespace std;

class Printer {
public:
    void print(int x) { cout << "Целое: " << x << endl; }
    void print(double x) { cout << "Вещественное: " << x << endl; }
    void print(string x) { cout << "Строка: " << x << endl; }
};

int main() {
    Printer p;
    p.print(5);
    p.print(3.14);
    p.print(string("привет"));
    return 0;
}
