/*
Given an integer x, return true if x is a palindrome, and false otherwise.

Example 1:

Input: x = 121

Output: true

Explanation: 121 reads as 121 from left to right and from right to left.

Example 2:

Input: x = -121

Output: false

Explanation: From left to right, it reads -121. From right to left, it becomes 121-. Therefore it is not a palindrome.
*/
using System;

class Program
{
    static void Main()
    {
       Console.Write("Enter an integer: ");
       int x = int.Parse(Console.ReadLine());
        Console.WriteLine(IsPalindrome(x));
    }

    static bool IsPalindrome(int x)
    {
        if (x < 0) return false;
        int original = x;
        int reversed = 0;
        while (x != 0)
        {
            int digit = x % 10;
            reversed = reversed * 10 + digit;
            x /= 10;
        }
        return original == reversed;
    }
}
