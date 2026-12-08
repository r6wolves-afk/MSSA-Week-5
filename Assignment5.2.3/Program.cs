/*
Write a program in C# Sharp to print numbers from n to 1 using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
10 9 8 7 6 5 4 3 2 1
*/

using System;

class Program
{
    static void PrintNumbersDescending(int n)
    {
        if (n > 0)
        {
            Console.Write(n + " ");
            PrintNumbersDescending(n - 1);
        }
    }

    static void Main(string[] args)
    {
        Console.Write("How many numbers to print: ");
        int n = int.Parse(Console.ReadLine());
        PrintNumbersDescending(n);
    }
}