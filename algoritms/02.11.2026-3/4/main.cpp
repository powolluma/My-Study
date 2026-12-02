#include <iostream>
#include <string>
using namespace std;

class ArrUtils {
public:
    // int
    int findMax(const int arr[], int size) {
        int m = arr[0];
        for (int i = 1; i < size; i++)
            if (arr[i] > m) m = arr[i];
        return m;
    }
    // double
    double findMax(const double arr[], int size) {
        double m = arr[0];
        for (int i = 1; i < size; i++)
            if (arr[i] > m) m = arr[i];
        return m;
    }
    // string
    string findMax(const string arr[], int size) {
        string m = arr[0];
        for (int i = 1; i < size; i++)
            if (arr[i] > m) m = arr[i];
        return m;
    }
};

int main() {
    ArrUtils u;
    int a[] = {3, 8, 1, 6};
    double b[] = {2.5, 0.7, 9.1};
    string c[] = {"яблоко", "арбуз", "груша"};
    cout << u.findMax(a, 4) << endl;
    cout << u.findMax(b, 3) << endl;
    cout << u.findMax(c, 3) << endl;
    return 0;
}
