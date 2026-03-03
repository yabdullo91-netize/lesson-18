using System;

namespace lesson_18;

using System;

public class Counter
{
    private int value;
    public Counter(int value)
    {
        this.value = value;
    }
    public void Decrement()
    {
        if (value > 0)
        {
            value--;
        }
    }
    public void Reset()
    {
        value = 0;
    }    public void PrintValue()
    {
        Console.WriteLine("Current value: " + value);
    }
}
