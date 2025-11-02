class Person 
{
    public string name = “Undefined”;
    public int age = 18;

    public Person()
    {
        Console.WriteLine("Создание объекта Person");
    }

    public void Print()
    {
        Console.WriteLine($"Имя: {name}  Возраст: {age}");
    }

}

Person Bob = new Person();
Bob.Print();
