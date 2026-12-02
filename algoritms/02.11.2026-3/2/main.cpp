#include <iostream>
using namespace std;

class MathOps {
public:
    int sum(int a, int b) { return a + b; }  // два int
    int sum(int a, int b, int c) { return a + b + c; }  // три int
    double sum(double a, double b) { return a + b; }  // два double
};

int main() {
    MathOps m;
    cout << m.sum(2, 3) << endl;
    cout << m.sum(2, 3, 4) << endl;
    cout << m.sum(1.5, 2.5) << endl;
    return 0;
}
