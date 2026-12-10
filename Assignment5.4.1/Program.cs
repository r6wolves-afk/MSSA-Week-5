/*
Write a program in C# Sharp to display the individual digits of a given number using recursion.
Test Data :
Input any number : 1234
Expected Output :
The digits in the number 1234 are : 1 2 3 4
*/
using System;

class Program
{
    static void Main()
    {
        Console.Write("Input any number : ");
        int number = int.Parse(Console.ReadLine());
        Console.WriteLine("The digits in the number {0} are : ", number);
        DisplayDigits(number);
    }

    static void DisplayDigits(int num)
    {
        if (num == 0)
            return;
        DisplayDigits(num / 10);
        Console.Write("{0} ", num % 10);
    }
}
