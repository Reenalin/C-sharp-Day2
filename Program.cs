using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello");

        // Call Program1's method
        Program1.PrintMessage();
        Program2.PrintMessage2();
        Program3.PrintMessage3();
        Class1.variable();
    }
}

class Program1
{
    public static void PrintMessage()
    {
        Console.WriteLine("Hello World!");
    }
}

class Program2
{
    public static void PrintMessage2()
    {
        int a1 = 7;
        double a2 = 30000;
        char a3 = 'r';
        bool a4 = true;
        string a5 = "Reena";

        Console.WriteLine(a1 + " " + a2 + " " + a3 + " " + a4 + " " + a5);

    }
}

class Program3
{
    public static void PrintMessage3()
    {
        Console.WriteLine("enter a name");
        string name = Console.ReadLine();
        Console.WriteLine(name);

        Console.WriteLine("enter a number");
        int number = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(number);


    }
}










