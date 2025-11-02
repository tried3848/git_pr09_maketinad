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

<<<<<<< HEAD
Person Bob = new Person();
Bob.Print();
=======
Person tom = new Person(); 
>>>>>>> 6531575 (Create Person instance)
