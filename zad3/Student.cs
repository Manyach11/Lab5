using System;

class Student
{
    public string firstName;
    public string middleName;
    public string lastName;
    public string facultyNumber;
    public double grade;

    public void Input()
    {
        Console.Write("Ime: ");
        firstName = Console.ReadLine();

        Console.Write("Prezime: ");
        middleName = Console.ReadLine();

        Console.Write("Familiya: ");
        lastName = Console.ReadLine();

        Console.Write("FN: ");
        facultyNumber = Console.ReadLine();

        Console.Write("Uspeh: ");
        grade = double.Parse(Console.ReadLine());
    }

    public string GetFullName()
    {
        return firstName + " " + middleName + " " + lastName;
    }

    public void CheckExcellent()
    {
        if (grade >= 5.50 && grade <= 6.00)
        {
            Console.WriteLine(GetFullName() + " ima OTLICHEN uspeh!");
        }
        else
        {
            Console.WriteLine(GetFullName() + " nqma otlichen uspeh.");
        }
    }
}