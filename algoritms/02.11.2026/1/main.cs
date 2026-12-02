using System;

// делегат
public delegate void ValueChangedEventHandler(int oldValue, int newValue);

class Counter
{
    private int _value;

    // событие
    public event ValueChangedEventHandler ValueChanged;

    public Counter(int initialValue = 0)
    {
        _value = initialValue;
    }

    // только чтение
    public int Value
    {
        get { return _value; }
    }

    // вызов события
    protected virtual void OnValueChanged(int oldValue, int newValue)
    {
        if (ValueChanged != null)
        {
            ValueChanged(oldValue, newValue);
        }
    }

    public virtual void Increment()
    {
        int old = _value;
        _value++;
        OnValueChanged(old, _value);
    }

    public void Reset()
    {
        int old = _value;
        _value = 0;
        OnValueChanged(old, _value);
    }
}

class LimitedCounter : Counter
{
    public int MaxValue { get; }

    // конструктор базового
    public LimitedCounter(int maxValue, int initialValue = 0) : base(initialValue)
    {
        MaxValue = maxValue;
    }

    // переопределение
    public override void Increment()
    {
        if (Value < MaxValue)
        {
            base.Increment();
        }
    }
}

class Program
{
    static void OnChanged(int oldValue, int newValue)
    {
        Console.WriteLine("Значение изменилось: " + oldValue + " -> " + newValue);
    }

    static void Main()
    {
        Counter c = new Counter();
        c.ValueChanged += OnChanged;  // подписка
        Console.WriteLine("Обычный счётчик:");
        c.Increment();
        c.Increment();
        c.Reset();

        Console.WriteLine("Ограниченный счётчик (максимум 3):");
        LimitedCounter lc = new LimitedCounter(3);
        lc.ValueChanged += OnChanged;
        for (int i = 0; i < 5; i++)
        {
            lc.Increment();
        }
        Console.WriteLine("Итоговое значение: " + lc.Value);
    }
}
