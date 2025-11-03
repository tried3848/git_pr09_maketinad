class Person 
{
    public string name = “Undefined”;
    public int age = 18;
    public Company company;

    public Person()
    {
        Console.WriteLine("Создание объекта Person");
	company = new Company();
    }

    public void Print()
    {
        Console.WriteLine($"Имя: {name}  Возраст: {age}");
    }

}

Person Bob = new Person();
Bob.Print();
class Company
{
    public string title = "Unknown";
}

)
Person tom = new Person(); 

