using System;
using System.Text;

class Program
{
    static void PrintNegativeDiagonal(int[,] A, int i = 0)
    {
        int n = A.GetLength(0);

        if (i >= n)
            return;

        if (A[i, i] < 0)
            Console.WriteLine($"A[{i},{i}] = {A[i, i]}");

        PrintNegativeDiagonal(A, i + 1);
    }

    static void Main()
    {
        Console.OutputEncoding = UTF8Encoding.UTF8;
        const int n = 4;
        int[,] A = new int[n, n];
        Random rand = new Random();

        Console.WriteLine("Матриця A:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                A[i, j] = rand.Next(-10, 10);
                Console.Write($"{A[i, j],4}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nНегативні елементи на головній діагоналі:");
        PrintNegativeDiagonal(A);

        Console.ReadLine();
    }
}
