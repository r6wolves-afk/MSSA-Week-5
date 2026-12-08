/*
Write a program in C# Sharp to print the first n natural number using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
1 2 3 4 5 6 7 8 9 10
*/

using System;

class Program
{
    static void PrintNaturalNumbers(int n)
    {
        if (n > 0)
        {
            PrintNaturalNumbers(n - 1);
            Console.Write(n + " ");
        }
    }

    static void Main(string[] args)
    {
        Console.Write("How many numbers to print: ");
        int n = int.Parse(Console.ReadLine());
        PrintNaturalNumbers(n);
    }
}
