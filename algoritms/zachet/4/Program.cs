using System;
using System.Collections.Generic;

class Transport
{
    protected int speed;  // защищенное поле

    // Конструктор
    public Transport(int speed)
    {
        this.speed = speed;
    }

    // получение скорости
    public int GetSpeed()
    {
        return speed;
    }

    // ввод новой скорости
    public void SetSpeed(int speed)
    {
        if (speed >= 0)
            this.speed = speed;
    }

    // Виртуальная функция вывода скорости транспорта
    public virtual void Describe()
    {
        Console.WriteLine($"Скорость транспорта: {speed} км/ч");
    }
}

// машина наследник от транспорта
class Car : Transport
{
    // Конструктор
    public Car(int speed) : base(speed)
    {
    }

    // Вывод скорости машины
    public override void Describe()
    {
        Console.WriteLine($"Скорость машины: {speed} км/ч");
    }
}

// велосипед наследник транспорта
class Bicycle : Transport
{
    // Конструктор
    public Bicycle(int speed) : base(speed)
    {
    }

    // Вывод скорости велосипеда
    public override void Describe()
    {
        Console.WriteLine($"Скорость велосипеда: {speed} км/ч");
    }
}

class Program
{
    static void Main()
    {
        // Объекты
        Transport transport = new Transport(10);
        Car car = new Car(90);
        Bicycle bike = new Bicycle(20);

        // Доступ через методы
        Console.WriteLine("Скорость машины: " + car.GetSpeed());
        car.SetSpeed(110);
        Console.WriteLine("Новая скорость машины: " + car.GetSpeed());

        // Общий список объектов
        List<Transport> vehicles = new List<Transport> { transport, car, bike };

        // Вывод через цикл
        foreach (Transport v in vehicles)
        {
            v.Describe();
        }
    }
}
