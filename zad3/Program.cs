using System;

class Program
{
    static void Main()
    {
        Student[] students = new Student[3];

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("\nStudent " + (i + 1));
            students[i] = new Student();
            students[i].Input();
        }

        Console.WriteLine("\nProverka za otlichen uspeh:");

        for (int i = 0; i < 3; i++)
        {
            students[i].CheckExcellent();
        }

        Console.ReadLine(); // za da ne se zatvori programata
    }
}