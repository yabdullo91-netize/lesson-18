using System;

namespace lesson_18;

public class Dog
{
    public string Name { get; set; }
    public string Breed { get; set; }
    public int Age { get; set; }
    public Dog(string name, string breed, int age)
    {
        Name = name;
        Breed = breed;
        Age = age;
    }
    public override string ToString()
    {
        return $"{Name}+{Breed}, age {Age}";
    }
}
