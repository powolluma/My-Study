#include <iostream>
#include <vector>
#include <functional>
using namespace std;

class Button {
    vector<function<void()>> handlers;  // обработчики
public:
    void onClick(function<void()> handler) {
        handlers.push_back(handler);
    }
    void click() {
        for (auto& h : handlers) {
            h();
        }
    }
};

// обычная функция
void beep() {
    cout << "Звуковой сигнал" << endl;
}

int main() {
    Button btn;
    btn.onClick([]() { cout << "Кнопка нажата" << endl; });  // лямбда
    btn.onClick(beep);
    btn.click();

    return 0;
}
