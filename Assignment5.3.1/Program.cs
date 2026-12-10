/*
You have a long flowerbed in which some of the plots are planted, and some are not. However, flowers cannot be planted in adjacent plots.

Given an integer array flowerbed containing 0's and 1's, where 0 means empty and 1 means not empty, and an integer n, return true if n new flowers can be planted in the flowerbed without violating the no-adjacent-flowers rule and false otherwise.

Example 1:

Input: flowerbed = [1,0,0,0,1], n = 1

Output: true

Example 2:

Input: flowerbed = [1,0,0,0,1], n = 2

Output: false
*/

using System;
class Program
{
    static bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        int count = 0;
        for (int i = 0; i < flowerbed.Length; i++)
        {
            if (flowerbed[i] == 0 &&
                (i == 0 || flowerbed[i - 1] == 0) &&
                (i == flowerbed.Length - 1 || flowerbed[i + 1] == 0))
            {
                flowerbed[i] = 1;
                count++;
            }
        }
        return count >= n;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Catalogue your flowerbed: ");
        string input = Console.ReadLine();
        string[] parts = input.Split(',');
        int[] flowerbed1 = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            flowerbed1[i] = int.Parse(parts[i]);
        }
        Console.WriteLine("Enter the number of flowers to plant: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.WriteLine(CanPlaceFlowers(flowerbed1, n1)); // Output: true
        Console.WriteLine("Catalogue your flowerbed for the second test: ");
        string input2 = Console.ReadLine();
        string[] parts2 = input2.Split(',');
        int[] flowerbed2 = new int[parts2.Length];
        for (int i = 0; i < parts2.Length; i++)
        {
            flowerbed2[i] = int.Parse(parts2[i]);
        }
        Console.WriteLine("Enter the number of flowers to plant for the second test: ");
        int n2 = int.Parse(Console.ReadLine())      ;
        Console.WriteLine(CanPlaceFlowers(flowerbed2, n2)); // Output: false
    }
}
