/*
Given a string s consisting of words and spaces, return the length of the last word in the string. A word is a maximal substring consisting of non-space characters only.

Example 1:

Input: s = "Hello World"
Output: 5
Explanation: The last word is "World" with length 5.
Example 2:

Input: s = " fly me to the moon "
Output: 4
Explanation: The last word is "moon" with length 4.
*/

using System;

class Program
{
    static int LengthOfLastWord(string s)
    {
        s = s.Trim();
        int lastSpaceIndex = s.LastIndexOf(' ');
        return s.Length - lastSpaceIndex - 1;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();
        Console.WriteLine("The last word is: " + input.Split(' ')[^1]);
        Console.WriteLine($"Length of last word: {LengthOfLastWord(input)}");
    }
}


