using System;
class Program
{
    static void Main()
    {
        int M = 4;
        int N = 3;

        int[,] A = new int[M, N];
        Random rnd = new Random();

        for (int i = 0; i < M; i++)
        {
            for (int j = 0; j < N; j++)
            {
                A[i, j] = rnd.Next(-10, 10);
                Console.Write($"{A[i, j],4}");
            }
            Console.WriteLine();
        }

        int[] B = new int[M];

        for (int i = 0; i < M; i++)
        {
            B[i] = i;
        }

        Console.WriteLine();

        foreach (int item in B)
        {
            Console.Write(item + " ");
        }

        Console.ReadLine();
    }
}