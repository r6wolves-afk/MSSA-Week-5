/*
Write a program in C# Sharp to check whether a given string is Palindrome or not using recursion.
Test Data :
Input a string : RADAR
Expected Output :
The string is Palindrome.
*/

using System;

class Program
{
    static bool IsPalindrome(string s, int start, int end)
    {
        if (start >= end)
            return true;
        if (s[start] != s[end])
            return false;
        return IsPalindrome(s, start + 1, end - 1);
    }

    static void Main(string[] args)
    {
        Console.Write("Input a string: ");
        string input = Console.ReadLine();
        if (IsPalindrome(input, 0, input.Length - 1))
            Console.WriteLine("The string is Palindrome.");
        else
            Console.WriteLine("The string is not Palindrome.");
    }
}
