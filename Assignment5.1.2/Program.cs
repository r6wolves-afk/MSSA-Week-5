/*
Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

Test Data :

Enter a number: 1234

Expected Output :

The sum of the digits of the number 1234 is : 10
*/
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());
        Console.WriteLine($"The sum of the digits of the number {number} is : {SumOfDigits(number)}");
    }

    static int SumOfDigits(int number)
    {
        int sum = 0;
        while (number != 0)
        {
            sum += number % 10;
            number /= 10;
        }
        return sum;
    }
}
