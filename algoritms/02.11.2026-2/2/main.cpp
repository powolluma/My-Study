#include <iostream>
using namespace std;

// абстрактный класс
class Animal {
public:
    virtual void makeSound() const = 0;  // чисто виртуальная
    void eat() { cout << "Животное ест" << endl; }
    virtual ~Animal() {}
};

class Dog : public Animal {
public:
    void makeSound() const override { cout << "Гав-гав" << endl; }
};

class Cat : public Animal {
public:
    void makeSound() const override { cout << "Мяу" << endl; }
};

int main() {
    // Animal a;  // ошибка: абстрактный класс
    // нельзя создать объект: есть чисто виртуальная функция без реализации

    Dog dog;
    Cat cat;
    dog.eat();
    dog.makeSound();
    cat.eat();
    cat.makeSound();
    return 0;
}
