/*
Write a C# Sharp program to find the sum of the right diagonals of a matrix.
Test Data :
Input the size of the square matrix : 2
Input elements in the first matrix :
element - [0],[0] : 1
element - [0],[1] : 2
element - [1],[0] : 3
element - [1],[1] : 4
Expected Output :
The matrix is :
1 2
3 4
Addition of the right Diagonal elements is :5
*/

using System;
class program
{
    static void Main()
    {
        Console.Write("Input the size of the square matrix : ");
        int size = int.Parse(Console.ReadLine());
        int[,] matrix = new int[size, size];

        Console.WriteLine("Input elements in the first matrix :");
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                Console.Write("element - [{0}],[{1}] : ", i, j);
                matrix[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("The matrix is :");
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }

        int rightDiagonalSum = 0;
        for (int i = 0; i < size; i++)
        {
            rightDiagonalSum += matrix[i, size - 1 - i];
        }
        Console.WriteLine("Addition of the right Diagonal elements is :{0}", rightDiagonalSum);
    }
}
