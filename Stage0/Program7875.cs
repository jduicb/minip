using System;

partial class Program
{
    static void Main()
    {
        Welcome7875();
        Welcome7875();

        Console.ReadKey(); // wait for a key press before closing
    }

    private static void Welcome7875()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();  // read user's input

        Console.WriteLine("{0}, welcome to my first console application", name);
    }
}
